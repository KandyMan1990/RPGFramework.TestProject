using System.Globalization;
using RPGFramework.Core.UI;
using RPGFramework.Localisation;
using RPGFramework.Menu;
using RPGFramework.Menu.SubMenus.UI;
using RPGFramework.Menu.UI;
using UnityEngine.UIElements;

namespace Test.Menu
{
    internal interface ITestCounterMenuUI : IMenuUI
    {
        void ShowNumber(ulong number);
    }

    internal sealed class TestCounterMenuUI : MenuUI<ITestCounterMenuUI>, ITestCounterMenuUI
    {
        private const string NUMBER = "Number";

        [LayoutElement(NUMBER)]
        private Label m_Number;

        public TestCounterMenuUI(IMenuUIProvider uiProvider, ILocalisationService localisationService, IMarkupService markupService) : base(uiProvider, localisationService, markupService)
        {
            m_Number = null;
        }

        void ITestCounterMenuUI.ShowNumber(ulong number)
        {
            m_Number.text = number.ToString(CultureInfo.InvariantCulture);
        }

        protected override void HookupUI()
        {
            m_Number = m_UIInstance.Q<Label>(NUMBER);
        }
    }
}
