using System;
using System.Collections;
using RPGFramework.Core.Store;
using RPGFramework.Hashing;
using UnityEngine.InputSystem;

namespace Test.PlayModeTests
{
    /// <summary>
    /// What the use cases of the opcodes that change the members themselves share. The field's party is three, the first
    /// three roster records, each at level 1 with 100 HP of 100 and no experience.
    /// </summary>
    internal static class UseCaseMembers
    {
        // The spawn points of UseCaseTrap, UseCaseSpring, UseCaseQuestReward and UseCaseLateJoiner.
        internal const int TRAP   = 10;
        internal const int SPRING = 11;
        internal const int QUEST  = 12;
        internal const int LATE   = 13;

        internal const int PARTY = 3;

        // The average level of everyone given 300 experience, at 3, 4 and 3.
        internal const int PARTYS_LEVEL = 3;

        /// <summary>The roster record of whoever UseCaseLateJoiner has join; -1 while no record is theirs.</summary>
        internal static int LateRecord => Party.FindRecord(LateCharacter);

        internal static bool HasLateJoined => LateRecord >= 0 && Party.HasJoined(LateRecord);

        private static ulong LateCharacter => Fnv1a64.Hash(UseCaseProject.UNJOINED_CHARACTER);

        private static IPartyStore Party => UseCaseGame.Resolve<IPartyStore>();

        /// <summary>Whether each of the party has so much HP.</summary>
        internal static bool AllHave(uint hitPoints)
        {
            for (int record = 0; record < PARTY; record++)
            {
                if (UseCaseItems.Hp(record) != hitPoints)
                {
                    return false;
                }
            }

            return true;
        }

        /// <summary>The use case talked to, once <paramref name="done" /> and the field takes the player's input again.</summary>
        internal static IEnumerator Talk(UseCaseInput input, Func<bool> done, string what)
        {
            yield return input.Talk();

            InputAction confirm = UseCaseGame.Action(UseCaseProject.CONFIRM);

            yield return Wait.Until(() => done() && confirm.enabled, 5f, what);
        }
    }
}
