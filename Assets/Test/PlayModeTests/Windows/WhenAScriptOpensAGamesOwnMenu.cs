using System.Collections;
using NUnit.Framework;
using RPGFramework.Hashing;
using RPGFramework.Menu.SharedTypes.Stores;
using UnityEngine;
using UnityEngine.TestTools;
using UnityEngine.UIElements;

namespace Test.PlayModeTests.Windows
{
    /// <summary>
    /// UseCaseGameMenu: talked to, `OPEN_MENU TestCounter 42`, then `ADD_MONEY 1`. The test project's own menu, opened on
    /// a number, which it shows.
    /// </summary>
    [PrebuildSetup("Test.PlayModeTests.Editor.UseCaseBundles")]
    internal sealed class WhenAScriptOpensAGamesOwnMenu
    {
        private const string COUNTER = "TestCounter";
        private const string LAYOUT  = "TestCounterMenu";
        private const string NUMBER  = "Number";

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
        public IEnumerator ThenItShowsTheNumberItWasOpenedOn()
        {
            yield return UseCaseGame.Enter(UseCaseField.WINDOWS, 21);
            yield return m_Input.Talk();
            yield return Wait.Until(() => !string.IsNullOrEmpty(Shown()), 5f, "the counter menu opened and showed a number");

            ulong  menu  = UseCaseGame.Resolve<IMenuArgsStore>().Args.MenuId;
            string shown = Shown();

            yield return UseCaseGame.CloseMenu(m_Input);

            Assert.That(menu, Is.EqualTo(Fnv1a64.Hash(COUNTER)), "the game's menu opened");
            Assert.That(shown, Is.EqualTo("42"), "it shows the number the script gave it");
        }

        [UnityTest]
        public IEnumerator ThenTheScriptCarriesOnOnceItCloses()
        {
            yield return UseCaseGame.Enter(UseCaseField.WINDOWS, 21);

            uint money = UseCaseGame.ReadUint("Money");

            yield return m_Input.Talk();
            yield return Wait.Until(() => UseCaseGame.IsMenuOpen, 5f, "the menu opened");

            Assert.That(UseCaseGame.ReadUint("Money"), Is.EqualTo(money), "the script went on before the menu closed");

            yield return UseCaseGame.CloseMenu(m_Input);
            yield return Wait.Until(() => UseCaseGame.ReadUint("Money") == money + 1, 5f, "the script went on once the menu closed");
        }

        // The number the counter menu shows: null while it is not open, and empty until it has entered, as its layout is
        // on the screen while its text loads.
        private static string Shown()
        {
            UIDocument[] documents = Object.FindObjectsByType<UIDocument>();

            for (int i = 0; i < documents.Length; i++)
            {
                Label number = documents[i].rootVisualElement?.Q(LAYOUT)?.Q<Label>(NUMBER);

                if (number != null)
                {
                    return number.text;
                }
            }

            return null;
        }
    }
}
