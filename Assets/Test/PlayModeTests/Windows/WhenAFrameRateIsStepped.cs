using System;
using System.Collections;
using System.IO;
using NUnit.Framework;
using RPGFramework.Core.Display;
using RPGFramework.Core.Settings;
using UnityEngine;
using UnityEngine.TestTools;
using UnityEngine.UIElements;

namespace Test.PlayModeTests.Windows
{
    /// <summary>Config's Frame Rate stepped up from VSync, to 30.</summary>
    [PrebuildSetup("Test.PlayModeTests.Editor.UseCaseBundles")]
    internal sealed class WhenAFrameRateIsStepped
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
        public IEnumerator ThenUnityDrawsNoFaster()
        {
            yield return m_Display.Enter();

            m_Display.SetFrameRate(FrameRates.VSYNC);

            yield return UseCaseDisplay.OpenConfigOn(UseCaseDisplay.FRAME_RATE);
            yield return UseCaseMenu.MoveUntil(NavigationMoveEvent.Direction.Right, () => m_Display.Settings.FrameRate == 30, "the frame rate became 30");

            Assert.That(Application.targetFrameRate, Is.EqualTo(30), "Unity's cap");
            Assert.That(QualitySettings.vSyncCount, Is.EqualTo(0), "no refresh waited for, as a cap is ignored while one is");
            Assert.That(UseCaseDisplay.ShownValue, Is.EqualTo("30"), "the row shows it");

            yield return UseCaseMenu.MoveUntil(NavigationMoveEvent.Direction.Left, () => m_Display.Settings.FrameRate == FrameRates.VSYNC, "the frame rate became VSync again");

            Assert.That(Application.targetFrameRate, Is.EqualTo(-1), "no cap");
            Assert.That(QualitySettings.vSyncCount, Is.GreaterThan(0), "a refresh waited for");

            yield return UseCaseGame.CloseMenu(m_Input);
        }

        [UnityTest]
        public IEnumerator ThenItIsInTheSettingsFileOnceConfigCloses()
        {
            yield return m_Display.Enter();

            m_Display.SetFrameRate(FrameRates.VSYNC);
            UseCaseGame.Resolve<ISettingsService>().Commit();

            string file   = Path.Combine(Application.persistentDataPath, "settings.dat");
            byte[] before = File.Exists(file) ? File.ReadAllBytes(file) : Array.Empty<byte>();

            yield return UseCaseDisplay.OpenConfigOn(UseCaseDisplay.FRAME_RATE);
            yield return UseCaseMenu.MoveUntil(NavigationMoveEvent.Direction.Right, () => m_Display.Settings.FrameRate == 30, "the frame rate became 30");
            yield return UseCaseGame.CloseMenu(m_Input);

            Assert.That(File.ReadAllBytes(file), Is.Not.EqualTo(before), "the settings file was written with it");
        }
    }
}
