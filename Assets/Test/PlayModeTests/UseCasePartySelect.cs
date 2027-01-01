using System.Collections;
using System.Collections.Generic;
using NUnit.Framework;
using RPGFramework.Menu.UI;
using UnityEngine.UIElements;

namespace Test.PlayModeTests
{
    /// <summary>
    /// Party select as its use cases' tests move through it: a place by its side and its number, the party's slots or the
    /// reserve's, reached with the navigation events the menus' tests send, chosen with a submit and left with Cancel.
    /// UseCasePartySelectAllowed, from spawn point 23 of UseCaseSystem, allows it; UseCaseCharacterLocked, from 24, locks the
    /// second character and opens it; UseCasePartySelect, from spawn point 17 of UseCaseWindows, sets a party leaving
    /// <see cref="UseCaseProject.RESERVE_CHARACTER" /> first in the reserve, the second character in the second slot, opens
    /// it and adds 1 to the money once it closes.
    /// </summary>
    internal static class UseCasePartySelect
    {
        internal const int ALLOWED_SPAWN = 23;
        internal const int LOCKED_SPAWN  = 24;
        internal const int OPENED_SPAWN  = 17;

        // The party menu's entry, by the menu it opens.
        private const string ENTRY = "PartySelect";

        private const string LAYOUT       = "PartySelectMenu";
        private const string GREYED_CLASS = "rpg-greyed";
        private const string MARKED_CLASS = "rpg-marked";

        /// <summary>Whether party select is open, one of its places with the cursor.</summary>
        internal static bool IsOpen => FocusedPlace != null;

        /// <summary>Whether the party menu's entry for party select is greyed.</summary>
        internal static bool IsEntryGreyed
        {
            get
            {
                MenuEntry entry = UseCaseMenu.FindEntry(ENTRY);

                Assert.That(entry, Is.Not.Null, "the party menu has an entry opening party select");

                return entry.ClassListContains(GREYED_CLASS);
            }
        }

        /// <summary>Whether a place is picked, to change places with the next chosen.</summary>
        internal static bool IsPicked(bool reserve, int place) => FindPlace(reserve, place).ClassListContains(MARKED_CLASS);

        /// <summary>Once a use case's script has opened party select and a place has the cursor.</summary>
        internal static IEnumerator WaitUntilOpen() => Wait.Until(() => IsOpen, 10f, "party select opened");

        /// <summary>A place picked, the cursor moved to it first.</summary>
        internal static IEnumerator Pick(bool reserve, int place)
        {
            yield return Focus(reserve, place);
            yield return UseCaseMenu.SubmitUntil(() => IsPicked(reserve, place), $"place {place} of the {Side(reserve)} picked");
        }

        /// <summary>
        /// The place picked and another changing places, the cursor moved to the other first: done once nothing is
        /// picked.
        /// </summary>
        internal static IEnumerator ChangeWith(bool pickedReserve, int picked, bool reserve, int place)
        {
            yield return Focus(reserve, place);
            yield return UseCaseMenu.SubmitUntil(() => !IsPicked(pickedReserve, picked), $"place {place} of the {Side(reserve)} changed with the one picked");
        }

        /// <summary>A place of one of the parties shown picked, and then a place of another, the two changing places.</summary>
        internal static IEnumerator ChangeBetween(int party, int place, int otherParty, int otherPlace)
        {
            yield return Focus(party, place);
            yield return UseCaseMenu.SubmitUntil(() => FindPlace(party, place).ClassListContains(MARKED_CLASS), $"place {place} of party {party} picked");
            yield return Focus(otherParty, otherPlace);
            yield return UseCaseMenu.SubmitUntil(() => !FindPlace(party, place).ClassListContains(MARKED_CLASS), $"place {otherPlace} of party {otherParty} changed with the one picked");
        }

        /// <summary>How many parties are to be seen.</summary>
        internal static int PartiesShown
        {
            get
            {
                List<PartyMember> leaders = UseCaseMenu.FindAll<PartyMember>(LAYOUT).FindAll(member => !member.Reserve && member.Place == 0);

                return leaders.FindAll(leader => leader.worldBound.width > 0f).Count;
            }
        }

        /// <summary>A place chosen once, the cursor moved to it first, as a player tries a place the menu may refuse.</summary>
        internal static IEnumerator ChooseOnce(bool reserve, int place)
        {
            yield return Focus(reserve, place);

            UseCaseMenu.Submit();

            yield return Wait.Seconds(0.5f);
        }

        /// <summary>Cancel pressed once, as a player leaves or tries to; done half a second on.</summary>
        internal static IEnumerator Cancel(UseCaseInput input)
        {
            yield return input.Tap(input.Keyboard.escapeKey);
            yield return Wait.Seconds(0.5f);
        }

        // Across to the place's side, then down it until the place has the cursor, each side's column wrapping.
        private static IEnumerator Focus(bool reserve, int place)
        {
            if (FocusedPlace.Reserve != reserve)
            {
                NavigationMoveEvent.Direction across = reserve ? NavigationMoveEvent.Direction.Right : NavigationMoveEvent.Direction.Left;

                yield return UseCaseMenu.MoveUntil(across, () => FocusedPlace?.Reserve == reserve, $"the cursor on the {Side(reserve)}");
            }

            yield return UseCaseMenu.MoveUntil(NavigationMoveEvent.Direction.Down, () => FocusedPlace?.Place == place, $"the cursor on place {place} of the {Side(reserve)}");
        }

        // Across to the party's column, a column at a time, then down it.
        private static IEnumerator Focus(int party, int place)
        {
            NavigationMoveEvent.Direction across = party > ColumnOf(FocusedPlace) ? NavigationMoveEvent.Direction.Right : NavigationMoveEvent.Direction.Left;

            yield return UseCaseMenu.MoveUntil(across, () => ColumnOf(FocusedPlace) == party, $"the cursor on party {party}");
            yield return UseCaseMenu.MoveUntil(NavigationMoveEvent.Direction.Down, () => FocusedPlace?.Place == place, $"the cursor on place {place} of party {party}");
        }

        // The reserve's is after every party's.
        private static int ColumnOf(PartyMember member) => member == null ? -1 : member.Reserve ? int.MaxValue : member.Party;

        private static string Side(bool reserve) => reserve ? "reserve" : "party";

        private static PartyMember FocusedPlace
        {
            get
            {
                PartyMember member = UseCaseMenu.Focused() as PartyMember;

                for (VisualElement parent = member?.parent; parent != null; parent = parent.parent)
                {
                    if (parent.name == LAYOUT)
                    {
                        return member;
                    }
                }

                return null;
            }
        }

        private static PartyMember FindPlace(int party, int place)
        {
            return UseCaseMenu.FindAll<PartyMember>(LAYOUT).Find(candidate => !candidate.Reserve && candidate.Party == party && candidate.Place == place);
        }

        private static PartyMember FindPlace(bool reserve, int place)
        {
            PartyMember member = UseCaseMenu.FindAll<PartyMember>(LAYOUT).Find(candidate => candidate.Reserve == reserve && candidate.Place == place);

            Assert.That(member, Is.Not.Null, $"party select shows place {place} of the {Side(reserve)}");

            return member;
        }
    }
}
