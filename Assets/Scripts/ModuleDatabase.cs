#if UNITY_EDITOR
using System;
#endif
using RPGFramework.Battle.SharedTypes;
using RPGFramework.Battle.SharedTypes.Constants;
using RPGFramework.Core.Databases;
#if ENABLE_RPG_FRAMEWORK_DEBUG
using RPGFramework.DebugRoom.SharedTypes;
using RPGFramework.DebugRoom.SharedTypes.Constants;
#endif
using RPGFramework.Field.SharedTypes;
using RPGFramework.Field.SharedTypes.Constants;
using RPGFramework.Menu.SharedTypes;
using RPGFramework.Menu.SharedTypes.Constants;
using Test.SplashScreen;
using Test.SplashScreen.Constants;

namespace Test
{
    internal sealed class ModuleDatabase : IModuleDatabase
    {
        ModuleDefinition IModuleDatabase.GetModule(byte moduleId)
        {
            switch (moduleId)
            {
                case FieldConstants.MODULE_ID:
                    return new ModuleDefinition(typeof(IFieldModule), "FieldModule");
                case MenuConstants.MODULE_ID:
                    return new ModuleDefinition(typeof(IMenuModule), "MenuModule");
                case BattleConstants.MODULE_ID:
                    return new ModuleDefinition(typeof(IBattleModule), "BattleModule");
                //case ModuleID.World:
                //    return new ModuleDefinition(typeof(IWorldModule), "WorldModule");
#if ENABLE_RPG_FRAMEWORK_DEBUG
                case DebugRoomConstants.MODULE_ID:
                    return new ModuleDefinition(typeof(IDebugRoomModule), "DebugRoomModule");
#endif
                case SplashScreenConstants.MODULE_ID:
#if !UNITY_EDITOR
                default:
#endif
                    return new ModuleDefinition(typeof(ISplashScreenModule), "SplashScreenModule");
#if UNITY_EDITOR
                default:
                    throw new InvalidOperationException($"{nameof(IModuleDatabase)}::{nameof(IModuleDatabase.GetModule)} Unknown module id {moduleId}");
#endif
            }
        }
    }
}
