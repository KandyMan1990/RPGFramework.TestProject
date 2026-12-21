using System.Collections;
using NUnit.Framework;
using UnityEngine.TestTools;

namespace Test.PlayModeTests.SystemAndModules
{
    /// <summary>
    /// UseCaseCharacterLocked: talked to, the third character joining, out of the party, `SET_CHARACTER_LOCKED` the second,
    /// in its second slot, then `OPEN_MENU PartySelect`.
    /// </summary>
    [PrebuildSetup("Test.PlayModeTests.Editor.UseCaseBundles")]
    internal sealed class WhenACharacterIsLocked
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
        public IEnumerator ThenTheyStayWhereTheyAre()
        {
            yield return UseCaseGame.Enter(UseCaseField.SYSTEM, UseCasePartySelect.LOCKED_SPAWN);
            yield return m_Input.Talk();
            yield return UseCasePartySelect.WaitUntilOpen();

            int  slot  = UseCaseParty.SlotOf(UseCaseParty.Second);
            bool other = !UseCaseProject.LOCKED_IN_RESERVE;

            // The first place on the other side, then the locked character's, which would move them.
            yield return UseCasePartySelect.Pick(other, 0);
            yield return UseCasePartySelect.ChooseOnce(UseCaseProject.LOCKED_IN_RESERVE, UseCaseProject.LOCKED_PLACE);

            Assert.That(UseCasePartySelect.IsPicked(other, 0), Is.True, "the change with the locked character refused, the first place still picked");

            yield return UseCaseGame.CloseMenu(m_Input);

            Assert.That(UseCaseParty.SlotOf(UseCaseParty.Second), Is.EqualTo(slot), "the locked character where they were");
        }
    }
}
