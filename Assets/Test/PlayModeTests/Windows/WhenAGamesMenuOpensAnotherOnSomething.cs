using System.Collections;
using System.Collections.Generic;
using NUnit.Framework;
using RPGFramework.Hashing;
using RPGFramework.Menu.SharedTypes;
using RPGFramework.Menu.SharedTypes.Constants;
using RPGFramework.Menu.SharedTypes.Stores;
using UnityEngine;
using UnityEngine.TestTools;
using UnityEngine.UIElements;

namespace Test.PlayModeTests.Windows
{
    /// <summary>
    /// UseCaseGameMenu: talked to, `OPEN_MENU TestCounter 42`, then `ADD_MONEY 1`. The counter's entries open the Shop menu
    /// on the General Store and another counter on 7, each setting the menu's argument before it pushes the menu.
    /// </summary>
    [PrebuildSetup("Test.PlayModeTests.Editor.UseCaseBundles")]
    internal sealed class WhenAGamesMenuOpensAnotherOnSomething
    {
        private const string LAYOUT = "TestCounterMenu";
        private const string NUMBER = "Number";

        // The counter's entries, by the commands they run.
        private const string GENERAL_STORE = "OpenGeneralStore";
        private const string SEVEN         = "OpenCounterOnSeven";

        // The number the field opens the first counter on, and the one the first opens the second on.
        private const string FIRST           = "42";
        private const string SECOND          = "7";
        private const ulong  SECOND_ARGUMENT = 7;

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
        public IEnumerator ThenTheShopOpensOnTheGeneralStore()
        {
            yield return OpenCounter();
            yield return Choose(GENERAL_STORE, () => UseCaseMenu.FocusedName == UseCaseShops.BUY, "the shop opened on Buy");

            MenuArgs args = UseCaseGame.Resolve<IMenuArgsStore>().Args;

            yield return UseCaseGame.CloseMenu(m_Input);

            Assert.That(args.MenuId,   Is.EqualTo(MenuIds.Shop),                              "the Shop menu opened");
            Assert.That(args.Argument, Is.EqualTo(Fnv1a64.Hash(UseCaseShops.GENERAL_STORE)), "on the shop the counter names");
        }

        [UnityTest]
        public IEnumerator ThenTheSecondCounterShowsSeven()
        {
            yield return OpenCounter();
            yield return OpenSecondCounter();

            string shown = Shown();

            yield return UseCaseGame.CloseMenu(m_Input);

            Assert.That(shown, Is.EqualTo(SECOND), "the second counter shows the number the first gave it");
        }

        [UnityTest]
        public IEnumerator ThenTheFirstCounterStillShowsItsNumber()
        {
            yield return OpenCounter();
            yield return OpenSecondCounter();
            yield return UseCaseMenu.TapUntil(m_Input, m_Input.Keyboard.escapeKey, () => Counters() == 1, "the second counter closed");
            yield return Wait.Until(() => !string.IsNullOrEmpty(Shown()), 5f, "the first counter shown again");

            string   shown = Shown();
            MenuArgs args  = UseCaseGame.Resolve<IMenuArgsStore>().Args;

            yield return UseCaseGame.CloseMenu(m_Input);

            Assert.That(args.Argument, Is.EqualTo(SECOND_ARGUMENT), "the store still holds the second counter's number");
            Assert.That(shown,         Is.EqualTo(FIRST),           "the first counter read its own as it entered");
        }

        [UnityTest]
        public IEnumerator ThenTheScriptCarriesOnOnceBothCountersClose()
        {
            yield return UseCaseGame.Enter(UseCaseField.WINDOWS, 21);

            uint money = UseCaseGame.ReadUint("Money");

            yield return m_Input.Talk();
            yield return WaitForCounter();
            yield return OpenSecondCounter();

            Assert.That(UseCaseGame.ReadUint("Money"), Is.EqualTo(money), "the script went on before the counters closed");

            yield return UseCaseGame.CloseMenu(m_Input);
            yield return Wait.Until(() => UseCaseGame.ReadUint("Money") == money + 1, 5f, "the script went on once both counters closed");
        }

        private IEnumerator OpenCounter()
        {
            yield return UseCaseGame.Enter(UseCaseField.WINDOWS, 21);
            yield return m_Input.Talk();
            yield return WaitForCounter();
        }

        private static IEnumerator WaitForCounter()
        {
            return Wait.Until(() => Shown() == FIRST && UseCaseMenu.FocusedName == GENERAL_STORE, 5f, "the counter opened on 42, its first entry with the cursor");
        }

        private static IEnumerator OpenSecondCounter()
        {
            return Choose(SEVEN, () => Counters() == 2 && !string.IsNullOrEmpty(Shown()), "a second counter opened over the first");
        }

        private static IEnumerator Choose(string entry, System.Func<bool> done, string what)
        {
            yield return UseCaseMenu.MoveUntil(NavigationMoveEvent.Direction.Down, () => UseCaseMenu.FocusedName == entry, $"the cursor on {entry}");
            yield return UseCaseMenu.SubmitUntil(done, what);
        }

        // Every counter's layout loaded: the one on screen, and one suspended under another menu.
        private static int Counters()
        {
            return Layouts().Count;
        }

        // The number the counter on screen shows: null while none is, and empty until it has entered, as its layout is on
        // the screen while its text loads. A counter under the second is hidden, not removed.
        private static string Shown()
        {
            List<VisualElement> layouts = Layouts();

            for (int i = 0; i < layouts.Count; i++)
            {
                if (IsDisplayed(layouts[i]))
                {
                    return layouts[i].Q<Label>(NUMBER)?.text;
                }
            }

            return null;
        }

        private static List<VisualElement> Layouts()
        {
            List<VisualElement> layouts   = new List<VisualElement>();
            UIDocument[]        documents = Object.FindObjectsByType<UIDocument>();

            for (int i = 0; i < documents.Length; i++)
            {
                documents[i].rootVisualElement?.Query(LAYOUT).ToList(layouts);
            }

            return layouts;
        }

        private static bool IsDisplayed(VisualElement element)
        {
            for (VisualElement shown = element; shown != null; shown = shown.parent)
            {
                if (shown.resolvedStyle.display == DisplayStyle.None)
                {
                    return false;
                }
            }

            return true;
        }
    }
}
