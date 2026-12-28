using RPGFramework.Battle.Databases;
using RPGFramework.Battle.Providers;
using RPGFramework.DI;
using UnityEngine;

namespace Test.Battle
{
    internal class BattleSceneInstaller : SceneInstallerBase
    {
        [SerializeField]
        private BattleAudioProvider m_AudioProvider;

        [SerializeField]
        private BattleEncounterDatabase m_Encounters;

        [SerializeField]
        private BattleEnemyGroupDatabase m_EnemyGroups;

        [SerializeField]
        private BattleEnemyDatabase m_Enemies;

        public override void InstallBindings(IDIContainer container)
        {
            container.BindSingletonFromInstance<IBattleAudioProvider>(m_AudioProvider);
            container.BindSingletonFromInstance<IBattleEncounterDatabase>(m_Encounters);
            container.BindSingletonFromInstance<IBattleEnemyGroupDatabase>(m_EnemyGroups);
            container.BindSingletonFromInstance<IBattleEnemyDatabase>(m_Enemies);

            container.BindSingleton<IBattleArenaDatabase, BattleArenaDatabase>();
        }
    }
}
