using System.Collections;
using NUnit.Framework;
using UnityEngine.TestTools;

namespace Test.PlayModeTests.SystemAndModules
{
    /// <summary>
    /// UseCaseItemUse: talked to, the leader's HP brought to 1; in the Magic menu, opened on the leader, Mend, the first
    /// row, is chosen and cast on the leader, where the cursor starts.
    /// </summary>
    [PrebuildSetup("Test.PlayModeTests.Editor.UseCaseBundles")]
    internal sealed class WhenASpellIsCastOnAMember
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
        public IEnumerator ThenTheMemberIsHealed()
        {
            yield return CastMendOnTheLeader();

            Assert.That(UseCaseItems.Hp(UseCaseItems.LEADER), Is.EqualTo(UseCaseSpells.HEALED), "the leader healed by Mend's 60");
        }

        [UnityTest]
        public IEnumerator ThenTheCasterPays()
        {
            yield return CastMendOnTheLeader();

            Assert.That(UseCaseSpells.MendLeft(), Is.EqualTo(UseCaseSpells.MEND_LEFT_AFTER), "the leader paid for one Mend");
        }

        [UnityTest]
        public IEnumerator ThenTheCursorStaysOnTheMember()
        {
            yield return CastMendOnTheLeader();

            Assert.That(UseCaseMenu.FocusedMember, Is.EqualTo(0), "the cursor still on the leader, who can cast Mend again");
        }

        private IEnumerator CastMendOnTheLeader()
        {
            yield return UseCaseItems.Enter(m_Input);
            yield return UseCaseMenu.OpenMagicMenu(m_Input, UseCaseItems.LEADER);
            yield return UseCaseMenu.SubmitUntil(() => UseCaseMenu.FocusedMember == 0, "Mend chosen, the cursor on the leader");

            UseCaseMenu.Submit();

            yield return Wait.Until(() => UseCaseItems.Hp(UseCaseItems.LEADER) != 1, 5f, "Mend cast");
        }
    }
}
