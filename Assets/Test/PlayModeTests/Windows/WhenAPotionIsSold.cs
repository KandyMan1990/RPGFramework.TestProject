using System.Collections;
using NUnit.Framework;
using UnityEngine.TestTools;

namespace Test.PlayModeTests.Windows
{
    /// <summary>
    /// UseCaseShop: the first of what the party carries, a Potion, sold, one of them.
    /// </summary>
    [PrebuildSetup("Test.PlayModeTests.Editor.UseCaseBundles")]
    internal sealed class WhenAPotionIsSold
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
        public IEnumerator ThenItsSellPriceIsGiven()
        {
            yield return UseCaseShops.Enter();
            yield return UseCaseShops.Open(m_Input);
            yield return UseCaseShops.ChooseSell();

            uint before = UseCaseShops.Money;

            yield return UseCaseShops.TradeOne();

            Assert.That(UseCaseShops.Money, Is.EqualTo(before + UseCaseShops.POTION_SELL_PRICE), "what a shop gives for a Potion given");

            yield return UseCaseShops.Leave(m_Input);
        }
    }
}
