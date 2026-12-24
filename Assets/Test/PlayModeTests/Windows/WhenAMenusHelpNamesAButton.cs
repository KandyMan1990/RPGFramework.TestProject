using System.Collections;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.TestTools;

namespace Test.PlayModeTests.Windows
{
    /// <summary>
    /// UseCaseCodex's entry read in the Codex menu, whose help while a page is read ends in the button that goes back,
    /// `{Button Cancel}`. The player is on the keyboard, a pad connected beside it. Core's own icons draw a pad's buttons,
    /// and a key is named.
    /// </summary>
    [PrebuildSetup("Test.PlayModeTests.Editor.UseCaseBundles")]
    internal sealed class WhenAMenusHelpNamesAButton
    {
        private const int  SPAWN = 19;
        private const byte SET   = 1;

        private const string KEY = "Esc";
        private const string PAD = "<sprite name=\"Gamepad/buttonEast\">";

        private UseCaseInput m_Input;
        private Gamepad      m_Pad;

        [SetUp]
        public void SetUp()
        {
            m_Input = new UseCaseInput();
            m_Pad   = InputSystem.AddDevice<Gamepad>();
        }

        [TearDown]
        public void TearDown()
        {
            m_Input.TearDown();
        }

        [UnityTest]
        public IEnumerator ThenItShowsThePlayersControl()
        {
            yield return ReadTheEntry();

            Assert.That(UseCaseMenu.ShownHelp, Does.Contain(KEY), "the help named the key that goes back");
            Assert.That(UseCaseMenu.ShownHelp, Does.Not.Contain("{"), "the command shown as written");

            yield return UseCaseGame.CloseMenu(m_Input);
        }

        [UnityTest]
        public IEnumerator ThenItFollowsAnotherController()
        {
            yield return ReadTheEntry();

            m_Input.Fixture.Set(m_Pad.leftStick, Vector2.up);

            yield return Wait.Until(() => UseCaseMenu.ShownHelp.Contains(PAD), 1f, "the help drew the pad's button while the page was open");

            m_Input.Fixture.Set(m_Pad.leftStick, Vector2.zero);

            // A key the menu reads, as one it does not is no sign of the player turning to the keyboard.
            yield return m_Input.Tap(m_Input.Keyboard.sKey);
            yield return Wait.Until(() => UseCaseMenu.ShownHelp.Contains(KEY), 1f, "the help named the key again");
            yield return UseCaseGame.CloseMenu(m_Input);
        }

        private IEnumerator ReadTheEntry()
        {
            yield return UseCaseGame.EnterInEnglish(UseCaseField.WINDOWS, SPAWN);
            yield return m_Input.Talk();
            yield return Wait.Until(() => UseCaseGame.ReadByte(UseCaseProject.CODEX_STATE) == SET, 5f, "the entry known");
            yield return UseCaseMenu.OpenCodex(m_Input, UseCaseProject.CODEX_CATEGORY);
            yield return UseCaseMenu.ReadEntry();
        }
    }
}
