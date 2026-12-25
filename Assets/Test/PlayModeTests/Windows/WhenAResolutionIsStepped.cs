using System.Collections;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;
using UnityEngine.UIElements;

namespace Test.PlayModeTests.Windows
{
    /// <summary>Config's Resolution stepped down from a window of 1600 by 900, whatever the display takes.</summary>
    [PrebuildSetup("Test.PlayModeTests.Editor.UseCaseBundles")]
    internal sealed class WhenAResolutionIsStepped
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
        public IEnumerator ThenTheWindowIsTheNextSmaller()
        {
            yield return m_Display.Enter();

            m_Display.Service.SetWindow(new Vector2Int(1600, 900));

            yield return UseCaseDisplay.OpenConfigOn(UseCaseDisplay.RESOLUTION);

            Assert.That(UseCaseDisplay.ShownValue, Is.EqualTo(m_Display.SizeAsShown), "the row shows the window's size");

            yield return UseCaseMenu.MoveUntil(NavigationMoveEvent.Direction.Left, () => m_Display.Service.Size == new Vector2Int(1280, 720), "the window became the next smaller");

            Assert.That(m_Display.Service.IsFullScreen, Is.False, "it is still a window");
            Assert.That(UseCaseDisplay.ShownValue, Is.EqualTo(m_Display.SizeAsShown), "the row shows its size");

            yield return UseCaseGame.CloseMenu(m_Input);
        }
    }
}
