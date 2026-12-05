using System.Collections;
using NUnit.Framework;
using RPGFramework.Menu.UI;
using UnityEngine;
using UnityEngine.UIElements;

namespace Test.PlayModeTests
{
    /// <summary>
    /// The menus as a player moves through them. The test's keyboard does not reach UI Toolkit's navigation, so a menu is
    /// moved through and chosen from with the navigation events that navigation sends the focused element.
    /// </summary>
    internal static class UseCaseMenu
    {
        // The title's entries, by the command New Game runs and the menu Load Game opens.
        internal const string NEW_GAME  = "NewGame";
        internal const string LOAD_GAME = "Load";

        // The party menu's entry opening the Item menu, by the menu it opens, and the Item menu's list, by its name.
        internal const string ITEM = "Item";

        private const string ITEMS = "Items";

        internal static VisualElement Focused()
        {
            UIDocument[] documents = Object.FindObjectsByType<UIDocument>();

            for (int i = 0; i < documents.Length; i++)
            {
                IPanel        panel   = documents[i].rootVisualElement?.panel;
                VisualElement focused = panel?.focusController?.focusedElement as VisualElement;

                if (focused != null)
                {
                    return focused;
                }
            }

            return null;
        }

        /// <summary>
        /// What has the cursor: an entry by the command it runs or the menu it opens, as its layout names them, and
        /// anything else by its name.
        /// </summary>
        internal static string FocusedName
        {
            get
            {
                VisualElement focused = Focused();
                MenuEntry     entry   = focused as MenuEntry;

                if (entry != null && (!string.IsNullOrEmpty(entry.Command) || !string.IsNullOrEmpty(entry.Opens)))
                {
                    return string.IsNullOrEmpty(entry.Command) ? entry.Opens : entry.Command;
                }

                return focused?.name;
            }
        }

        /// <summary>The Item menu's row with the cursor, counted from the top of its list; -1 off the list.</summary>
        internal static int FocusedItemRow
        {
            get
            {
                VisualElement focused = Focused();
                ScrollView    list    = focused?.GetFirstAncestorOfType<ScrollView>();

                return list != null && list.name == ITEMS ? list.contentContainer.IndexOf(focused) : -1;
            }
        }

        /// <summary>The place of the party member with the cursor, as the layout numbers it; -1 off the party.</summary>
        internal static int FocusedMember
        {
            get
            {
                PartyMember member = Focused() as PartyMember;

                return member != null ? member.Place : -1;
            }
        }

        internal static void Submit()
        {
            using (NavigationSubmitEvent submit = NavigationSubmitEvent.GetPooled())
            {
                Focused().SendEvent(submit);
            }
        }

        internal static void Move(NavigationMoveEvent.Direction direction)
        {
            using (NavigationMoveEvent move = NavigationMoveEvent.GetPooled(direction))
            {
                Focused().SendEvent(move);
            }
        }

        /// <summary>
        /// Submit sent to what has the cursor until <paramref name="done" /> holds. A menu drops every key while it fades,
        /// so a press is sent again only while nothing has come of the last.
        /// </summary>
        internal static IEnumerator SubmitUntil(System.Func<bool> done, string what)
        {
            float end = Time.realtimeSinceStartup + 10f;

            while (!done())
            {
                Assert.That(Time.realtimeSinceStartup, Is.LessThan(end), what);

                if (Focused() != null)
                {
                    Submit();
                }

                yield return Wait.Seconds(0.3f);
            }
        }

        /// <summary>The cursor moved until <paramref name="done" /> holds, a move sent again only while the last was dropped or fell short.</summary>
        internal static IEnumerator MoveUntil(NavigationMoveEvent.Direction direction, System.Func<bool> done, string what)
        {
            float end = Time.realtimeSinceStartup + 10f;

            while (!done())
            {
                Assert.That(Time.realtimeSinceStartup, Is.LessThan(end), what);

                if (Focused() != null)
                {
                    Move(direction);
                }

                yield return Wait.Seconds(0.3f);
            }
        }

        /// <summary>The party menu opened over the field and Item chosen, once the Item menu's list has the cursor.</summary>
        internal static IEnumerator OpenItemMenu(UseCaseInput input)
        {
            yield return input.Tap(input.Keyboard.qKey);
            yield return Wait.Until(() => UseCaseGame.IsMenuOpen && FocusedName == ITEM, 5f, "the party menu opened on Item");
            yield return SubmitUntil(() => FocusedItemRow >= 0, "the Item menu opened on its list");
        }

        /// <summary>
        /// The title taking the player's keys with New Game focused, a language chosen first if it asks for one, as on a
        /// first run. A menu drops every key until it has finished entering, after it has focused its first button, so
        /// the title has them once New Game moves down to Load Game and back.
        /// </summary>
        internal static IEnumerator ReachTitle()
        {
            float end = Time.realtimeSinceStartup + 10f;

            while (true)
            {
                Assert.That(Time.realtimeSinceStartup, Is.LessThan(end), "the title took the player's keys within ten seconds");

                string focused = FocusedName;

                if (focused == NEW_GAME)
                {
                    Move(NavigationMoveEvent.Direction.Down);

                    yield return null;

                    if (FocusedName != NEW_GAME)
                    {
                        Move(NavigationMoveEvent.Direction.Up);

                        yield return null;

                        Assert.That(FocusedName, Is.EqualTo(NEW_GAME), "New Game focused again");

                        yield break;
                    }
                }
                else if (focused == LOAD_GAME)
                {
                    Move(NavigationMoveEvent.Direction.Up);
                }
                else if (focused != null)
                {
                    Submit();
                }

                yield return Wait.Seconds(0.3f);
            }
        }
    }
}
