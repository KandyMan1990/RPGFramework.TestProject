using System.Collections;
using NUnit.Framework;
using UnityEngine.TestTools;

namespace Test.PlayModeTests.Windows
{
    /// <summary>
    /// UseCaseShop: a Potion bought, the shop left, and the party menu opened over the field.
    /// </summary>
    [PrebuildSetup("Test.PlayModeTests.Editor.UseCaseBundles")]
    internal sealed class WhenMoneyIsSpentAndThePartyMenuOpened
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
        public IEnumerator ThenItShowsWhatIsLeft()
        {
            yield return UseCaseShops.Enter();
            yield return UseCaseShops.Open(m_Input);
            yield return UseCaseShops.ChooseBuy();

            // The shopkeeper gives 1 more once the shop closes.
            uint left = UseCaseShops.Money - UseCaseShops.POTION_PRICE + 1;

            yield return UseCaseShops.TradeOne();
            yield return UseCaseShops.Leave(m_Input);
            yield return UseCaseMenu.OpenPartyMenu(m_Input);

            Assert.That(UseCaseMenu.ShownMoney, Is.EqualTo(left), "what is left of the party's money shown");

            yield return UseCaseGame.CloseMenu(m_Input);
        }
    }
}
