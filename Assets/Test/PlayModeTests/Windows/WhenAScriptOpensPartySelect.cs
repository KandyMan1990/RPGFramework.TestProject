using System.Collections;
using NUnit.Framework;
using RPGFramework.Core.Memory;
using UnityEngine.TestTools;

namespace Test.PlayModeTests.Windows
{
    /// <summary>
    /// UseCasePartySelect: talked to, `SET_PARTY` the first, second and third characters, the third joining and the one a
    /// new game began with in the third slot left out, `OPEN_MENU PartySelect`, then `ADD_MONEY 1`. The test project fills
    /// the party as far as its members allow.
    /// </summary>
    [PrebuildSetup("Test.PlayModeTests.Editor.UseCaseBundles")]
    internal sealed class WhenAScriptOpensPartySelect
    {
        private const bool PARTY   = false;
        private const bool RESERVE = true;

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
        public IEnumerator ThenAMemberChangesPlacesWithTheReserve()
        {
            yield return Open();
            yield return UseCasePartySelect.Pick(PARTY, 1);
            yield return UseCasePartySelect.ChangeWith(PARTY, 1, RESERVE, 0);
            yield return UseCaseGame.CloseMenu(m_Input);

            Assert.That(UseCaseParty.SlotOf(UseCaseParty.Reserve), Is.EqualTo(1), "the reserve's first in the second slot");
            Assert.That(UseCaseParty.SlotOf(UseCaseParty.Second), Is.LessThan(0), "the second character out of the party");
        }

        [UnityTest]
        public IEnumerator ThenTheScriptCarriesOnOnceItCloses()
        {
            yield return Open();

            uint money = UseCaseGame.ReadUint(CoreVariables.MONEY);

            yield return UseCaseGame.CloseMenu(m_Input);
            yield return Wait.Until(() => UseCaseGame.ReadUint(CoreVariables.MONEY) == money + 1, 5f, "the script's next instruction run");
        }

        [UnityTest]
        public IEnumerator ThenAnEmptySlotKeepsItOpen()
        {
            yield return Open();
            yield return UseCasePartySelect.Pick(PARTY, 2);
            yield return UseCasePartySelect.ChangeWith(PARTY, 2, RESERVE, 1);
            yield return UseCasePartySelect.Cancel(m_Input);

            bool open = UseCasePartySelect.IsOpen;

            // The reserve's first fills the slot, so the game is left at rest.
            yield return UseCasePartySelect.Pick(PARTY, 2);
            yield return UseCasePartySelect.ChangeWith(PARTY, 2, RESERVE, 0);
            yield return UseCaseGame.CloseMenu(m_Input);

            Assert.That(open, Is.True, "party select kept open with the third slot empty and the reserve's first out");
        }

        private IEnumerator Open()
        {
            yield return UseCaseGame.Enter(UseCaseField.WINDOWS, UseCasePartySelect.OPENED_SPAWN);
            yield return m_Input.Talk();
            yield return UseCasePartySelect.WaitUntilOpen();
        }
    }
}
