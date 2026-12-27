using System.Collections;
using System.Collections.Generic;
using System.Text;
using NUnit.Framework;
using RPGFramework.Menu.UI;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Controls;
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

        // The party menu's entries opening the Item, Magic, Equip and Codex menus, by the menus they open, and the menus'
        // lists, by their names.
        internal const string ITEM  = "Item";
        internal const string MAGIC = "Magic";
        internal const string EQUIP = "Equip";
        internal const string CODEX = "Codex";

        private const string ITEMS   = "Items";
        private const string SPELLS  = "Spells";
        private const string PIECES  = "Pieces";
        private const string ENTRIES = "Codex";

        private const string HELP_LINE_CLASS = "rpg-help-line";
        private const string UNREAD_CLASS    = "rpg-codex-unread";

        // The Item and Magic menus' notice, and the menus' layouts, by their names.
        private  const string NOTICE       = "Notice";
        internal const string ITEM_LAYOUT  = "ItemMenu";
        internal const string MAGIC_LAYOUT = "MagicMenu";

        // The party menu's and the Shop menu's money.
        private const string MONEY_LABEL = "MoneyLabel";

        // The element the Equip menu makes its slots in.
        private const string SLOTS = "Slots";

        internal static VisualElement Focused()
        {
            List<VisualElement> roots = UseCaseUI.Roots();

            for (int i = 0; i < roots.Count; i++)
            {
                IPanel        panel   = roots[i].panel;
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
        internal static int FocusedItemRow => FocusedRowOf(ITEMS);

        /// <summary>The Magic menu's row with the cursor, counted from the top of its list; -1 off the list.</summary>
        internal static int FocusedSpellRow => FocusedRowOf(SPELLS);

        /// <summary>The Equip menu's slot with the cursor, in the order the database declares them; -1 off the slots.</summary>
        internal static int FocusedEquipSlot
        {
            get
            {
                VisualElement focused = Focused();
                VisualElement slots   = focused?.parent;

                return slots != null && slots.name == SLOTS ? slots.IndexOf(focused) : -1;
            }
        }

        /// <summary>The Equip menu's row with the cursor, counted from the top of its list; -1 off the list.</summary>
        internal static int FocusedPieceRow => FocusedRowOf(PIECES);

        /// <summary>How many rows the Equip menu lists for the slot the list is for.</summary>
        internal static int ListedPieces => ListedRowsOf(PIECES);

        /// <summary>The Codex's category with the cursor, by its name; null off the categories.</summary>
        internal static string FocusedCategory => (Focused() as CodexMenuEntry)?.Category;

        /// <summary>The Codex's row with the cursor, counted from the top of its list; -1 off the list.</summary>
        internal static int FocusedEntryRow => FocusedRowOf(ENTRIES);

        /// <summary>How many rows the Codex lists for the category listed, a locked place among them.</summary>
        internal static int ListedEntries => ListedRowsOf(ENTRIES);

        /// <summary>What the state of the entry in this row of the Codex's list is called, as its slot shows it.</summary>
        internal static string ShownState(int row) => FindList(ENTRIES).contentContainer[row].Q<CodexState>().text;

        /// <summary>Whether this row of the Codex's list is marked as not yet read.</summary>
        internal static bool IsRowUnread(int row) => FindList(ENTRIES).contentContainer[row].ClassListContains(UNREAD_CLASS);

        /// <summary>Whether the Codex's entry for a category is marked as holding one not yet read.</summary>
        internal static bool IsCategoryUnread(string category)
        {
            List<VisualElement> roots = UseCaseUI.Roots();

            for (int i = 0; i < roots.Count; i++)
            {
                List<CodexMenuEntry> entries = roots[i].Query<CodexMenuEntry>().ToList();

                for (int e = 0; e < entries.Count; e++)
                {
                    if (entries[e].Category == category)
                    {
                        return entries[e].ClassListContains(UNREAD_CLASS);
                    }
                }
            }

            return false;
        }

        /// <summary>The title of the entry being read, its page's text beside it; null while the cursor is not on its text.</summary>
        internal static string ReadTitle => (Focused() as CodexText)?.parent.Q<CodexTitle>().text;

        /// <summary>Whether the entry being read is shown on its own, without the codex's categories and list.</summary>
        internal static bool IsReadAlone
        {
            get
            {
                VisualElement element = Focused() as CodexText;

                while (element != null && !element.ClassListContains("rpg-codex-alone"))
                {
                    element = element.parent;
                }

                return element != null;
            }
        }

        /// <summary>The text of the link chosen on the page being read; null with none.</summary>
        internal static string ChosenLink => (Focused() as CodexText)?.Q(className: "rpg-codex-link-chosen")?.Q<TextElement>().text;

        /// <summary>How many paragraphs the entry being read shows; -1 while the cursor is not on its text.</summary>
        internal static int ShownParagraphs
        {
            get
            {
                CodexText text = Focused() as CodexText;

                if (text == null)
                {
                    return -1;
                }

                VisualElement paragraphs = text.contentContainer;
                int           shown      = 0;

                for (int i = 0; i < paragraphs.childCount; i++)
                {
                    if (paragraphs[i].resolvedStyle.display != DisplayStyle.None)
                    {
                        shown++;
                    }
                }

                return shown;
            }
        }

        /// <summary>What the open menu's help line says, as its label is given it; empty where no menu shows one.</summary>
        internal static string ShownHelp
        {
            get
            {
                List<VisualElement> roots = UseCaseUI.Roots();

                for (int i = 0; i < roots.Count; i++)
                {
                    List<Label> lines = roots[i].Query<Label>(className: HELP_LINE_CLASS).ToList();

                    for (int l = 0; l < lines.Count; l++)
                    {
                        if (UseCaseUI.IsDisplayed(lines[l]))
                        {
                            return lines[l].text;
                        }
                    }
                }

                return string.Empty;
            }
        }

        /// <summary>What the open menu's notice says; null while the cursor is not on one.</summary>
        internal static string ShownNotice => (Focused() as MenuNotice)?.Q<Label>().text;

        /// <summary>Gives the open menu's notices so many seconds to be read in.</summary>
        internal static void SetNoticeSeconds(float seconds)
        {
            Find<MenuNotice>(NOTICE).Seconds = seconds;
        }

        /// <summary>The name the menu whose layout is so named shows for its first member.</summary>
        internal static string FirstMemberName(string menu) => FindAll<PartyMemberName>(menu)[0].text;

        /// <summary>The element showing a field of the chosen member as a piece tried on would make it; null with none.</summary>
        internal static PartyMemberNumberChange ShownChange(string field)
        {
            List<VisualElement> roots = UseCaseUI.Roots();

            for (int i = 0; i < roots.Count; i++)
            {
                List<PartyMemberNumberChange> changes = roots[i].Query<PartyMemberNumberChange>().ToList();

                for (int c = 0; c < changes.Count; c++)
                {
                    if (changes[c].Field == field)
                    {
                        return changes[c];
                    }
                }
            }

            return null;
        }

        /// <summary>The number each row the Magic menu lists shows, in order, an empty place's empty, joined by commas.</summary>
        internal static string ListedSpellNumbers
        {
            get
            {
                VisualElement rows    = FindList(SPELLS).contentContainer;
                StringBuilder numbers = new StringBuilder();

                for (int i = 0; i < rows.childCount && rows[i].focusable; i++)
                {
                    if (i > 0)
                    {
                        numbers.Append(',');
                    }

                    numbers.Append(rows[i].Q<SpellNumber>().text);
                }

                return numbers.ToString();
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

        /// <summary>The row of a menu's list with the cursor, counted from the top of the list; -1 off it.</summary>
        internal static int FocusedRowOf(string listName)
        {
            VisualElement focused = Focused();
            ScrollView    list    = focused?.GetFirstAncestorOfType<ScrollView>();

            return list != null && list.name == listName ? list.contentContainer.IndexOf(focused) : -1;
        }

        /// <summary>How many rows of a menu's list hold something, as those alone take the cursor.</summary>
        internal static int ListedRowsOf(string listName)
        {
            VisualElement rows  = FindList(listName).contentContainer;
            int           count = 0;

            while (count < rows.childCount && rows[count].focusable)
            {
                count++;
            }

            return count;
        }

        internal static ScrollView FindList(string listName) => Find<ScrollView>(listName);

        /// <summary>The money the menu shows, the party menu's or a shop's, whatever its digits are grouped by.</summary>
        internal static uint ShownMoney => ShownNumber(MONEY_LABEL);

        /// <summary>The whole number a label shows, whatever its digits are grouped by.</summary>
        internal static uint ShownNumber(string labelName)
        {
            string text   = Find<Label>(labelName).text;
            uint   number = 0;

            for (int i = 0; i < text.Length; i++)
            {
                if (text[i] >= '0' && text[i] <= '9')
                {
                    number = number * 10 + (uint)(text[i] - '0');
                }
            }

            return number;
        }

        /// <summary>The open menu's entry running a command or opening a menu, by that name; null where it has none.</summary>
        internal static MenuEntry FindEntry(string name)
        {
            List<VisualElement> roots = UseCaseUI.Roots();

            for (int i = 0; i < roots.Count; i++)
            {
                List<MenuEntry> entries = roots[i].Query<MenuEntry>().ToList();

                for (int e = 0; e < entries.Count; e++)
                {
                    if (entries[e].Opens == name || entries[e].Command == name)
                    {
                        return entries[e];
                    }
                }
            }

            return null;
        }

        /// <summary>Every element of a type in the open menu's element of a name, as a layout's root is named.</summary>
        internal static List<T> FindAll<T>(string name) where T : VisualElement
        {
            VisualElement root = Find<VisualElement>(name);

            return root != null ? root.Query<T>().ToList() : new List<T>();
        }

        // The open menu's element of a type and a name; null where it has none.
        private static T Find<T>(string name) where T : VisualElement
        {
            List<VisualElement> roots = UseCaseUI.Roots();

            for (int i = 0; i < roots.Count; i++)
            {
                T element = roots[i].Q<T>(name);

                if (element != null)
                {
                    return element;
                }
            }

            return null;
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

        /// <summary>
        /// A key tapped until <paramref name="done" /> holds. A menu takes keys of its own only once it has shown, after
        /// its cursor is placed, so a tap is sent again only while nothing has come of the last.
        /// </summary>
        internal static IEnumerator TapUntil(UseCaseInput input, ButtonControl key, System.Func<bool> done, string what)
        {
            float end = Time.realtimeSinceStartup + 10f;

            while (!done())
            {
                Assert.That(Time.realtimeSinceStartup, Is.LessThan(end), what);

                yield return input.Tap(key);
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

        /// <summary>
        /// The party menu opened over the field, once its first entry has the cursor. A field takes the player's input again
        /// a moment after a menu over it has closed, but drops Menu until the screen has faded back in, so a tap is sent
        /// again until the field gives its input up.
        /// </summary>
        internal static IEnumerator OpenPartyMenu(UseCaseInput input)
        {
            InputAction confirm = UseCaseGame.Action(UseCaseProject.CONFIRM);

            yield return Wait.Until(() => confirm.enabled, 5f, "the field took the player's input");
            yield return TapUntil(input, input.Keyboard.qKey, () => !confirm.enabled, "the field took Menu");
            yield return Wait.Until(() => UseCaseGame.IsMenuOpen && FocusedName == ITEM, 5f, "the party menu opened on Item");
        }

        /// <summary>The party menu opened over the field and Item chosen, once the Item menu's list has the cursor.</summary>
        internal static IEnumerator OpenItemMenu(UseCaseInput input)
        {
            yield return OpenPartyMenu(input);
            yield return SubmitUntil(() => FocusedItemRow >= 0, "the Item menu opened on its list");
        }

        /// <summary>
        /// The party menu opened over the field, Magic chosen and then the member in this place of the party, once the
        /// Magic menu's list has the cursor.
        /// </summary>
        internal static IEnumerator OpenMagicMenu(UseCaseInput input, int place)
        {
            yield return OpenPartyMenu(input);
            yield return MoveUntil(NavigationMoveEvent.Direction.Down, () => FocusedName == MAGIC, "the cursor reached Magic");
            yield return SubmitUntil(() => FocusedMember >= 0, "Magic chosen, the cursor on the party");
            yield return MoveUntil(NavigationMoveEvent.Direction.Down, () => FocusedMember == place, "the cursor reached the caster");
            yield return SubmitUntil(() => FocusedSpellRow >= 0, "the Magic menu opened on its list");
        }

        /// <summary>
        /// The party menu opened over the field, Equip chosen and then the member in this place of the party, once the
        /// Equip menu's first slot has the cursor.
        /// </summary>
        internal static IEnumerator OpenEquipMenu(UseCaseInput input, int place)
        {
            yield return OpenPartyMenu(input);
            yield return MoveUntil(NavigationMoveEvent.Direction.Down, () => FocusedName == EQUIP, "the cursor reached Equip");
            yield return SubmitUntil(() => FocusedMember >= 0, "Equip chosen, the cursor on the party");
            yield return MoveUntil(NavigationMoveEvent.Direction.Down, () => FocusedMember == place, "the cursor reached the member");
            yield return SubmitUntil(() => FocusedEquipSlot >= 0, "the Equip menu opened on its slots");
        }

        /// <summary>
        /// The party menu opened over the field, Codex chosen and then a category, once the category's list has the
        /// cursor. The Codex opens on its first category, the categories a row.
        /// </summary>
        internal static IEnumerator OpenCodex(UseCaseInput input, string category)
        {
            yield return OpenPartyMenu(input);
            yield return MoveUntil(NavigationMoveEvent.Direction.Down, () => FocusedName == CODEX, "the cursor reached Codex");
            yield return SubmitUntil(() => FocusedCategory != null, "the Codex opened on its categories");
            yield return MoveUntil(NavigationMoveEvent.Direction.Right, () => FocusedCategory == category, "the cursor reached the category");
            yield return SubmitUntil(() => FocusedEntryRow >= 0, "the category listed, the cursor on its list");
        }

        /// <summary>The entry in the Codex's row with the cursor read, once the cursor is on its text.</summary>
        internal static IEnumerator ReadEntry()
        {
            yield return SubmitUntil(() => ShownParagraphs >= 0, "the entry read, the cursor on its text");
        }

        /// <summary>The cursor moved to one of the Equip menu's slots, from another: the slots are a column.</summary>
        internal static IEnumerator FocusEquipSlot(int slot)
        {
            NavigationMoveEvent.Direction direction = FocusedEquipSlot < slot ? NavigationMoveEvent.Direction.Down : NavigationMoveEvent.Direction.Up;

            yield return MoveUntil(direction, () => FocusedEquipSlot == slot, "the cursor reached the slot");
        }

        /// <summary>The slot with the cursor chosen, and the cursor moved down its list to a row of what it could take.</summary>
        internal static IEnumerator FocusEquipCandidate(int row)
        {
            yield return SubmitUntil(() => FocusedPieceRow >= 0, "the slot chosen, the cursor on its list");
            yield return MoveUntil(NavigationMoveEvent.Direction.Down, () => FocusedPieceRow == row, "the cursor reached the piece");
        }

        /// <summary>The cursor moved down the Codex's list to a row.</summary>
        internal static IEnumerator FocusEntryRow(int row) => FocusRowOf(ENTRIES, row);

        /// <summary>The cursor moved down the Magic menu's list to a row.</summary>
        internal static IEnumerator FocusSpellRow(int row) => FocusRowOf(SPELLS, row);

        /// <summary>
        /// The cursor moved down a menu's list to a row: down wraps within a page, so where it comes back to the page's
        /// first row, right takes it to the next page's.
        /// </summary>
        internal static IEnumerator FocusRowOf(string listName, int row)
        {
            float end = Time.realtimeSinceStartup + 10f;

            while (FocusedRowOf(listName) != row)
            {
                Assert.That(Time.realtimeSinceStartup, Is.LessThan(end), $"the cursor reached row {row}");

                int from = FocusedRowOf(listName);

                Move(NavigationMoveEvent.Direction.Down);

                yield return Wait.Seconds(0.3f);

                if (FocusedRowOf(listName) < from)
                {
                    Move(NavigationMoveEvent.Direction.Right);

                    yield return Wait.Seconds(0.3f);
                }
            }
        }

        /// <summary>
        /// The title taking the player's keys with New Game focused, a language chosen first if it asks for one, as on a
        /// first run. The language menu reads Confirm itself, so it is pressed on the keyboard. A menu drops every key
        /// until it has finished entering, after it has focused its first button, so the title has them once New Game
        /// moves down to Load Game and back.
        /// </summary>
        internal static IEnumerator ReachTitle(UseCaseInput input)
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
                    yield return input.Talk();
                }

                yield return Wait.Seconds(0.3f);
            }
        }
    }
}
