using System.Collections;
using NUnit.Framework;
using UnityEngine.TestTools;
using UnityEngine.UIElements;

namespace Test.PlayModeTests.Windows
{
    /// <summary>
    /// UseCaseMagicShop: the magic shop's first ware, Mend at 20, bought for the leader, who holds 10, three of them.
    /// </summary>
    [PrebuildSetup("Test.PlayModeTests.Editor.UseCaseBundles")]
    internal sealed class WhenASpellIsBoughtForAMember
    {
        private const uint MEND_PRICE = 20;
        private const uint BOUGHT     = 3;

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
        public IEnumerator ThenItsPriceIsTaken()
        {
            yield return UseCaseShops.EnterMagicShop(m_Input);
            yield return UseCaseShops.ChooseForMember();

            uint before = UseCaseShops.Money;

            yield return UseCaseMenu.SubmitUntil(() => UseCaseShops.IsHowManyAsked, "the leader chosen, the shop asked how many");
            yield return UseCaseMenu.MoveUntil(NavigationMoveEvent.Direction.Right, () => UseCaseShops.HowMany == BOUGHT, "how many raised");
            yield return UseCaseMenu.SubmitUntil(() => UseCaseShops.FocusedRow >= 0, "the Mends bought");

            Assert.That(UseCaseShops.Money, Is.EqualTo(before - MEND_PRICE * BOUGHT), "three Mends' price taken");

            yield return UseCaseShops.Leave(m_Input);
        }

        [UnityTest]
        public IEnumerator ThenTheirStockGrowsByHowMany()
        {
            yield return UseCaseShops.EnterMagicShop(m_Input);
            yield return UseCaseShops.ChooseForMember();

            yield return UseCaseMenu.SubmitUntil(() => UseCaseShops.IsHowManyAsked, "the leader chosen, the shop asked how many");
            yield return UseCaseMenu.MoveUntil(NavigationMoveEvent.Direction.Right, () => UseCaseShops.HowMany == BOUGHT, "how many raised");
            yield return UseCaseMenu.SubmitUntil(() => UseCaseShops.FocusedRow >= 0, "the Mends bought");

            Assert.That(UseCaseSpells.MendLeft(), Is.EqualTo(UseCaseSpells.MEND_LEFT + (int)BOUGHT), "the leader's stock of Mend three more");

            yield return UseCaseShops.Leave(m_Input);
        }
    }
}
