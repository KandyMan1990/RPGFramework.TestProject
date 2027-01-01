using System.Collections;
using NUnit.Framework;
using RPGFramework.Menu.UI;
using UnityEngine;
using UnityEngine.UIElements;

namespace Test.PlayModeTests
{
    /// <summary>
    /// The party menu's Order as its tests move through it, over UseCaseParty, whose party is three from its start: a place of
    /// the party reached with the navigation events the menus' tests send, and chosen with a submit.
    /// </summary>
    internal static class UseCaseOrder
    {
        // The party menu's entry, by its command.
        private const string ENTRY = "Order";

        private const string LAYOUT       = "PartyMenu";
        private const string GREYED_CLASS = "rpg-greyed";
        private const string MARKED_CLASS = "rpg-marked";

        /// <summary>The place of the party with the cursor; -1 off the party's own, on the reserve included.</summary>
        internal static int FocusedPlace
        {
            get
            {
                PartyMember member = UseCaseMenu.Focused() as PartyMember;

                return member != null && !member.Reserve ? member.Place : -1;
            }
        }

        internal static bool IsEntryFocused => UseCaseMenu.FocusedName == ENTRY;

        internal static bool IsEntryGreyed => UseCaseMenu.FindEntry(ENTRY).ClassListContains(GREYED_CLASS);

        /// <summary>Whether a place is picked, to change places with the next chosen.</summary>
        internal static bool IsPicked(int place)
        {
            return UseCaseMenu.FindAll<PartyMember>(LAYOUT).Find(member => !member.Reserve && member.Place == place).ClassListContains(MARKED_CLASS);
        }

        /// <summary>The party menu opened over the field and Order chosen, once the first place has the cursor.</summary>
        internal static IEnumerator Open(UseCaseInput input)
        {
            yield return UseCaseMenu.OpenPartyMenu(input);
            yield return UseCaseMenu.MoveUntil(NavigationMoveEvent.Direction.Down, () => IsEntryFocused, "the cursor on Order");
            yield return UseCaseMenu.SubmitUntil(() => FocusedPlace == 0, "the first of the party with the cursor");
        }

        /// <summary>A place picked, the cursor moved to it first.</summary>
        internal static IEnumerator Pick(int place)
        {
            yield return Focus(place);
            yield return UseCaseMenu.SubmitUntil(() => IsPicked(place), $"place {place} picked");
        }

        /// <summary>The place picked and another changing places, the cursor moved to the other first.</summary>
        internal static IEnumerator ChangeWith(int picked, int place)
        {
            yield return Focus(place);
            yield return UseCaseMenu.SubmitUntil(() => !IsPicked(picked), $"place {place} changed with the one picked");
        }

        /// <summary>The player sent left a while, whoever leads going ahead of the other.</summary>
        internal static IEnumerator WalkAhead(UseCaseInput input, string leader, string other)
        {
            Transform ahead  = UseCaseMovement.Body(leader);
            Transform behind = UseCaseMovement.Body(other);

            input.Hold(input.Keyboard.aKey);

            yield return Wait.Seconds(1f);

            input.Release(input.Keyboard.aKey);

            yield return Wait.Seconds(0.25f);

            Assert.That(behind.position.x - ahead.position.x, Is.GreaterThan(0.3f), $"how far {leader} is ahead of {other}");
        }

        private static IEnumerator Focus(int place)
        {
            yield return UseCaseMenu.MoveUntil(NavigationMoveEvent.Direction.Down, () => FocusedPlace == place, $"the cursor on place {place}");
        }
    }
}
