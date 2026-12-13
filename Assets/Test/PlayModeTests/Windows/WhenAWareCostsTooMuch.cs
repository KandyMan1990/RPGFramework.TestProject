using System.Collections;
using NUnit.Framework;
using RPGFramework.Menu.UI;
using UnityEngine.TestTools;

namespace Test.PlayModeTests.Windows
{
    /// <summary>
    /// UseCaseShop: the rare wares unlocked, and the Tent, which costs more than the party has, chosen.
    /// </summary>
    [PrebuildSetup("Test.PlayModeTests.Editor.UseCaseBundles")]
    internal sealed class WhenAWareCostsTooMuch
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
        public IEnumerator ThenNothingIsBought()
        {
            yield return UseCaseShops.Enter();

            UseCaseGame.WriteBool(UseCaseShops.RARE_WARES, true);

            yield return UseCaseShops.Open(m_Input);
            yield return UseCaseShops.ChooseBuy();
            yield return UseCaseShops.FocusRow(UseCaseShops.TENT_ROW);

            uint before = UseCaseShops.Money;
            int  tents  = UseCaseItems.Count(UseCaseItems.TENT);

            UseCaseMenu.Submit();

            yield return Wait.Seconds(0.5f);

            Assert.That(UseCaseShops.FocusedRow,                Is.EqualTo(UseCaseShops.TENT_ROW), "the cursor still on the Tent, not asked how many");
            Assert.That(UseCaseShops.Money,                     Is.EqualTo(before),                "no money taken");
            Assert.That(UseCaseItems.Count(UseCaseItems.TENT), Is.EqualTo(tents),                 "no Tent given");

            yield return UseCaseShops.Leave(m_Input);
        }

        [UnityTest]
        public IEnumerator ThenTheShopkeeperSaysWhy()
        {
            yield return UseCaseShops.Enter();

            UseCaseGame.WriteBool(UseCaseShops.RARE_WARES, true);

            yield return UseCaseShops.Open(m_Input);
            yield return UseCaseShops.ChooseBuy();
            yield return UseCaseShops.FocusRow(UseCaseShops.TENT_ROW);

            UseCaseMenu.Submit();

            yield return Wait.Until(() => UseCaseShops.Says(ShopMoment.NotEnoughMoney), 5f, "the shopkeeper said the party cannot pay for it");

            yield return UseCaseShops.Leave(m_Input);
        }
    }
}
