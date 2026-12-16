using System.Collections;
using System.Text;
using NUnit.Framework;
using RPGFramework.Core.SaveData;
using RPGFramework.Menu.UI;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UIElements;

namespace Test.PlayModeTests
{
    /// <summary>
    /// Name entry as its use case's tests move through it: letters and entries reached and chosen with the navigation
    /// events the menus' tests send, Cancel and Finish with the test's keyboard, and the text field, which that keyboard
    /// does not reach, given its text and its Enter. UseCaseNameEntry, from spawn point 18 of UseCaseWindows, opens it for
    /// the first character, the test project's for its pet before them, and adds 1 to the money once the last has closed.
    /// </summary>
    internal static class UseCaseNameEntry
    {
        private const int SPAWN = 18;

        private const string LAYOUT       = "NameEntryMenu";
        private const string TYPING_PANEL = "TypingPanel";
        private const string PARTY_LAYOUT = "PartyMenu";

        // Its entries, by the commands they run.
        private const string TYPE    = "Type";
        private const string DEFAULT = "Default";
        private const string CONFIRM = "Confirm";

        /// <summary>Whether name entry is open, something of its layout with the cursor.</summary>
        internal static bool IsOpen => IsFocusIn(LAYOUT);

        /// <summary>Whether its text field is open, with the cursor.</summary>
        internal static bool IsTyping => IsFocusIn(TYPING_PANEL);

        /// <summary>The name it shows, as made so far.</summary>
        internal static string Name
        {
            get
            {
                VisualElement places = UseCaseMenu.FindAll<NamePlaces>(LAYOUT)[0];
                StringBuilder name   = new StringBuilder();

                for (int i = 0; i < places.childCount; i++)
                {
                    name.Append(((Label)places[i]).text);
                }

                return name.ToString();
            }
        }

        /// <summary>The name kept for a character by their name's hash; null where none is.</summary>
        internal static string KeptFor(ulong character) => UseCaseGame.Resolve<ISaveDataService>().PreviewPlaythrough().ReadChosenName(character);

        /// <summary>The name the open party menu shows for one of the party's slots.</summary>
        internal static string ShownOnPartyMenu(int slot)
        {
            PartyMember member = UseCaseMenu.FindAll<PartyMember>(PARTY_LAYOUT).Find(candidate => !candidate.Joined && !candidate.Reserve && candidate.Place == slot);

            Assert.That(member, Is.Not.Null, $"the party menu shows slot {slot}");

            return member.Q<PartyMemberName>().text;
        }

        /// <summary>The use case talked to, once name entry has opened for the first character it names.</summary>
        internal static IEnumerator Open(UseCaseInput input)
        {
            yield return UseCaseGame.Enter(UseCaseField.WINDOWS, SPAWN);
            yield return input.Talk();
            yield return WaitUntilOpen();
        }

        /// <summary>As <see cref="Open" />, once it has opened for the first character, a pet before them left with its own name.</summary>
        internal static IEnumerator OpenOnLeader(UseCaseInput input)
        {
            yield return Open(input);

            if (UseCaseProject.NamesAPet)
            {
                yield return LeaveToNext(input);
            }
        }

        private static IEnumerator WaitUntilOpen() => Wait.Until(() => IsOpen, 10f, "name entry opened");

        /// <summary>The name's last letter taken off by Cancel, and the letter with the cursor, the first as it opens, chosen.</summary>
        internal static IEnumerator ChangeLastLetter(UseCaseInput input)
        {
            int length = Name.Length;

            yield return UseCaseMenu.TapUntil(input, input.Keyboard.escapeKey, () => Name.Length < length, "Cancel took the last letter off");

            length = Name.Length;

            yield return UseCaseMenu.SubmitUntil(() => Name.Length > length, "the letter with the cursor added");
        }

        /// <summary>Every letter taken off by Cancel.</summary>
        internal static IEnumerator Clear(UseCaseInput input) => UseCaseMenu.TapUntil(input, input.Keyboard.escapeKey, () => Name.Length == 0, "Cancel took every letter off");

        /// <summary>The character's own name put back, from Confirm, which Default is above.</summary>
        internal static IEnumerator PutDefaultBack()
        {
            yield return UseCaseMenu.MoveUntil(NavigationMoveEvent.Direction.Up, () => UseCaseMenu.FocusedName == DEFAULT, "the cursor reached Default");
            yield return UseCaseMenu.SubmitUntil(() => Name.Length > 0, "the character's own name put back");
        }

        /// <summary>The cursor sent to Confirm by Finish, and Confirm chosen once, as a name the menu refuses is.</summary>
        internal static IEnumerator Confirm(UseCaseInput input)
        {
            yield return UseCaseMenu.TapUntil(input, input.Keyboard.pKey, () => UseCaseMenu.FocusedName == CONFIRM, "Finish sent the cursor to Confirm");

            UseCaseMenu.Submit();
        }

        /// <summary>The last name confirmed, once the field takes the player's input again.</summary>
        internal static IEnumerator Leave(UseCaseInput input)
        {
            InputAction confirm = UseCaseGame.Action(UseCaseProject.CONFIRM);

            yield return Close(input);
            yield return Wait.Until(() => confirm.enabled, 5f, "the field took the player's input again");
        }

        /// <summary>The name confirmed, once name entry has opened again for the next the script names.</summary>
        internal static IEnumerator LeaveToNext(UseCaseInput input)
        {
            yield return Close(input);
            yield return WaitUntilOpen();
        }

        /// <summary>Type chosen, from a letter, once the text field has the cursor.</summary>
        internal static IEnumerator OpenField()
        {
            yield return UseCaseMenu.MoveUntil(NavigationMoveEvent.Direction.Left, () => UseCaseMenu.Focused() as MenuEntry != null, "the cursor reached the entries");
            yield return UseCaseMenu.MoveUntil(NavigationMoveEvent.Direction.Down, () => UseCaseMenu.FocusedName == TYPE, "the cursor reached Type");
            yield return UseCaseMenu.SubmitUntil(() => IsTyping, "the text field opened");
        }

        /// <summary>Text put in the open field in place of what it held.</summary>
        internal static void Type(string text)
        {
            Field.value = text;
        }

        /// <summary>Enter pressed in the open field, once it has closed.</summary>
        internal static IEnumerator EndTyping()
        {
            using (KeyDownEvent enter = KeyDownEvent.GetPooled('\0', KeyCode.Return, EventModifiers.None))
            {
                Field.Q<TextElement>().SendEvent(enter);
            }

            yield return Wait.Until(() => IsOpen && !IsTyping, 5f, "the text field closed");
        }

        private static IEnumerator Close(UseCaseInput input)
        {
            yield return Confirm(input);
            yield return Wait.Until(() => !UseCaseGame.IsMenuOpen, 10f, "name entry closed");
        }

        private static TextField Field => UseCaseMenu.FindAll<TextField>(LAYOUT)[0];

        private static bool IsFocusIn(string name)
        {
            for (VisualElement element = UseCaseMenu.Focused(); element != null; element = element.parent)
            {
                if (element.name == name)
                {
                    return true;
                }
            }

            return false;
        }
    }
}
