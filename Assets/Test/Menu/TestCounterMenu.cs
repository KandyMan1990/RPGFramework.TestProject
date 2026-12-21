using System.Threading.Tasks;
using RPGFramework.Audio;
using RPGFramework.Core;
using RPGFramework.Core.Audio;
using RPGFramework.Core.Input;
using RPGFramework.Core.Memory;
using RPGFramework.Menu;
using RPGFramework.Menu.SharedTypes;
using RPGFramework.Menu.SharedTypes.Constants;
using RPGFramework.Menu.SharedTypes.Stores;
using RPGFramework.Menu.SubMenus;

namespace Test.Menu
{
    /// <summary>
    /// A menu of the test project's own, opened on a number, which it shows; its entries open the Shop menu on the General
    /// Store and another counter on 7, as a menu of a game's own opens another on something.
    /// </summary>
    [MenuName(TestMenus.COUNTER, MenuArgumentType.Number)]
    internal interface ITestCounterMenu : IMenu
    {
        [MenuCommand]
        void OpenGeneralStore();

        [MenuCommand]
        void OpenCounterOnSeven();
    }

    internal sealed partial class TestCounterMenu : Menu<ITestCounterMenuUI>, ITestCounterMenu
    {
        private const ulong SEVEN = 7;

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

        void ITestCounterMenu.OpenGeneralStore()
        {
            Open(MenuIds.Shop, TestShops.GeneralStore);
        }

        void ITestCounterMenu.OpenCounterOnSeven()
        {
            Open(TestMenus.Counter, SEVEN);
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

        private void Open(ulong menu, ulong argument)
        {
            PlaySound(m_SystemSounds.Confirm);
            m_ArgsStore.Set(new MenuArgs(menu, argument));
            m_MenuModule.PushMenu(menu).FireAndForget();
        }
    }
}
