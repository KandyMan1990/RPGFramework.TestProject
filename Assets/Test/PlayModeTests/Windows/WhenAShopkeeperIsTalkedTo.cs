using System.Collections;
using NUnit.Framework;
using RPGFramework.Hashing;
using RPGFramework.Menu.SharedTypes;
using RPGFramework.Menu.SharedTypes.Constants;
using RPGFramework.Menu.SharedTypes.Stores;
using UnityEngine.TestTools;

namespace Test.PlayModeTests.Windows
{
    /// <summary>
    /// UseCaseShop: talked to, `ADD_MONEY 1000`, a line shown, `OPEN_MENU Shop GeneralStore`, then `ADD_MONEY 1`.
    /// </summary>
    [PrebuildSetup("Test.PlayModeTests.Editor.UseCaseBundles")]
    internal sealed class WhenAShopkeeperIsTalkedTo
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
        public IEnumerator ThenTheShopOpens()
        {
            yield return UseCaseShops.Enter();
            yield return UseCaseShops.Open(m_Input);

            MenuArgs args = UseCaseGame.Resolve<IMenuArgsStore>().Args;

            Assert.That(args.MenuId,   Is.EqualTo(MenuIds.Shop),                              "the Shop menu opened");
            Assert.That(args.Argument, Is.EqualTo(Fnv1a64.Hash(UseCaseShops.GENERAL_STORE)), "on the shop the script names");

            yield return UseCaseShops.Leave(m_Input);
        }

        [UnityTest]
        public IEnumerator ThenTheScriptGoesOnOnceItCloses()
        {
            yield return UseCaseShops.Enter();
            yield return UseCaseShops.Open(m_Input);

            uint before = UseCaseShops.Money;

            yield return UseCaseGame.CloseMenu(m_Input);
            yield return Wait.Until(() => UseCaseShops.Money == before + 1, 5f, "the script went on once the shop closed");
        }
    }
}
