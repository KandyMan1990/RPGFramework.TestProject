using System.Collections;
using NUnit.Framework;
using UnityEngine.TestTools;

namespace Test.PlayModeTests.Windows
{
    /// <summary>
    /// UseCaseShop: the general store's first ware, a Potion, bought, one of them.
    /// </summary>
    [PrebuildSetup("Test.PlayModeTests.Editor.UseCaseBundles")]
    internal sealed class WhenAPotionIsBought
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
        public IEnumerator ThenItsPriceIsTaken()
        {
            yield return UseCaseShops.Enter();
            yield return UseCaseShops.Open(m_Input);
            yield return UseCaseShops.ChooseBuy();

            uint before = UseCaseShops.Money;

            yield return UseCaseShops.TradeOne();

            Assert.That(UseCaseShops.Money, Is.EqualTo(before - UseCaseShops.POTION_PRICE), "a Potion's price taken");

            yield return UseCaseShops.Leave(m_Input);
        }

        [UnityTest]
        public IEnumerator ThenThePartyCarriesIt()
        {
            yield return UseCaseShops.Enter();
            yield return UseCaseShops.Open(m_Input);
            yield return UseCaseShops.ChooseBuy();

            int before = UseCaseItems.Count(UseCaseItems.POTION);

            yield return UseCaseShops.TradeOne();

            Assert.That(UseCaseItems.Count(UseCaseItems.POTION), Is.EqualTo(before + 1), "one more Potion carried");

            yield return UseCaseShops.Leave(m_Input);
        }
    }
}
