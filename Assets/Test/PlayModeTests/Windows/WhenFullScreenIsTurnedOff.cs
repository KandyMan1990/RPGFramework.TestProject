using System.Collections;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;
using UnityEngine.UIElements;

namespace Test.PlayModeTests.Windows
{
    /// <summary>Config's Full Screen stepped to Off.</summary>
    [PrebuildSetup("Test.PlayModeTests.Editor.UseCaseBundles")]
    internal sealed class WhenFullScreenIsTurnedOff
    {
        private UseCaseInput   m_Input;
        private UseCaseDisplay m_Display;

        [SetUp]
        public void SetUp()
        {
            m_Input   = new UseCaseInput();
            m_Display = new UseCaseDisplay();
        }

        [TearDown]
        public void TearDown()
        {
            m_Display.PutBack();
            m_Input.TearDown();
        }

        [UnityTest]
        public IEnumerator ThenTheResolutionIsOneOfTheLayoutsWindows()
        {
            yield return m_Display.Enter();

            m_Display.Service.SetFullScreen();

            yield return UseCaseDisplay.OpenConfigOn(UseCaseDisplay.FULL_SCREEN);

            string on = UseCaseDisplay.ShownValue;

            yield return UseCaseMenu.MoveUntil(NavigationMoveEvent.Direction.Right, () => !m_Display.Service.IsFullScreen, "the game went into a window");

            Assert.That(UseCaseDisplay.ShownValue, Is.Not.EqualTo(on), "the row shows another value");

            yield return UseCaseMenu.MoveUntil(NavigationMoveEvent.Direction.Down, () => UseCaseMenu.FocusedName == UseCaseDisplay.RESOLUTION, "the cursor reached Resolution");

            Vector2Int size = m_Display.Service.Size;

            Assert.That(UseCaseDisplay.LayoutWindows, Does.Contain($"{size.x}x{size.y}"), "the window is one the layout offers");
            Assert.That(UseCaseDisplay.ShownValue, Is.EqualTo(m_Display.SizeAsShown), "Resolution shows the window's size");

            yield return UseCaseGame.CloseMenu(m_Input);
        }

        [UnityTest]
        public IEnumerator ThenTurnedOnAgainItIsTheSizeItWas()
        {
            yield return m_Display.Enter();

            m_Display.Service.SetFullScreen();

            Vector2Int size = m_Display.Service.Size;

            yield return UseCaseDisplay.OpenConfigOn(UseCaseDisplay.FULL_SCREEN);
            yield return UseCaseMenu.MoveUntil(NavigationMoveEvent.Direction.Right, () => !m_Display.Service.IsFullScreen, "the game went into a window");
            yield return UseCaseMenu.MoveUntil(NavigationMoveEvent.Direction.Right, () => m_Display.Service.IsFullScreen, "the game filled the screen");

            Assert.That(m_Display.Service.Size, Is.EqualTo(size), "at the size it was");

            yield return UseCaseGame.CloseMenu(m_Input);
        }
    }
}
