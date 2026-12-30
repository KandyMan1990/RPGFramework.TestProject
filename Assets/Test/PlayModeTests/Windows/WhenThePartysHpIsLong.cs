using System.Collections;
using System.Collections.Generic;
using NUnit.Framework;
using RPGFramework.Core.Memory;
using RPGFramework.Core.Store;
using RPGFramework.Menu.SharedTypes.Constants;
using RPGFramework.Menu.UI;
using UnityEngine;
using UnityEngine.TestTools;
using UnityEngine.UIElements;

namespace Test.PlayModeTests.Windows
{
    /// <summary>
    /// Every member's HP at five digits, as the longest a game shows, in the Item and Magic menus' list of whom to use something on.
    /// </summary>
    [PrebuildSetup("Test.PlayModeTests.Editor.UseCaseBundles")]
    internal sealed class WhenThePartysHpIsLong
    {
        private const uint LONG = 99999;

        // The list of members, by its name in both layouts.
        private const string PARTY = "Party";

        private UseCaseInput m_Input;

        [SetUp]
        public void SetUp()
        {
            m_Input = new UseCaseInput();
        }

        [TearDown]
        public void TearDown()
        {
            m_Input.TearDown();
        }

        [UnityTest]
        public IEnumerator ThenTheItemMenuShowsEachMaximumWhole()
        {
            yield return Enter();
            yield return UseCaseGame.OpenMenu(MenuIds.Item, 0);
            yield return Wait.Until(() => UseCaseMenu.FocusedItemRow >= 0, 5f, "the Item menu opened on its list");
            yield return CheckTheMaximums(UseCaseMenu.ITEM_LAYOUT);
        }

        [UnityTest]
        public IEnumerator ThenTheMagicMenuShowsEachMaximumWhole()
        {
            yield return OpenTheMagicMenu();
            yield return CheckTheMaximums(UseCaseMenu.MAGIC_LAYOUT);
        }

        private static IEnumerator Enter()
        {
            yield return UseCaseGame.Enter(UseCaseField.SYSTEM, UseCaseItems.SPAWN);

            int records = UseCaseGame.Resolve<IPartyStore>().RosterSize;

            for (int record = 0; record < records; record++)
            {
                UseCaseGame.WriteUint(CoreVariables.ROSTER, record, CoreVariables.ROSTER_HP,     LONG);
                UseCaseGame.WriteUint(CoreVariables.ROSTER, record, CoreVariables.ROSTER_MAX_HP, LONG);
            }
        }

        private IEnumerator OpenTheMagicMenu()
        {
            yield return Enter();
            yield return UseCaseMenu.OpenMagicMenu(m_Input, 0);
        }

        // Each maximum shown ends inside the list, which cuts off whatever does not.
        private IEnumerator CheckTheMaximums(string layout)
        {
            ScrollView              list    = UseCaseUI.Find(layout).Q<ScrollView>(PARTY);
            List<PartyMemberNumber> numbers = list.Query<PartyMemberNumber>().ToList();
            float                   edge    = list.contentViewport.worldBound.xMax;
            int                     shown   = 0;
            float                   worst   = float.MinValue;

            for (int i = 0; i < numbers.Count; i++)
            {
                PartyMemberNumber number = numbers[i];

                if (number.Field != CoreVariables.ROSTER_MAX_HP || string.IsNullOrEmpty(number.text))
                {
                    continue;
                }

                shown++;
                worst = Mathf.Max(worst, EndOf(number) - edge);
            }

            yield return UseCaseGame.CloseMenu(m_Input);

            Assert.That(shown, Is.GreaterThan(0), "the list showed someone");
            Assert.That(worst, Is.LessThanOrEqualTo(0f), "every maximum ends inside the list");
        }

        // Where a number's text ends, as a label too narrow for it draws past its own box.
        private static float EndOf(Label number)
        {
            float text = number.MeasureTextSize(number.text, float.NaN, VisualElement.MeasureMode.Undefined, float.NaN, VisualElement.MeasureMode.Undefined).x;

            return number.worldBound.xMin + Mathf.Max(text, number.worldBound.width);
        }
    }
}
