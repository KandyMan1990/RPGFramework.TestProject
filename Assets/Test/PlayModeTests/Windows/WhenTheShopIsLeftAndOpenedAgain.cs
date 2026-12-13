using System.Collections;
using NUnit.Framework;
using UnityEngine.TestTools;

namespace Test.PlayModeTests.Windows
{
    /// <summary>
    /// UseCaseShop: the shop left with the cursor on its second ware, and opened again.
    /// </summary>
    [PrebuildSetup("Test.PlayModeTests.Editor.UseCaseBundles")]
    internal sealed class WhenTheShopIsLeftAndOpenedAgain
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
        public IEnumerator ThenItOpensOnItsCommands()
        {
            yield return UseCaseShops.Enter();
            yield return UseCaseShops.Open(m_Input);
            yield return UseCaseShops.ChooseBuy();
            yield return UseCaseShops.FocusRow(1);
            yield return UseCaseShops.Leave(m_Input);
            yield return UseCaseShops.Open(m_Input);

            Assert.That(UseCaseMenu.FocusedName, Is.EqualTo(UseCaseShops.BUY), "the cursor on the shop's first command");

            yield return UseCaseShops.Leave(m_Input);
        }
    }
}
