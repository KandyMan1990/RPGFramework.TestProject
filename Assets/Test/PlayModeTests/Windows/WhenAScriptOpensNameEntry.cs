using System.Collections;
using NUnit.Framework;
using RPGFramework.Core.Memory;
using RPGFramework.Core.Store;
using RPGFramework.Hashing;
using UnityEngine.TestTools;

namespace Test.PlayModeTests.Windows
{
    /// <summary>
    /// UseCaseNameEntry: talked to, `OPEN_MENU NameEntry` the pet, `OPEN_MENU NameEntry` the first character, then `ADD_MONEY 1`. Nothing
    /// in the roster names the pet, whom only the Character Database has.
    /// </summary>
    [PrebuildSetup("Test.PlayModeTests.Editor.UseCaseBundles")]
    internal sealed class WhenAScriptOpensNameEntry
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
        public IEnumerator ThenTheNameIsShownOnThePartyMenu()
        {
            yield return UseCaseNameEntry.OpenOnLeader(m_Input);
            yield return UseCaseNameEntry.ChangeLastLetter(m_Input);

            string name = UseCaseNameEntry.Name;

            yield return UseCaseNameEntry.Leave(m_Input);
            yield return UseCaseMenu.OpenPartyMenu(m_Input);

            string shown = UseCaseNameEntry.ShownOnPartyMenu(UseCaseParty.SlotOf(UseCaseParty.First));

            yield return UseCaseGame.CloseMenu(m_Input);

            Assert.That(shown, Is.EqualTo(name), "the party menu shows the name chosen");
        }

        [UnityTest]
        public IEnumerator ThenTheScriptCarriesOnOnceItCloses()
        {
            yield return UseCaseNameEntry.OpenOnLeader(m_Input);

            uint money = UseCaseGame.ReadUint(CoreVariables.MONEY);

            yield return UseCaseNameEntry.Leave(m_Input);
            yield return Wait.Until(() => UseCaseGame.ReadUint(CoreVariables.MONEY) == money + 1, 5f, "the script's next instruction run");
        }

        [UnityTest]
        public IEnumerator ThenABlankNameKeepsItOpen()
        {
            yield return UseCaseNameEntry.OpenOnLeader(m_Input);
            yield return UseCaseNameEntry.Clear(m_Input);
            yield return UseCaseNameEntry.Confirm(m_Input);
            yield return Wait.Seconds(1f);

            bool open = UseCaseNameEntry.IsOpen;

            // Their own name back, so the game is left at rest.
            yield return UseCaseNameEntry.PutDefaultBack();
            yield return UseCaseNameEntry.Leave(m_Input);

            Assert.That(open, Is.True, "name entry kept open by Confirm with no name");
        }

        [UnityTest]
        public IEnumerator ThenAPetIsNamedWithNoRosterRecord()
        {
            yield return UseCaseNameEntry.Open(m_Input);
            yield return UseCaseNameEntry.ChangeLastLetter(m_Input);

            string name = UseCaseNameEntry.Name;

            // The first character's name left as it is.
            yield return UseCaseNameEntry.LeaveToNext(m_Input);
            yield return UseCaseNameEntry.Leave(m_Input);

            ulong pet = Fnv1a64.Hash(UseCaseProject.PET);

            Assert.That(UseCaseGame.Resolve<IPartyStore>().FindRecord(pet), Is.LessThan(0), "the pet has no roster record");
            Assert.That(UseCaseNameEntry.KeptFor(pet), Is.EqualTo(name), "the pet's name kept");
        }
    }
}
