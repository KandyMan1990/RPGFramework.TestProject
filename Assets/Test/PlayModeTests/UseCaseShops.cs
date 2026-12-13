using System.Collections;
using System.Collections.Generic;
using RPGFramework.Core.Memory;
using RPGFramework.Core.Store;
using RPGFramework.Hashing;
using RPGFramework.Menu.UI;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UIElements;

namespace Test.PlayModeTests
{
    /// <summary>
    /// UseCaseShop, UseCaseMagicShop and UseCaseArmoury, and the Shop menu as their tests use it. Talked to, each gives 1,000 to spend:
    /// UseCaseShop says a line, opens the general store and gives 1 more once it closes, and UseCaseMagicShop opens the
    /// magic shop. The general store sells Potions at 40, Antidotes and Salts, and, once RareWares is on, a Tent at 1,500,
    /// more than the party then has; it gives 20 for a Potion, of which a new game holds three in its first slot. The magic
    /// shop sells a member Mends, Soothes and Embers by number. UseCaseArmoury opens the armoury, which sells two swords
    /// first that the leader alone can wear.
    /// </summary>
    internal static class UseCaseShops
    {
        internal const string GENERAL_STORE = "GeneralStore";
        internal const string RARE_WARES    = "RareWares";

        internal const string BUY = "Buy";

        internal const uint POTION_PRICE      = 40;
        internal const uint POTION_SELL_PRICE = 20;

        // The general store's wares before the rare ones are on sale, and the row the Tent is in once it is.
        internal const int COMMON_WARES = 3;
        internal const int TENT_ROW     = 3;

        // A key item, and its row among what the party carries: the first empty slot of a new game's.
        internal const string KEY_ITEM     = "GateKey";
        internal const int    KEY_ITEM_ROW = 3;

        // The armoury's.
        internal const int IRON_SWORD_ROW = 1;

        private const int SPAWN         = 14;
        private const int MAGIC_SPAWN   = 15;
        private const int ARMOURY_SPAWN = 16;

        private const string SELL           = "Sell";
        private const string WARES          = "Wares";
        private const string QUANTITY_PANEL = "QuantityPanel";
        private const string QUANTITY       = "Quantity";
        private const string UNUSABLE_CLASS = "rpg-unusable";
        private const string CANNOT_HAVE    = "rpg-cannot-have";

        internal static uint Money => UseCaseGame.ReadUint(CoreVariables.MONEY);

        /// <summary>The row of the shop's list with the cursor; -1 off the list.</summary>
        internal static int FocusedRow => UseCaseMenu.FocusedRowOf(WARES);

        /// <summary>How many rows the shop lists.</summary>
        internal static int ListedRows => UseCaseMenu.ListedRowsOf(WARES);

        /// <summary>Whether the shop is asking how many.</summary>
        internal static bool IsHowManyAsked => UseCaseMenu.Focused()?.name == QUANTITY_PANEL;

        /// <summary>How many the shop has been told, as it shows it.</summary>
        internal static uint HowMany => UseCaseMenu.ShownNumber(QUANTITY);

        internal static bool IsGreyed(int row) => UseCaseMenu.FindList(WARES).contentContainer[row].ClassListContains(UNUSABLE_CLASS);

        /// <summary>Whether a joined member is greyed, as one who cannot wear the piece with the cursor is.</summary>
        internal static bool CannotHave(int place) => FindMember(place).ClassListContains(CANNOT_HAVE);

        /// <summary>The element showing a field of a joined member as the piece with the cursor would make it.</summary>
        internal static PartyMemberNumberChange ShownChange(int place, string field)
        {
            return FindMember(place).Query<PartyMemberNumberChange>().Where(change => change.Field == field).First();
        }

        /// <summary>Whether the shopkeeper is saying a moment's line.</summary>
        internal static bool Says(ShopMoment moment)
        {
            UIDocument[] documents = Object.FindObjectsByType<UIDocument>();

            for (int i = 0; i < documents.Length; i++)
            {
                List<ShopLine> lines = documents[i].rootVisualElement?.Query<ShopLine>().ToList();

                for (int l = 0; lines != null && l < lines.Count; l++)
                {
                    if (lines[l].Moment == moment && lines[l].resolvedStyle.display == DisplayStyle.Flex)
                    {
                        return true;
                    }
                }
            }

            return false;
        }

        /// <summary>A new playthrough in front of UseCaseShop, not yet talked to.</summary>
        internal static IEnumerator Enter() => UseCaseGame.Enter(UseCaseField.WINDOWS, SPAWN);

        /// <summary>UseCaseShop talked to and its line dismissed, once the general store opens on its commands.</summary>
        internal static IEnumerator Open(UseCaseInput input)
        {
            yield return input.Talk();
            yield return Wait.Until(() => UseCaseDialogue.Shown() != null, 5f, "the shopkeeper's line shown");
            yield return UseCaseDialogue.Dismiss(input);
            yield return WaitForCommands();
        }

        /// <summary>A new playthrough in front of UseCaseMagicShop, talked to, once the magic shop's wares have the cursor.</summary>
        internal static IEnumerator EnterMagicShop(UseCaseInput input) => EnterWares(input, MAGIC_SPAWN);

        /// <summary>A new playthrough in front of UseCaseArmoury, talked to, once the armoury's wares have the cursor.</summary>
        internal static IEnumerator EnterArmoury(UseCaseInput input) => EnterWares(input, ARMOURY_SPAWN);

        /// <summary>Buy chosen, once the shop's wares have the cursor.</summary>
        internal static IEnumerator ChooseBuy() => UseCaseMenu.SubmitUntil(() => FocusedRow >= 0, "Buy chosen, the cursor on the wares");

        /// <summary>Sell chosen from Buy, once what the party carries has the cursor.</summary>
        internal static IEnumerator ChooseSell()
        {
            yield return UseCaseMenu.MoveUntil(NavigationMoveEvent.Direction.Right, () => UseCaseMenu.FocusedName == SELL, "the cursor reached Sell");
            yield return UseCaseMenu.SubmitUntil(() => FocusedRow >= 0, "Sell chosen, the cursor on what the party carries");
        }

        internal static IEnumerator FocusRow(int row) => UseCaseMenu.FocusRowOf(WARES, row);

        /// <summary>One of the row with the cursor bought or sold.</summary>
        internal static IEnumerator TradeOne()
        {
            yield return UseCaseMenu.SubmitUntil(() => IsHowManyAsked, "the shop asked how many");
            yield return UseCaseMenu.SubmitUntil(() => FocusedRow >= 0, "one traded, the cursor back on its row");
        }

        /// <summary>The row with the cursor chosen, of goods bought for a member, once one of them has the cursor.</summary>
        internal static IEnumerator ChooseForMember() => UseCaseMenu.SubmitUntil(() => UseCaseMenu.FocusedMember >= 0, "the shop asked whom for");

        /// <summary>The shop left, once its script has gone on and the field takes the player's input again.</summary>
        internal static IEnumerator Leave(UseCaseInput input)
        {
            InputAction confirm = UseCaseGame.Action(UseCaseProject.CONFIRM);

            yield return UseCaseGame.CloseMenu(input);
            yield return Wait.Until(() => confirm.enabled, 5f, "the field took the player's input again");
        }

        internal static void GiveKeyItem()
        {
            UseCaseGame.Resolve<IInventoryStore>().AddItem(Fnv1a64.Hash(KEY_ITEM), 1);
        }

        private static IEnumerator EnterWares(UseCaseInput input, int spawn)
        {
            yield return UseCaseGame.Enter(UseCaseField.WINDOWS, spawn);
            yield return input.Talk();
            yield return WaitForCommands();
            yield return ChooseBuy();
        }

        private static PartyMember FindMember(int place)
        {
            UIDocument[] documents = Object.FindObjectsByType<UIDocument>();

            for (int i = 0; i < documents.Length; i++)
            {
                PartyMember member = documents[i].rootVisualElement?.Query<PartyMember>().Where(shown => shown.Joined && shown.Place == place).First();

                if (member != null)
                {
                    return member;
                }
            }

            return null;
        }

        private static IEnumerator WaitForCommands()
        {
            return Wait.Until(() => UseCaseGame.IsMenuOpen && UseCaseMenu.FocusedName == BUY, 5f, "the shop opened on Buy");
        }
    }
}
