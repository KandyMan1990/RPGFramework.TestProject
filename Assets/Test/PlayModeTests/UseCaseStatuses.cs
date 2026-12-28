using System.Collections;
using System.Collections.Generic;
using NUnit.Framework;
using RPGFramework.Core.Store;
using RPGFramework.Hashing;
using RPGFramework.Menu.UI;
using UnityEngine.InputSystem;
using UnityEngine.UIElements;

namespace Test.PlayModeTests
{
    /// <summary>
    /// UseCaseStatuses as its tests use it. A new game's members are well, their HP at its maximum, 100, with two Antidotes
    /// in the second slot; talked to, the use case brings the leader's HP to 50, knocks out the second member and poisons the
    /// leader, keeping what asking after the poison answers. Talked to again, it rests the party.
    /// </summary>
    internal static class UseCaseStatuses
    {
        internal const int SPAWN = 6;

        internal const string ANTIDOTE = "Antidote";

        // The leader's HP once poisoned.
        internal const uint HURT = 50;

        // The Antidotes' row in the list the Item menu opens on, and the party menu's layout by its name.
        private const int    ANTIDOTE_ROW = 1;
        private const string PARTY_LAYOUT = "PartyMenu";

        private const string HAS_STATUS_CLASS = "rpg-has-status";
        private const string STATUS_CLASS     = "rpg-member-status";

        private static readonly ulong m_Poison = Fnv1a64.Hash("Poison");

        internal static bool IsLeaderPoisoned => Store.HasStatus(UseCaseItems.LEADER, m_Poison);

        /// <summary>What GET_CHARACTER_STATUS answered last.</summary>
        internal static bool Answer => UseCaseGame.ReadBool(UseCaseProject.HAS_STATUS);

        /// <summary>Whether anyone in the roster has a status.</summary>
        internal static bool HasAnyoneAStatus
        {
            get
            {
                int roster = UseCaseGame.Resolve<IPartyStore>().RosterSize;

                for (int record = 0; record < roster; record++)
                {
                    if (Store.HasAnyStatus(record))
                    {
                        return true;
                    }
                }

                return false;
            }
        }

        /// <summary>The leader as the party menu shows them.</summary>
        internal static PartyMember LeaderInThePartyMenu => LeaderIn(PARTY_LAYOUT);

        /// <summary>The leader as the Item menu shows them among those an item can be used on.</summary>
        internal static PartyMember LeaderInTheItemMenu => LeaderIn(UseCaseMenu.ITEM_LAYOUT);

        /// <summary>A new playthrough at UseCaseStatuses, talked to, once the leader is poisoned and the field takes the player's input.</summary>
        internal static IEnumerator Enter(UseCaseInput input)
        {
            yield return UseCaseGame.Enter(UseCaseField.PARTY, SPAWN);

            yield return input.Talk();

            InputAction confirm = UseCaseGame.Action(UseCaseProject.CONFIRM);

            yield return Wait.Until(() => IsLeaderPoisoned && confirm.enabled, 5f, "UseCaseStatuses poisoned the leader and the field took the player's input again");
        }

        /// <summary>The Item menu opened and an Antidote chosen, once the cursor is on the leader.</summary>
        internal static IEnumerator ChooseAntidote(UseCaseInput input)
        {
            yield return UseCaseMenu.OpenItemMenu(input);
            yield return UseCaseMenu.MoveUntil(NavigationMoveEvent.Direction.Down, () => UseCaseMenu.FocusedItemRow == ANTIDOTE_ROW, "the cursor reached the Antidotes");
            yield return UseCaseMenu.SubmitUntil(() => UseCaseMenu.FocusedMember == 0, "an Antidote chosen, the cursor on the leader");
        }

        /// <summary>Whether a member is classed as having a status, as the style sheet colours one.</summary>
        internal static bool IsMarked(PartyMember member) => member.ClassListContains(HAS_STATUS_CLASS);

        /// <summary>How many statuses a member's icons show.</summary>
        internal static int ShownStatuses(PartyMember member)
        {
            List<VisualElement> statuses = member.Query(className: STATUS_CLASS).ToList();
            int                 shown    = 0;

            for (int i = 0; i < statuses.Count; i++)
            {
                if (statuses[i].resolvedStyle.display != DisplayStyle.None)
                {
                    shown++;
                }
            }

            return shown;
        }

        private static IStatusStore Store => UseCaseGame.Resolve<IStatusStore>();

        private static PartyMember LeaderIn(string layout)
        {
            List<PartyMember> members = UseCaseMenu.FindAll<PartyMember>(layout);

            for (int i = 0; i < members.Count; i++)
            {
                if (members[i].Place == 0)
                {
                    return members[i];
                }
            }

            Assert.Fail($"{layout} shows a leader");

            return null;
        }
    }
}
