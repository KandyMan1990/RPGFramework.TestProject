using System.Threading.Tasks;
using RPGFramework.Audio;
using RPGFramework.Audio.Music;
using RPGFramework.Audio.Sfx;
using RPGFramework.Battle.SharedTypes.Stores;
using RPGFramework.Battle.Stores;
using RPGFramework.Core;
using RPGFramework.Core.Audio;
using RPGFramework.Core.Databases;
using RPGFramework.Core.Dialogue;
using RPGFramework.Core.Dialogue.UI;
using RPGFramework.Core.Equipment;
using RPGFramework.Core.Items;
using RPGFramework.Core.Levels;
using RPGFramework.Core.Memory;
using RPGFramework.Core.SharedTypes;
using RPGFramework.Core.Shops;
using RPGFramework.Core.Spells;
using RPGFramework.Core.Transitions;
using RPGFramework.DI;
using RPGFramework.Field;
using RPGFramework.Field.SharedTypes.Stores;
using RPGFramework.Localisation;
using RPGFramework.Menu;
using RPGFramework.Menu.SharedTypes.Stores;
using RPGFramework.ModuleRouter;
using Test.Items;
using UnityEngine;
using UnityEngine.Audio;

namespace Test
{
    internal class TestGlobalInstaller : GlobalInstallerBase
    {
        [SerializeField]
        [Tooltip("Play music and sound from the bundles each provider's Build bundles writes, rather than from the providers. Build them first")]
        private bool m_AudioFromBundles;

        [SerializeField]
        private MusicAssetProvider m_MusicProvider;

        [SerializeField]
        [MusicChannels]
        private AudioMixerGroup[] m_MusicMixerGroups;

        [SerializeField]
        private SfxAssetProvider m_SfxProvider;

        [SerializeField]
        private AudioMixerGroup[] m_SfxMixerGroups;

        [SerializeField]
        private SystemSoundConfig m_SystemSoundConfig;

        [SerializeField]
        private DialogueWindowUIProvider m_DialogueWindowUIProvider;

        [SerializeField]
        private VariableMapAsset m_VariableMap;

        [SerializeField]
        private CharacterDatabase m_CharacterDatabase;

        [SerializeField]
        private TransitionConfig m_TransitionConfig;

        [SerializeField]
        private TransitionDatabase m_TransitionDatabase;

        [SerializeField]
        private ModuleRouterConfig m_ModuleRouterConfig;

        public override void InstallBindings(IDIContainer container)
        {
            container.BindSingleton<ILocalisationService, LocalisationService>().AsNonLazy();

            ISfxAssetProvider sfxProvider = m_AudioFromBundles ? new BundledSfxAssetProvider() : m_SfxProvider;
            ISfxPlayer        sfxPlayer   = new UnitySfxPlayer();
            sfxPlayer.SetSfxAssetProvider(sfxProvider);
            sfxPlayer.SetStemMixerGroups(m_SfxMixerGroups);
            container.BindSingletonFromInstance(sfxPlayer);

            IMusicAssetProvider musicProvider = m_AudioFromBundles ? new BundledMusicAssetProvider() : m_MusicProvider;
            IMusicPlayer        musicPlayer   = new UnityMusicPlayer();
            musicPlayer.SetMusicAssetProvider(musicProvider);
            musicPlayer.SetStemMixerGroups(m_MusicMixerGroups);
            container.BindSingletonFromInstance(musicPlayer);

#if ENABLE_RPG_FRAMEWORK_DEBUG
            // The players' own providers, so the debug room lists what they play.
            container.BindSingletonFromInstance((IDebugSfxAssetProvider)sfxProvider);
            container.BindSingletonFromInstance((IDebugMusicAssetProvider)musicProvider);
#endif

            container.BindSingletonFromInstance<ISystemSoundConfig>(m_SystemSoundConfig);
            container.BindSingletonFromInstance<ITransitionConfig>(m_TransitionConfig);
            container.BindSingletonFromInstance<ITransitionDatabase>(m_TransitionDatabase);
            container.BindSingletonFromInstance<IModuleRouterConfig>(m_ModuleRouterConfig);

            container.BindSingleton<IBattleArgsStore, BattleArgsStore>();
            container.BindSingleton<IBattleModeStore, BattleModeStore>();
            container.BindSingleton<IFieldArgsStore, FieldArgsStore>();
            container.BindSingleton<IGameOverFieldStore, GameOverFieldStore>();
            container.BindSingleton<IMenuArgsStore, MenuArgsStore>();

            container.BindSingleton<IModuleDatabase, ModuleDatabase>();
            container.BindSingleton<IDefaultModuleRouter, DefaultModuleRouter>();
            container.BindSingleton<IModuleRouter, TestModuleRouter>();
            container.BindSingleton<IFieldResumeDataStore, FieldResumeDataStore>();

            container.BindSingletonFromInstance<IDialogueWindowUIProvider>(m_DialogueWindowUIProvider);

            container.BindSingletonFromInstance<IMemoryServiceArgs>(m_VariableMap);
            container.BindSingletonFromInstance<ITempMemoryArgs>(m_VariableMap);
            container.BindSingletonFromInstance<IVariableMap>(m_VariableMap);
            container.BindSingletonFromInstance<ICharacterDatabase>(m_CharacterDatabase);

            container.BindSingleton<IBattleCompleteStateStore, BattleCompleteStateStore>();
            container.BindSingleton<IBattleSpoilsStore, BattleSpoilsStore>();

            container.BindSingleton<IDialogueCommandDatabase, TestDialogueCommandDatabase>();
            container.BindSingleton<IItemEffectDatabase, TestItemEffectDatabase>();
            container.BindSingleton<ISpellStockStore, SpellStockStore>();
            container.BindSingleton<ISpellProvider, TestSpellProvider>();
            container.BindSingleton<IEquipmentProvider, TestEquipmentProvider>();
            container.BindSingleton<IGrowthProvider, TestGrowthProvider>();
            container.BindSingleton<IGoodsProviderDatabase, TestGoodsProviderDatabase>();
            container.BindSingleton<IShopProvider, TestShopProvider>();
        }

        public override Task Bootstrap(IDIResolver resolver)
        {
            ILocalisationService localisationService = resolver.Resolve<ILocalisationService>();
            return localisationService.InitialiseAsync();
        }
    }
}
