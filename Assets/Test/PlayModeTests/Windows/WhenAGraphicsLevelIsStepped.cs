using System.Collections;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;
using UnityEngine.UIElements;

namespace Test.PlayModeTests.Windows
{
    /// <summary>Config's Graphics stepped down from Quality to Performance, at a frame rate of 30.</summary>
    [PrebuildSetup("Test.PlayModeTests.Editor.UseCaseBundles")]
    internal sealed class WhenAGraphicsLevelIsStepped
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
        public IEnumerator ThenItIsUnitysAndTheFrameRateIsKept()
        {
            yield return m_Display.Enter();

            m_Display.Service.SetLevel("Quality");
            m_Display.SetFrameRate(30);

            yield return UseCaseDisplay.OpenConfigOn(UseCaseDisplay.GRAPHICS);

            string quality = UseCaseDisplay.ShownValue;

            yield return UseCaseMenu.MoveUntil(NavigationMoveEvent.Direction.Left, () => m_Display.Service.Level == "Performance", "the level became Performance");

            Assert.That(QualitySettings.names[QualitySettings.GetQualityLevel()], Is.EqualTo("Performance"), "Unity's level");
            Assert.That(Application.targetFrameRate, Is.EqualTo(30), "the frame rate the player chose");
            Assert.That(QualitySettings.vSyncCount, Is.EqualTo(0), "no refresh waited for, whatever the level asks");
            Assert.That(UseCaseDisplay.ShownValue, Is.Not.EqualTo(quality), "the row shows another value");

            yield return UseCaseGame.CloseMenu(m_Input);
        }
    }
}
