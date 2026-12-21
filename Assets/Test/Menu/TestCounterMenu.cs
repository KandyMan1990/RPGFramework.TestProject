using System.Threading.Tasks;
using RPGFramework.Audio;
using RPGFramework.Core;
using RPGFramework.Core.Audio;
using RPGFramework.Core.Input;
using RPGFramework.Core.Memory;
using RPGFramework.Menu;
using RPGFramework.Menu.SharedTypes;
using RPGFramework.Menu.SharedTypes.Stores;
using RPGFramework.Menu.SubMenus;

namespace Test.Menu
{
    /// <summary>A menu of the test project's own, opened on a number, which it shows.</summary>
    [MenuName(TestMenus.COUNTER, MenuArgumentType.Number)]
    internal interface ITestCounterMenu : IMenu
    {
    }

    internal sealed class TestCounterMenu : Menu<ITestCounterMenuUI>, ITestCounterMenu
    {
        protected override bool m_HidePreviousUIOnSuspend => true;

        private readonly IMenuArgsStore m_ArgsStore;

        public TestCounterMenu(ITestCounterMenuUI menuUI,
                               IInputRouter       inputRouter,
                               IMenuModule        menuModule,
                               ISfxPlayer         sfxPlayer,
                               ISystemSoundConfig systemSounds,
                               IVariableMap       variableMap,
                               IMemoryService     memoryService,
                               IChosenMemberStore chosenMember,
                               IMenuArgsStore     argsStore) : base(menuUI,
                                                                    inputRouter,
                                                                    menuModule,
                                                                    sfxPlayer,
                                                                    systemSounds,
                                                                    variableMap,
                                                                    memoryService,
                                                                    chosenMember)
        {
            m_ArgsStore = argsStore;
        }

        protected override Task OnEnterComplete()
        {
            m_MenuUI.ShowNumber(m_ArgsStore.Args.Argument);

            return base.OnEnterComplete();
        }

        protected override bool HandleAction(ulong action)
        {
            if (action == CoreActions.Cancel)
            {
                PlaySound(m_SystemSounds.Cancel);
                m_MenuModule.PopMenu().FireAndForget();
            }

            return true;
        }
    }
}
