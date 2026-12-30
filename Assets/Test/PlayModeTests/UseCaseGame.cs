using System.Collections;
using System.Threading.Tasks;
using RPGFramework.Core;
using RPGFramework.Core.Databases;
using RPGFramework.Core.Memory;
using RPGFramework.Core.SaveData;
using RPGFramework.Core.Store;
using RPGFramework.Field.SharedTypes;
using RPGFramework.Field.SharedTypes.Constants;
using RPGFramework.Field.SharedTypes.Stores;
using RPGFramework.DI;
using RPGFramework.Field;
using RPGFramework.Hashing;
using RPGFramework.Localisation;
using RPGFramework.Menu.SharedTypes;
using RPGFramework.Menu.SharedTypes.Stores;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

namespace Test.PlayModeTests
{
    /// <summary>
    /// The game the use cases play: Core built once a run from the game's own installer, as the entry point builds it,
    /// and each use case a new playthrough begun at its field, as New Game begins one — its play time counting,
    /// as the countdown counts down beside it — the stack cleared to it.
    /// </summary>
    [AutoStaticsCleanup]
    internal static partial class UseCaseGame
    {
        internal const string FIELD_SCENE  = "FieldModule";
        internal const string BATTLE_SCENE = "BattleModule";
        internal const string TITLE_SCENE  = "MenuModule";

        private static ICoreModule            m_Core;
        private static UseCaseGlobalInstaller m_Installer;
        private static InputActionAsset       m_Actions;

        /// <summary>The scene of the module the game is in, as only the field records which module it is.</summary>
        internal static string Scene => SceneManager.GetActiveScene().name;

        /// <summary>Whether the menu module is open, over the field or on its own.</summary>
        internal static bool IsMenuOpen => SceneManager.GetSceneByName(TITLE_SCENE).isLoaded;

        internal static T Resolve<T>()
        {
            return m_Installer.Resolver.Resolve<T>();
        }

        /// <summary>A new playthrough, entering <paramref name="field" /> at <paramref name="spawn" />, once it takes the player's input.</summary>
        internal static IEnumerator Enter(string field, int spawn)
        {
            return Enter(field, spawn, null);
        }

        /// <summary>
        /// As <see cref="Enter(string,int)" />, the party following by <paramref name="followers" />, bound globally as a
        /// game's own would be; null for the field module's own.
        /// </summary>
        internal static IEnumerator Enter(string field, int spawn, IFollowerDriver followers)
        {
            yield return Wait.For(EnterAsync(field, spawn, followers));

            InputAction confirm = Action(UseCaseProject.CONFIRM);

            yield return Wait.Until(() => UseCaseField.Loaded() != null && confirm.enabled, 10f, $"{field} took the player's input");
        }

        /// <summary>As <see cref="Enter(string,int)" />, the game in English, for a use case that reads a line word for word.</summary>
        internal static IEnumerator EnterInEnglish(string field, int spawn)
        {
            yield return Enter(field, spawn);
            yield return Wait.For(Resolve<ILocalisationService>().SetCurrentLanguage("en-GB"));
        }

        /// <summary>What the Character Database calls a character in the game's language, its sheet loaded by the field.</summary>
        internal static string NameOf(string character)
        {
            Resolve<ICharacterDatabase>().TryGetDefinition(Fnv1a64.Hash(character), out CharacterDefinition definition);

            return Resolve<ILocalisationService>().Get(definition.NameKey);
        }

        /// <summary>The playthrough a save holds, begun as Load Game begins it and its field entered, once it takes the player's input.</summary>
        internal static IEnumerator Load(string file)
        {
            Resolve<ISaveDataService>().BeginSave(file);

            yield return Wait.For(m_Core.RequestModuleChangeAsync(UseCaseRouter.ENTER_FIELD));

            InputAction confirm = Action(UseCaseProject.CONFIRM);

            yield return Wait.Until(() => UseCaseField.Loaded() != null && confirm.enabled, 10f, $"{file}'s field took the player's input");
        }

        /// <summary>A menu opened over the field on an argument, as a field's script opens one.</summary>
        internal static IEnumerator OpenMenu(ulong menu, ulong argument)
        {
            Resolve<IMenuArgsStore>().Set(new MenuArgs(menu, argument));

            yield return Wait.For(m_Core.RequestModuleChangeAsync(FieldOutcomes.OPEN_MENU));
        }

        /// <summary>Cancel pressed until the menu has closed, as a player backs out of it.</summary>
        internal static IEnumerator CloseMenu(UseCaseInput input)
        {
            float end = UseCaseClock.Now + 8f;

            while (IsMenuOpen)
            {
                NUnit.Framework.Assert.That(UseCaseClock.Now, NUnit.Framework.Is.LessThan(end), "the menu closed within eight seconds");

                yield return input.Tap(input.Keyboard.escapeKey);
                yield return Wait.Seconds(0.25f);
            }
        }

        /// <summary>
        /// Cancel pressed until the placeholder battle has ended, as a player would: it listens a moment after its actions
        /// are on.
        /// </summary>
        internal static IEnumerator LoseBattle(UseCaseInput input)
        {
            float end = UseCaseClock.Now + 10f;

            while (Scene == BATTLE_SCENE)
            {
                NUnit.Framework.Assert.That(UseCaseClock.Now, NUnit.Framework.Is.LessThan(end), "the battle ended within ten seconds of Cancel");

                yield return input.Tap(input.Keyboard.escapeKey);
                yield return Wait.Seconds(0.25f);
            }
        }

        /// <summary>One of the game's actions, by map and name, which a module's input adapter enables while it takes input.</summary>
        internal static InputAction Action(string path)
        {
            m_Actions ??= LoadAsset<InputActionAsset>(UseCaseProject.ACTIONS);

            return m_Actions.FindAction(path, true);
        }

        /// <summary>
        /// Whether the module on top takes the player's input, which none does while one loads. The menus' is told by an
        /// action UI Toolkit never turns on by itself.
        /// </summary>
        internal static bool TakesInput()
        {
            return Action(UseCaseProject.CONFIRM).enabled || Action(UseCaseProject.BATTLE_CANCEL).enabled || Action(UseCaseProject.MENU_DELETE).enabled;
        }

        internal static byte ReadByte(string variable)
        {
            VariableDefinition definition = Find(variable);

            return Resolve<IMemoryService>().ReadByte(definition.Bank, (ushort)definition.Offset);
        }

        /// <summary>One element of an array, as a script names it <c>$CodexQuests[0]</c>.</summary>
        internal static byte ReadByte(string variable, int element)
        {
            VariableDefinition definition = Find(variable);

            return Resolve<IMemoryService>().ReadByte(definition.Bank, (ushort)definition.GetElementOffset(element));
        }

        internal static ushort ReadUshort(string variable)
        {
            VariableDefinition definition = Find(variable);

            return Resolve<IMemoryService>().ReadUshort(definition.Bank, (ushort)definition.Offset);
        }


        internal static int ReadInt(string variable)
        {
            VariableDefinition definition = Find(variable);

            return Resolve<IMemoryService>().ReadInt(definition.Bank, (ushort)definition.Offset);
        }

        internal static uint ReadUint(string variable)
        {
            VariableDefinition definition = Find(variable);

            return Resolve<IMemoryService>().ReadUint(definition.Bank, (ushort)definition.Offset);
        }

        /// <summary>A field of one record of a record variable, as a script names it <c>$Roster[0].Hp</c>.</summary>
        internal static uint ReadUint(string variable, int record, string field)
        {
            VariableDefinition definition = Find(variable);
            int                offset     = definition.GetElementOffset(record) + definition.GetFieldOffset(field);

            return Resolve<IMemoryService>().ReadUint(definition.Bank, (ushort)offset);
        }

        /// <summary>A field of one record of a record variable, as a script names it <c>$Roster[0].Attack</c>.</summary>
        internal static ushort ReadUshort(string variable, int record, string field)
        {
            VariableDefinition definition = Find(variable);
            int                offset     = definition.GetElementOffset(record) + definition.GetFieldOffset(field);

            return Resolve<IMemoryService>().ReadUshort(definition.Bank, (ushort)offset);
        }

        internal static float ReadFloat(string variable)
        {
            VariableDefinition definition = Find(variable);

            return Resolve<IMemoryService>().ReadFloat(definition.Bank, (ushort)definition.Offset);
        }

        /// <summary>A field of one record of a record variable, as a script names it <c>$PartyPoses[0].Facing</c>.</summary>
        internal static float ReadFloat(string variable, int record, string field)
        {
            VariableDefinition definition = Find(variable);
            int                offset     = definition.GetElementOffset(record) + definition.GetFieldOffset(field);

            return Resolve<IMemoryService>().ReadFloat(definition.Bank, (ushort)offset);
        }

        internal static ulong ReadUlong(string variable)
        {
            VariableDefinition definition = Find(variable);

            return Resolve<IMemoryService>().ReadUlong(definition.Bank, (ushort)definition.Offset);
        }

        /// <summary>What the Variable Map says a variable begins a new game at.</summary>
        internal static ulong DefaultOf(string variable)
        {
            return Find(variable).DefaultValue;
        }

        internal static bool ReadBool(string variable)
        {
            VariableDefinition definition = Find(variable);

            return Resolve<IMemoryService>().ReadBool(definition.Bank, (ushort)definition.Offset);
        }

        internal static void WriteBool(string variable, bool value)
        {
            VariableDefinition definition = Find(variable);

            Resolve<IMemoryService>().WriteBool(definition.Bank, (ushort)definition.Offset, value);
        }

        /// <summary>One element of an array, as a script names it <c>$CodexQuests[0]</c>.</summary>
        internal static void WriteByte(string variable, int element, byte value)
        {
            VariableDefinition definition = Find(variable);

            Resolve<IMemoryService>().WriteByte(definition.Bank, (ushort)definition.GetElementOffset(element), value);
        }

        /// <summary>A field of one record of a record variable, as a script names it <c>$Roster[0].Hp</c>.</summary>
        internal static void WriteUint(string variable, int record, string field, uint value)
        {
            VariableDefinition definition = Find(variable);
            int                offset     = definition.GetElementOffset(record) + definition.GetFieldOffset(field);

            Resolve<IMemoryService>().WriteUint(definition.Bank, (ushort)offset, value);
        }

        private static VariableDefinition Find(string variable)
        {
            Resolve<IVariableMap>().TryGetVariable(variable, out VariableDefinition definition);

            return definition;
        }

        private static async Task EnterAsync(string field, int spawn, IFollowerDriver followers)
        {
            TurnActionsOff();

            if (m_Core == null)
            {
                m_Installer = UseCaseGlobalInstaller.Create(LoadAsset<GlobalInstallerBase>(UseCaseProject.GAME_INSTALLER));
                m_Core      = await CoreModuleFactory.Create(m_Installer, FieldConstants.MODULE_ID);

                m_Installer.UseFollowers(followers);
                BeginPlaythrough(field, spawn);

                await m_Core.StartAsync();
                return;
            }

            m_Installer.UseFollowers(followers);
            BeginPlaythrough(field, spawn);

            await m_Core.RequestModuleChangeAsync(UseCaseRouter.ENTER_FIELD);
        }

        // Each test's input begins with every one of the game's actions on, and a module turns off only its own: the
        // battle's would say the game takes input, and the clock run through every load, until a battle had been fought.
        private static void TurnActionsOff()
        {
            Action(UseCaseProject.CONFIRM).Disable();
            Action(UseCaseProject.BATTLE_CANCEL).Disable();
            Action(UseCaseProject.MENU_DELETE).Disable();
        }

        private static void BeginPlaythrough(string field, int spawn)
        {
            Resolve<ISaveDataService>().BeginNewGame();
            Resolve<IPlayTimeStore>().StartCounting();

            Resolve<IFieldArgsStore>().Set(new FieldArgs(Fnv1a64.Hash(field), spawn));
        }

        // The tests run in the editor, where the game's assets are read by path; the entry point holds them in a scene.
        private static T LoadAsset<T>(string path) where T : Object
        {
#if UNITY_EDITOR
            return UnityEditor.AssetDatabase.LoadAssetAtPath<T>(path);
#else
            return null;
#endif
        }
    }
}
