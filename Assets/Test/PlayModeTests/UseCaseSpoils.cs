using System.Collections;
using System.Collections.Generic;
using RPGFramework.Core.Memory;
using RPGFramework.Core.Store;
using RPGFramework.Menu.UI;
using UnityEngine.InputSystem;
using UnityEngine.UIElements;

namespace Test.PlayModeTests
{
    /// <summary>
    /// The victory screens as their tests use them. Each use case puts the first two members in the party and fights two
    /// Wolves, which the placeholder battle beats after three seconds: 60 experience for each member standing, 24 money and two
    /// Potions. UseCaseBattleSpoils begins the leader at 90 experience, ten short of level 2.
    /// </summary>
    internal static class UseCaseSpoils
    {
        // The spawn points of UseCaseBattleSpoils, UseCaseBattleNoExperience and UseCaseBattleNoSpoils.
        internal const int SPOILS        = 27;
        internal const int NO_EXPERIENCE = 28;
        internal const int NOTHING       = 29;

        internal const uint BEFORE = 90;
        internal const uint AFTER  = 150;
        internal const uint MONEY  = 24;
        internal const int  WON    = 2;

        // The second member's roster record.
        internal const int SECOND = 1;

        // The words a page shows only where they are so, by their classes.
        internal const string LEVEL_UP = "rpg-spoils-level-up";
        internal const string NONE_WON = "rpg-spoils-none";
        internal const string NO_ROOM  = "rpg-spoils-no-room";

        private const string LAYOUT = "SpoilsMenu";

        private static ILevelStore Levels => UseCaseGame.Resolve<ILevelStore>();

        internal static uint Experience(int record) => Levels.GetExperience(record);

        internal static int Level(int record) => Levels.GetLevel(record);

        internal static uint Money => UseCaseGame.ReadUint(CoreVariables.MONEY);

        /// <summary>Whether a page of the victory screens has the cursor, waiting for a press.</summary>
        internal static bool IsPageShown => Focused != null;

        private static SpoilsPage Focused => UseCaseMenu.Focused() as SpoilsPage;

        /// <summary>A new playthrough in English at one of the use cases, talked to, once its battle has started.</summary>
        internal static IEnumerator StartBattle(UseCaseInput input, int spawn)
        {
            yield return UseCaseGame.EnterInEnglish(UseCaseField.SYSTEM, spawn);
            yield return input.Talk();
            yield return Wait.Until(() => UseCaseGame.Scene == UseCaseGame.BATTLE_SCENE, 10f, "the battle started");
        }

        /// <summary>As <see cref="StartBattle" />, the battle won and the first page of the victory screens shown.</summary>
        internal static IEnumerator Win(UseCaseInput input, int spawn)
        {
            yield return StartBattle(input, spawn);
            yield return WaitForScreens();
        }

        internal static IEnumerator WaitForScreens()
        {
            return Wait.Until(() => IsPageShown, 15f, "the battle was won and the victory screens opened");
        }

        /// <summary>A press that starts the count, once the leader has gained some of their experience.</summary>
        internal static IEnumerator StartCount()
        {
            return UseCaseMenu.SubmitUntil(() => Experience(UseCaseItems.LEADER) > BEFORE, "a press started the count");
        }

        /// <summary>Presses until the page shows the goods won, the first page or a later one.</summary>
        internal static IEnumerator TurnToGoods()
        {
            return UseCaseMenu.SubmitUntil(() => ShownRow() != null, "the page with the goods won was reached");
        }

        /// <summary>Presses until the screens have closed and the field takes the player back, so the game is at rest.</summary>
        internal static IEnumerator Leave()
        {
            InputAction confirm = UseCaseGame.Action(UseCaseProject.CONFIRM);

            yield return UseCaseMenu.SubmitUntil(() => !UseCaseGame.IsMenuOpen, "the last press closed the victory screens");
            yield return Wait.Until(() => UseCaseField.IsLoaded(UseCaseField.SYSTEM) && confirm.enabled, 15f, "UseCaseSystem took the player back");
        }

        /// <summary>Whether the page has come in: its stylesheet moves or fades it from where this class puts it.</summary>
        internal static bool IsPageIn => !Focused.ClassListContains("rpg-page-out");

        /// <summary>A part of the victory screens' layout, by its name.</summary>
        internal static VisualElement Part(string name) => UseCaseMenu.FindAll<VisualElement>(LAYOUT).Find(part => part.name == name);

        /// <summary>Whether a member's words of a class show on the page, the members in the party's order.</summary>
        internal static bool Says(int place, string words) => IsShown(Member(place), words);

        /// <summary>Whether the first row of goods says there was no room for them all.</summary>
        internal static bool SaysNoRoom() => IsShown(ShownRow(), NO_ROOM);

        /// <summary>The first row of goods on the page; null where it shows none.</summary>
        private static SpoilsGoodsRow ShownRow()
        {
            List<SpoilsGoodsRow> rows = UseCaseMenu.FindAll<SpoilsGoodsRow>(LAYOUT);

            for (int i = 0; i < rows.Count; i++)
            {
                if (UseCaseUI.IsDisplayed(rows[i]))
                {
                    return rows[i];
                }
            }

            return null;
        }

        private static PartyMember Member(int place)
        {
            List<PartyMember> members = UseCaseMenu.FindAll<PartyMember>(LAYOUT);

            return members.Find(m => m.Place == place && UseCaseUI.IsDisplayed(m));
        }

        private static bool IsShown(VisualElement holder, string words)
        {
            return UseCaseUI.IsDisplayed(holder.Q(className: words));
        }
    }
}
