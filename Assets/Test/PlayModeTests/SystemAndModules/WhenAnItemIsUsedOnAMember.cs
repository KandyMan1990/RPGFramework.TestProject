using System.Collections;
using NUnit.Framework;
using UnityEngine.TestTools;

namespace Test.PlayModeTests.SystemAndModules
{
    /// <summary>
    /// UseCaseItemUse: talked to, the leader's HP brought to 1; in the Item menu a Potion, its first row, is chosen and
    /// used on the leader, where the cursor starts.
    /// </summary>
    [PrebuildSetup("Test.PlayModeTests.Editor.UseCaseBundles")]
    internal sealed class WhenAnItemIsUsedOnAMember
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
            yield return UsePotionOnTheLeader();

            Assert.That(UseCaseItems.Hp(UseCaseItems.LEADER), Is.EqualTo(UseCaseItems.HEALED), "the leader healed by the Potion's 50");
        }

        [UnityTest]
        public IEnumerator ThenOneIsTakenAway()
        {
            yield return UsePotionOnTheLeader();

            Assert.That(UseCaseItems.Count(UseCaseItems.POTION), Is.EqualTo(3), "one of the four Potions taken away");
        }

        [UnityTest]
        public IEnumerator ThenTheCursorStaysOnTheMember()
        {
            yield return UsePotionOnTheLeader();

            Assert.That(UseCaseMenu.FocusedMember, Is.EqualTo(0), "the cursor still on the leader, Potions being left");
        }

        private IEnumerator UsePotionOnTheLeader()
        {
            yield return UseCaseItems.Enter(m_Input);
            yield return UseCaseMenu.OpenItemMenu(m_Input);
            yield return UseCaseMenu.SubmitUntil(() => UseCaseMenu.FocusedMember == 0, "the Potion chosen, the cursor on the leader");

            UseCaseMenu.Submit();

            yield return Wait.Until(() => UseCaseItems.Hp(UseCaseItems.LEADER) != 1, 5f, "the Potion used");
        }
    }
}
