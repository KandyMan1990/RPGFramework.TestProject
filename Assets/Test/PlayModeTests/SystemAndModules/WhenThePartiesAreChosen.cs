using System.Collections;
using NUnit.Framework;
using UnityEngine.TestTools;

namespace Test.PlayModeTests.SystemAndModules
{
    /// <summary>
    /// UseCasePartiesChosen: party select opened for every party the project has, the third given the second party and, where there
    /// is one, the second the third; the second party then waits, and may be rearranged with the first where the script opens it again.
    /// </summary>
    [PrebuildSetup("Test.PlayModeTests.Editor.UseCaseBundles")]
    internal sealed class WhenThePartiesAreChosen
    {
        private UseCaseInput m_Input;

        [SetUp]
        public void SetUp()
        {
            m_Input = new UseCaseInput();
        }

        [TearDown]
        public void TearDown()
        {
            m_Input.TearDown();
        }

        [UnityTest]
        public IEnumerator ThenEachIsPlayedAsItWasChosen([ValueSource(typeof(UseCaseParties), nameof(UseCaseParties.Fields))] string field)
        {
            yield return Choose(field);

            Assert.That(UseCaseParties.PartyOf(UseCaseParty.First), Is.EqualTo(0), "the leader's party");
            Assert.That(UseCaseParties.PartyOf(UseCaseParties.ThirdCharacter), Is.EqualTo(1), "the third's party");

            yield return UseCaseParties.SwitchTo(m_Input, 1);

            Assert.That(UseCaseMovement.Apart(UseCaseParties.Third, UseCaseParties.SpawnPoint(6)), Is.LessThan(0.05f), "how far the third is from where they waited");
        }

        [UnityTest]
        public IEnumerator ThenItIsNotLeftWhileOneHasNoLeader([ValueSource(typeof(UseCaseParties), nameof(UseCaseParties.Fields))] string field)
        {
            yield return Open(field);

            yield return Wait.Until(() => UseCasePartySelect.PartiesShown == UseCaseParties.CHOSEN, 5f, "every party is to be seen");

            yield return UseCasePartySelect.Cancel(m_Input);

            Assert.That(UseCasePartySelect.IsOpen, Is.True, "party select is open still, the second party having nobody");

            yield return GiveEachALeader();
            yield return UseCaseGame.CloseMenu(m_Input);
        }

        [UnityTest]
        public IEnumerator ThenThePartyThatWaitsMayBeRearranged([ValueSource(typeof(UseCaseParties), nameof(UseCaseParties.Fields))] string field)
        {
            yield return Choose(field);
            yield return Wait.Until(() => UseCaseGame.Action(UseCaseProject.CONFIRM).enabled, 5f, "the field took the player's input again");

            UseCaseParties.UnlockTheLeader();

            uint money = UseCaseMovement.Money;

            yield return m_Input.Talk();
            yield return UseCasePartySelect.WaitUntilOpen();
            yield return UseCasePartySelect.ChangeBetween(0, 0, 1, 0);
            yield return UseCaseGame.CloseMenu(m_Input);
            yield return Wait.Until(() => UseCaseMovement.Money == money + 1, 5f, "the script's next instruction run");

            Assert.That(UseCaseParties.PartyOf(UseCaseParties.ThirdCharacter), Is.EqualTo(0), "the third's party");
            Assert.That(UseCaseMovement.Apart(UseCaseParties.First, UseCaseParties.SpawnPoint(6)), Is.LessThan(0.05f), "how far the leader, who now waits, is from where the second party does");
            Assert.That(UseCaseMovement.Apart(UseCaseParties.Third, UseCaseParties.SpawnPoint(13)), Is.LessThan(0.05f), "how far the third, who now leads, is from where the leader stood");
        }

        private IEnumerator Open(string field)
        {
            yield return UseCaseGame.Enter(field, 13);
            yield return m_Input.Talk();
            yield return UseCasePartySelect.WaitUntilOpen();
        }

        private IEnumerator Choose(string field)
        {
            yield return Open(field);

            uint money = UseCaseMovement.Money;

            yield return GiveEachALeader();
            yield return UseCaseGame.CloseMenu(m_Input);
            yield return Wait.Until(() => UseCaseMovement.Money == money + 1, 5f, "the script's next instruction run");
        }

        // The third to the second party, and the second to the third where there is one.
        private static IEnumerator GiveEachALeader()
        {
            yield return UseCasePartySelect.ChangeBetween(0, 2, 1, 0);

            for (int party = 2; party < UseCaseParties.CHOSEN; party++)
            {
                yield return UseCasePartySelect.ChangeBetween(0, 1, party, 0);
            }
        }
    }
}
