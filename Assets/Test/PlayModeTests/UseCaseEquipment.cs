using System.Collections;
using RPGFramework.Core.Memory;
using RPGFramework.Core.Store;
using RPGFramework.Hashing;

namespace Test.PlayModeTests
{
    /// <summary>
    /// The leader's equipment as the Equip menu's tests use it. A new game dresses the leader in a BronzeSword and a
    /// LeatherVest, their accessory slot empty, and carries an IronSword, an OakRod, which the second member's character
    /// alone may wear, a ChainMail and a Charm. A member's Attack is their level, 1, and what they wear adds: the
    /// BronzeSword 4, the IronSword 9.
    /// </summary>
    internal static class UseCaseEquipment
    {
        internal const string BRONZE_SWORD = "BronzeSword";
        internal const string IRON_SWORD   = "IronSword";
        internal const string LEATHER_VEST = "LeatherVest";
        internal const string CHAIN_MAIL   = "ChainMail";
        internal const string CHARM        = "Charm";

        // The slots, in the order the equipment database declares them.
        internal const int WEAPON    = 0;
        internal const int ARMOUR    = 1;
        internal const int ACCESSORY = 2;

        // The leader's Attack with nothing on, in the BronzeSword, in the IronSword, and with the Charm beside it.
        internal const int BARE_ATTACK   = 1;
        internal const int ATTACK        = 5;
        internal const int RAISED_ATTACK = 10;
        internal const int BEST_ATTACK   = 12;

        internal const string ATTACK_FIELD = "Attack";
        internal const string RAISED       = "rpg-raised";

        internal static ulong Worn(int slot) => UseCaseGame.Resolve<IEquipmentStore>().GetEquipped(UseCaseItems.LEADER, slot);

        internal static bool IsWorn(int slot, string piece) => Worn(slot) == Fnv1a64.Hash(piece);

        internal static int Carried(string piece) => UseCaseGame.Resolve<IEquipmentInventoryStore>().GetItemCount(Fnv1a64.Hash(piece));

        internal static int Attack() => UseCaseGame.ReadUshort(CoreVariables.ROSTER, UseCaseItems.LEADER, ATTACK_FIELD);

        /// <summary>A new playthrough at UseCaseItemUse, not talked to, the Equip menu opened on the leader.</summary>
        internal static IEnumerator Enter(UseCaseInput input)
        {
            yield return UseCaseGame.Enter(UseCaseField.SYSTEM, UseCaseItems.SPAWN);
            yield return UseCaseMenu.OpenEquipMenu(input, UseCaseItems.LEADER);
        }

        /// <summary>The first piece listed for a slot put on the leader, once they wear it and the cursor is back on the slot.</summary>
        internal static IEnumerator PutOn(int slot, string piece)
        {
            yield return UseCaseMenu.FocusEquipSlot(slot);
            yield return UseCaseMenu.FocusEquipCandidate(0);

            UseCaseMenu.Submit();

            yield return Wait.Until(() => IsWorn(slot, piece) && UseCaseMenu.FocusedEquipSlot == slot, 5f, $"the leader put on the {piece}");
        }
    }
}
