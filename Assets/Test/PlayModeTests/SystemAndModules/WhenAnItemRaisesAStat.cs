using System.Collections;
using NUnit.Framework;
using UnityEngine.TestTools;

namespace Test.PlayModeTests.SystemAndModules
{
    /// <summary>
    /// UseCaseItemUse: talked to; in the Item menu an Ironwort is chosen and used on the leader, whose maximum HP is 100.
    /// </summary>
    [PrebuildSetup("Test.PlayModeTests.Editor.UseCaseBundles")]
    internal sealed class WhenAnItemRaisesAStat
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
        public IEnumerator ThenTheMenuSaysByHowMuch()
        {
            yield return UseIronwort();

            string leader = UseCaseMenu.FirstMemberName(UseCaseMenu.ITEM_LAYOUT);

            Assert.That(UseCaseMenu.ShownNotice, Is.EqualTo($"{leader}'s maximum HP rose by 15."), "what the Ironwort did, and to whom");

            yield return UseCaseItems.ReadNotice();
        }

        [UnityTest]
        public IEnumerator ThenTheMaximumHasRisen()
        {
            yield return UseIronwort();

            Assert.That(UseCaseItems.MaxHp(UseCaseItems.LEADER), Is.EqualTo(115), "the leader's maximum HP, 15 more than 100");

            yield return UseCaseItems.ReadNotice();
        }

        [UnityTest]
        public IEnumerator ThenConfirmLeavesTheCursorOnTheMember()
        {
            yield return UseIronwort();

            UseCaseMenu.Submit();

            yield return Wait.Seconds(0.5f);

            Assert.That(UseCaseMenu.FocusedMember, Is.EqualTo(0), "the cursor back on the leader, two Ironworts being left");
            Assert.That(UseCaseItems.Count(UseCaseItems.IRONWORT), Is.EqualTo(2), "the press that closed the notice used no other");
        }

        [UnityTest]
        public IEnumerator ThenCancelClosesTheNoticeAlone()
        {
            yield return UseIronwort();
            yield return m_Input.Tap(m_Input.Keyboard.escapeKey);
            yield return Wait.Seconds(0.5f);

            Assert.That(UseCaseMenu.FocusedMember, Is.EqualTo(0), "the cursor back on the leader, still to be chosen");
        }

        private IEnumerator UseIronwort()
        {
            yield return UseCaseItems.ChooseIronwort(m_Input);
            yield return UseCaseItems.UseIronwort();
        }
    }
}
