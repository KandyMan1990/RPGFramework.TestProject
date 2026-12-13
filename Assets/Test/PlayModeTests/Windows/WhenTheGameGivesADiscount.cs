using System.Collections;
using NUnit.Framework;
using UnityEngine.TestTools;

namespace Test.PlayModeTests.Windows
{
    /// <summary>
    /// UseCaseShop: the game's ShopDiscount turned on, by which its shops sell at half price, and a Potion bought.
    /// </summary>
    [PrebuildSetup("Test.PlayModeTests.Editor.UseCaseBundles")]
    internal sealed class WhenTheGameGivesADiscount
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
        public IEnumerator ThenTheShopChargesLess()
        {
            yield return UseCaseShops.Enter();

            UseCaseGame.WriteBool("ShopDiscount", true);

            yield return UseCaseShops.Open(m_Input);
            yield return UseCaseShops.ChooseBuy();

            uint before = UseCaseShops.Money;

            yield return UseCaseShops.TradeOne();

            Assert.That(UseCaseShops.Money, Is.EqualTo(before - UseCaseShops.POTION_PRICE / 2), "half a Potion's price taken");

            yield return UseCaseShops.Leave(m_Input);
        }
    }
}
