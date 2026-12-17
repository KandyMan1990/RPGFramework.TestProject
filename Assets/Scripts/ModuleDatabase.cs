using System;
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
            return moduleId switch
                   {
                       FieldConstants.MODULE_ID        => new ModuleDefinition(typeof(IFieldModule), "FieldModule"),
                       MenuConstants.MODULE_ID         => new ModuleDefinition(typeof(IMenuModule), "MenuModule"),
                       BattleConstants.MODULE_ID       => new ModuleDefinition(typeof(IBattleModule), "BattleModule"),
                       //ModuleID.World => new ModuleDefinition(typeof(IWorldModule), "WorldModule"),
                       SplashScreenConstants.MODULE_ID => new ModuleDefinition(typeof(ISplashScreenModule), "SplashScreenModule"),
#if ENABLE_RPG_FRAMEWORK_DEBUG
                       DebugRoomConstants.MODULE_ID    => new ModuleDefinition(typeof(IDebugRoomModule), "DebugRoomModule"),
#endif
                       _                               => throw new InvalidOperationException($"{nameof(IModuleDatabase)}::{nameof(IModuleDatabase.GetModule)} Unknown module id {moduleId}")
                   };
        }
    }
}
