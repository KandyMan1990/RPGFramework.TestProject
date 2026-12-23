using System.Collections;
using System.Collections.Generic;
using NUnit.Framework;
using RPGFramework.Core.Store;
using RPGFramework.Core.UI;
using UnityEngine.TestTools;
using UnityEngine.UIElements;

namespace Test.PlayModeTests.Windows
{
    /// <summary>The countdown on the field's own screen, five minutes left, as the menu opens over the field and closes.</summary>
    [PrebuildSetup("Test.PlayModeTests.Editor.UseCaseBundles")]
    internal sealed class WhenAMenuIsClosedOverTheField
    {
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
        public IEnumerator ThenTheFieldsUIIsBack()
        {
            yield return OpenMenu();
            yield return UseCaseGame.CloseMenu(m_Input);
            yield return Wait.Until(IsCountdownDisplayed, 5f, "the countdown back once the menu closed");
        }

        [UnityTest]
        public IEnumerator ThenItWasHiddenUnderTheMenu()
        {
            yield return OpenMenu();

            Assert.That(IsCountdownDisplayed(), Is.False, "the field's countdown shown under the menu");

            yield return UseCaseGame.CloseMenu(m_Input);
        }

        private IEnumerator OpenMenu()
        {
            yield return UseCaseGame.Enter(UseCaseField.WINDOWS, 7);

            ICountdownStore countdown = UseCaseGame.Resolve<ICountdownStore>();

            countdown.SetSeconds(300);
            countdown.SetShown(true);

            yield return Wait.Until(IsCountdownDisplayed, 5f, "the countdown shown on the field");
            yield return m_Input.Tap(m_Input.Keyboard.qKey);
            yield return Wait.Until(() => UseCaseGame.IsMenuOpen, 5f, "the menu opened");
        }

        private static bool IsCountdownDisplayed()
        {
            List<VisualElement> roots = UseCaseUI.Roots();

            for (int i = 0; i < roots.Count; i++)
            {
                CountdownLabel countdown = roots[i].Q<CountdownLabel>();

                if (countdown != null && UseCaseUI.IsDisplayed(countdown))
                {
                    return true;
                }
            }

            return false;
        }
    }
}
