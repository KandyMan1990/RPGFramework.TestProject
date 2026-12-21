using System.Collections;
using NUnit.Framework;
using RPGFramework.Menu.SharedTypes.Constants;
using RPGFramework.Menu.SharedTypes.Stores;
using UnityEngine.TestTools;

namespace Test.PlayModeTests.Windows
{
    /// <summary>
    /// UseCasePartyMenu: talked to, `MAIN_MENU_ACCESSIBILITY false`, `OPEN_MENU Party`, `MAIN_MENU_ACCESSIBILITY true`, then
    /// `ADD_MONEY 1`. A script opens the menu the menu button no longer does.
    /// </summary>
    [PrebuildSetup("Test.PlayModeTests.Editor.UseCaseBundles")]
    internal sealed class WhenAScriptOpensThePartyMenu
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
        public IEnumerator ThenThePartyMenuOpensThoughTheMenuButtonIsLocked()
        {
            yield return UseCaseGame.Enter(UseCaseField.WINDOWS, 20);
            yield return m_Input.Talk();
            yield return Wait.Until(() => UseCaseGame.IsMenuOpen, 5f, "the menu opened");

            ulong menu = UseCaseGame.Resolve<IMenuArgsStore>().Args.MenuId;

            yield return UseCaseGame.CloseMenu(m_Input);

            Assert.That(menu, Is.EqualTo(MenuIds.Party), "the party menu opened");
        }

        [UnityTest]
        public IEnumerator ThenTheScriptCarriesOnOnceItCloses()
        {
            yield return UseCaseGame.Enter(UseCaseField.WINDOWS, 20);

            uint money = UseCaseGame.ReadUint("Money");

            yield return m_Input.Talk();
            yield return Wait.Until(() => UseCaseGame.IsMenuOpen, 5f, "the menu opened");

            Assert.That(UseCaseGame.ReadUint("Money"), Is.EqualTo(money), "the script went on before the menu closed");

            yield return UseCaseGame.CloseMenu(m_Input);
            yield return Wait.Until(() => UseCaseGame.ReadUint("Money") == money + 1, 5f, "the script went on once the menu closed");
        }
    }
}
