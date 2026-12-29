using RPGFramework.Battle;
using RPGFramework.Battle.Databases;
using RPGFramework.Battle.SharedTypes;
using RPGFramework.DI;
using RPGFramework.Field;
using RPGFramework.Field.SharedTypes;
using UnityEngine;

namespace Test.DebugRoom
{
    internal sealed class DebugRoomSceneInstaller : SceneInstallerBase
    {
        [SerializeField]
        private BattleEncounterDatabase m_Encounters;

        public override void InstallBindings(IDIContainer container)
        {
            container.BindSingleton<IDebugFieldNameLoader, DebugFieldNameLoader>();
            container.BindSingleton<IDebugSpawnPointLoader, DebugSpawnPointLoader>();
            container.BindSingleton<IDebugBattleArenaNameLoader, DebugBattleArenaNameLoader>();
            container.BindSingletonFromInstance<IDebugBattleEncounterDatabase>(m_Encounters);
        }
    }
}
