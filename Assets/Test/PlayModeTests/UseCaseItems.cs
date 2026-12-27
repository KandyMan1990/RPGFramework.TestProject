using System.Collections;
using NUnit.Framework;
using RPGFramework.Core.Memory;
using RPGFramework.Core.Store;
using RPGFramework.Hashing;
using RPGFramework.Localisation;
using RPGFramework.Menu.UI;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UIElements;

namespace Test.PlayModeTests
{
    /// <summary>
    /// UseCaseItemUse and the Item menu as its tests use them. A new game holds three Potions in the first slot and a Tent
    /// in the third, every member's HP at its maximum, 100; talked to, the use case brings the leader's HP and the
    /// unjoined character's to 1, knocks out the second member, joins that character, and adds a Potion, a Tent, the
    /// Horn, which lands in the fourth slot, Salts, which lands in the first empty slot after it, and three Ironworts after
    /// them. An Ironwort raises a member's maximum HP by 15, to no more than 120, and says so.
    /// </summary>
    internal static class UseCaseItems
    {
        internal const int SPAWN = 22;

        internal const string POTION = "Potion";
        internal const string TENT   = "Tent";
        internal const string HORN   = "Horn";
        internal const string SALTS  = "Salts";

        internal const string IRONWORT = "Ironwort";

        // The leader's roster record, and the second member's, knocked out, in the party's second place.
        internal const int LEADER      = 0;
        internal const int KNOCKED_OUT = 1;

        // The Potions' and the Tent's rows, in the list the Item menu opens on.
        internal const int POTION_ROW = 0;
        internal const int TENT_ROW   = 2;

        // A member's HP at its maximum, on 1 after a Potion's 50, and back from 0 with Salts' eighth.
        internal const uint FULL    = 100;
        internal const uint HEALED  = 51;
        internal const uint REVIVED = 12;

        // The Horn's row where one list holds every slot: its slot's.
        private const int HORN_ROW = 3;

        // Salts' row: after the Tent's where key items are listed apart, its slot's where one list holds every slot.
        internal static int SaltsRow => UseCaseProject.KeyItemsApart ? TENT_ROW + 1 : HORN_ROW + 1;

        // The Ironworts' row, after Salts'.
        private static int IronwortRow => SaltsRow + 1;

        private const string HP     = "Hp";
        private const string MAX_HP = "MaxHp";

        internal static int Count(string item) => UseCaseGame.Resolve<IInventoryStore>().GetItemCount(Fnv1a64.Hash(item));

        internal static uint Hp(int record) => UseCaseGame.ReadUint(CoreVariables.ROSTER, record, HP);

        internal static uint MaxHp(int record) => UseCaseGame.ReadUint(CoreVariables.ROSTER, record, MAX_HP);

        /// <summary>A new playthrough at UseCaseItemUse, talked to, once the field takes the player's input again.</summary>
        internal static IEnumerator Enter(UseCaseInput input)
        {
            yield return UseCaseGame.Enter(UseCaseField.SYSTEM, SPAWN);

            yield return input.Talk();

            InputAction confirm = UseCaseGame.Action(UseCaseProject.CONFIRM);

            yield return Wait.Until(() => Count(HORN) == 1 && confirm.enabled, 5f, "UseCaseItemUse gave the Horn and the field took the player's input again");
        }

        /// <summary>
        /// A new playthrough at UseCaseItemUse, talked to, in English, the Item menu opened and an Ironwort chosen, once the
        /// cursor is on the leader.
        /// </summary>
        internal static IEnumerator ChooseIronwort(UseCaseInput input)
        {
            yield return Enter(input);
            yield return Wait.For(UseCaseGame.Resolve<ILocalisationService>().SetCurrentLanguage("en-GB"));
            yield return UseCaseMenu.OpenItemMenu(input);
            yield return UseCaseMenu.MoveUntil(NavigationMoveEvent.Direction.Down, () => UseCaseMenu.FocusedItemRow == IronwortRow, "the cursor reached the Ironworts");
            yield return UseCaseMenu.SubmitUntil(() => UseCaseMenu.FocusedMember == 0, "an Ironwort chosen, the cursor on the leader");
        }

        /// <summary>The Ironwort chosen used on the leader, once the menu says what came of it.</summary>
        internal static IEnumerator UseIronwort()
        {
            UseCaseMenu.Submit();

            yield return Wait.Until(() => UseCaseMenu.ShownNotice != null, 5f, "the menu said what came of the Ironwort");
        }

        /// <summary>The notice shown closed by Confirm, once the cursor is back on the leader.</summary>
        internal static IEnumerator ReadNotice()
        {
            UseCaseMenu.Submit();

            yield return Wait.Until(() => UseCaseMenu.FocusedMember == 0, 5f, "the notice closed, the cursor back on the leader");
        }

        /// <summary>
        /// The cursor on the Horn's row from the Item menu's first: the first row of the key items, chosen from their
        /// entry, where the menu lists them apart, else its slot's row in the one list.
        /// </summary>
        internal static IEnumerator FocusHorn(UseCaseInput input)
        {
            if (!UseCaseProject.KeyItemsApart)
            {
                yield return UseCaseMenu.MoveUntil(NavigationMoveEvent.Direction.Down, () => UseCaseMenu.FocusedItemRow == HORN_ROW, "the cursor reached the Horn");
                yield break;
            }

            float end = Time.realtimeSinceStartup + 10f;

            while (UseCaseMenu.FocusedItemRow >= 0)
            {
                Assert.That(Time.realtimeSinceStartup, Is.LessThan(end), "cancel took the cursor back to Use");

                yield return input.Tap(input.Keyboard.escapeKey);
                yield return Wait.Seconds(0.3f);
            }

            yield return UseCaseMenu.MoveUntil(NavigationMoveEvent.Direction.Left, IsOnKeyItems, "the cursor reached Key Items");
            yield return UseCaseMenu.SubmitUntil(() => UseCaseMenu.FocusedItemRow == 0, "Key Items listed the Horn first");
        }

        private static bool IsOnKeyItems()
        {
            ItemMenuEntry entry = UseCaseMenu.Focused() as ItemMenuEntry;

            return entry != null && entry.Kinds != null && entry.Kinds.Length > 0;
        }
    }
}
