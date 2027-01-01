using UnityEngine;

namespace Test.PlayModeTests
{
    /// <summary>
    /// What differs between the two projects' use cases: the game's installer and actions, the variables their scripts
    /// store into, the characters they name, how their Item menus list key items, and which way is up.
    /// </summary>
    internal static class UseCaseProject
    {
        internal const string GAME_INSTALLER = "Assets/DiInstallers/TestGlobalInstaller.asset";
        internal const string ACTIONS        = "Assets/InputSystem_Actions.inputactions";
        internal const string CONFIRM        = "Field/Confirm";
        internal const string BATTLE_CANCEL  = "Battle/Cancel";
        internal const string MENU_DELETE    = "UI/Delete";
        internal const string BATTLE_RESULT  = "TestLastBattleResult";
        internal const string COUNTDOWN_LEFT = "TestCountdownLeft";
        internal const string ANSWER         = "TestChoiceAnswer";
        internal const string MUSIC_PLAYING  = "TestMusicPlaying";
        internal const string GAME_OVER_FIELD = "GameOver";
        internal const string STAND_X         = "TestStandX";
        internal const string STAND_Y         = "TestStandY";
        internal const string STAND_Z         = "TestStandZ";
        internal const string STAND_DIRECTION = "TestStandDirection";
        internal const string IN_RANGE        = "TestInRange";
        internal const string PARTY_SLOT         = "TestPartySlot";
        internal const string CHARACTER_JOINED   = "TestCharacterJoined";
        internal const string FIRST_CHARACTER    = "TestCharacterSquall";
        internal const string SECOND_CHARACTER   = "TestCharacterQuistis";
        internal const string THIRD_CHARACTER    = "TestCharacterZell";
        internal const string UNJOINED_CHARACTER = "TestCharacterSelphie";
        internal const string ITEM_COUNT         = "TestItemCount";

        // Where UseCaseStatuses keeps whether the leader is poisoned.
        internal const string HAS_STATUS = "TestHasStatus";

        // UseCaseCodex's entry, its category, the element of the category's array it keeps its state in, and where the
        // script reads it.
        internal const string CODEX_ENTRY    = "OldLetter";
        internal const string CODEX_CATEGORY = "Quests";
        internal const string CODEX_ARRAY    = "CodexQuests";
        internal const int    CODEX_ELEMENT  = 0;
        internal const string CODEX_STATE    = "TestCodexState";

        // The bestiary, its array, and the element and row of Slime, every enemy of the Slimes the battle use cases fight:
        // the first entry, listed first, as the bestiary lists every place.
        internal const string BESTIARY       = "Bestiary";
        internal const string BESTIARY_ARRAY = "CodexBestiary";
        internal const int    SLIME_ELEMENT  = 0;
        internal const int    SLIME_ROW      = 0;

        // UseCaseItemUse's member out of the party: the unjoined character, roster record 3, joined and shown fourth among
        // the Item menu's members.
        internal const int RESERVE_RECORD = 3;
        internal const int RESERVE_PLACE  = 3;

        // UseCasePartySelect's member left out of the party, first in the reserve, and where UseCaseCharacterLocked's locked
        // character, the second, is in party select: in the party, in its second slot.
        internal const string RESERVE_CHARACTER = "TestCharacterZell";
        internal const bool   LOCKED_IN_RESERVE = false;
        internal const int    LOCKED_PLACE      = 1;

        // UseCaseNameEntry's pet, whom the Character Database has and the roster does not.
        internal const string PET = "TestPet";

        // Which way an entity faces, as GET_ENTITY_DIRECTION reads it: a 2D turn is anticlockwise from up the screen.
        internal const float FACING_RIGHT  = 90f;
        internal const float MARKER_FACING = 90f;

        internal static Vector3 Up => Vector3.up;

        // The way an unturned spawn point faces the player.
        internal static Vector3 Ahead => Vector3.forward;

        // Whether the Item menu lists key items apart, under an entry of their own after Sort.
        internal static bool KeyItemsApart => true;

        // Whether UseCaseNameEntry names a pet, PET, before the first character.
        internal static bool NamesAPet => true;

        // Where UseCaseScrollToPoint scrolls the view.
        internal static Vector3 ScrollPoint => new Vector3(-2f, 0f, 7f);
    }
}
