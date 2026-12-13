using System.Collections;
using NUnit.Framework;
using UnityEngine.TestTools;

namespace Test.PlayModeTests.Windows
{
    /// <summary>
    /// UseCaseShop: the shop opened and left, the game's RareWares turned on, and the shop opened again.
    /// </summary>
    [PrebuildSetup("Test.PlayModeTests.Editor.UseCaseBundles")]
    internal sealed class WhenTheRareWaresAreUnlocked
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
        public IEnumerator ThenTheShopSellsThem()
        {
            yield return UseCaseShops.Enter();
            yield return UseCaseShops.Open(m_Input);

            Assert.That(UseCaseShops.ListedRows, Is.EqualTo(UseCaseShops.COMMON_WARES), "the Tent not on sale yet");

            yield return UseCaseShops.Leave(m_Input);

            UseCaseGame.WriteBool(UseCaseShops.RARE_WARES, true);

            yield return UseCaseShops.Open(m_Input);

            Assert.That(UseCaseShops.ListedRows, Is.EqualTo(UseCaseShops.COMMON_WARES + 1), "the Tent on sale");

            yield return UseCaseShops.Leave(m_Input);
        }
    }
}
