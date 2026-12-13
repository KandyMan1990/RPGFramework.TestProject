using System.Collections;
using NUnit.Framework;
using RPGFramework.Menu.UI;
using UnityEngine.TestTools;

namespace Test.PlayModeTests.Windows
{
    /// <summary>
    /// UseCaseShop: the party given a GateKey, which no shop gives anything for, and it chosen to sell.
    /// </summary>
    [PrebuildSetup("Test.PlayModeTests.Editor.UseCaseBundles")]
    internal sealed class WhenAKeyItemIsChosenToSell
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
        public IEnumerator ThenItIsKept()
        {
            yield return UseCaseShops.Enter();

            UseCaseShops.GiveKeyItem();

            yield return UseCaseShops.Open(m_Input);
            yield return UseCaseShops.ChooseSell();
            yield return UseCaseShops.FocusRow(UseCaseShops.KEY_ITEM_ROW);

            UseCaseMenu.Submit();

            yield return Wait.Seconds(0.5f);

            Assert.That(UseCaseShops.FocusedRow,                    Is.EqualTo(UseCaseShops.KEY_ITEM_ROW), "the cursor still on it, not asked how many");
            Assert.That(UseCaseItems.Count(UseCaseShops.KEY_ITEM), Is.EqualTo(1),                          "the key kept");

            yield return UseCaseShops.Leave(m_Input);
        }

        [UnityTest]
        public IEnumerator ThenTheShopkeeperSaysWhy()
        {
            yield return UseCaseShops.Enter();

            UseCaseShops.GiveKeyItem();

            yield return UseCaseShops.Open(m_Input);
            yield return UseCaseShops.ChooseSell();
            yield return UseCaseShops.FocusRow(UseCaseShops.KEY_ITEM_ROW);

            UseCaseMenu.Submit();

            yield return Wait.Until(() => UseCaseShops.Says(ShopMoment.NotTaken), 5f, "the shopkeeper said the shop does not take it");

            yield return UseCaseShops.Leave(m_Input);
        }
    }
}
