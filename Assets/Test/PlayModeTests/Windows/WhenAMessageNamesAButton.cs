using System.Collections;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using NUnit.Framework;
using RPGFramework.Core.Input;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.TestTools;
using UnityEngine.UIElements;

namespace Test.PlayModeTests.Windows
{
    /// <summary>
    /// UseCaseButtonPrompt: talked to, a line naming the button that confirms, `{Button Confirm}`, then `ADD_MONEY 1`. The
    /// player talks with a key, a pad connected beside the keyboard. Core's own icons draw a pad's buttons, and a key is named.
    /// </summary>
    [PrebuildSetup("Test.PlayModeTests.Editor.UseCaseBundles")]
    internal sealed class WhenAMessageNamesAButton
    {
        private const int    SPAWN  = 22;
        private const string SCHEME = "Keyboard&Mouse";
        private const string SUBMIT = "UI/Submit";

        private UseCaseInput m_Input;
        private Gamepad      m_Pad;
        private bool         m_Rebound;

        [SetUp]
        public void SetUp()
        {
            m_Input   = new UseCaseInput();
            m_Pad     = InputSystem.AddDevice<Gamepad>();
            m_Rebound = false;
        }

        [TearDown]
        public void TearDown()
        {
            if (m_Rebound)
            {
                UseCaseGame.Resolve<IInputRebindingService>().ResetAll();
            }

            m_Input.TearDown();
        }

        [UnityTest]
        public IEnumerator ThenItIsTheKey()
        {
            yield return UseCaseGame.Enter(UseCaseField.WINDOWS, SPAWN);
            yield return m_Input.Talk();
            yield return Wait.Until(() => IsNamed("E"), 5f, "the message named the E key");
            yield return UseCaseDialogue.Dismiss(m_Input);
        }

        [UnityTest]
        public IEnumerator ThenThePadsIsDrawnOnceThePlayerTurnsToIt()
        {
            yield return UseCaseGame.Enter(UseCaseField.WINDOWS, SPAWN);
            yield return m_Input.Talk();
            yield return Wait.Until(() => IsNamed("E"), 5f, "the message named the E key");

            VisualElement window = UseCaseDialogue.Shown();

            // The stick, as the message holds the player where they are and no button of the pad's would leave it open.
            m_Input.Fixture.Set(m_Pad.leftStick, Vector2.up);

            yield return Wait.Until(() => IsDrawn("Gamepad/buttonSouth"), 1f, "the message drew the pad's south button while it was open");

            Assert.AreSame(window, UseCaseDialogue.Shown(), "the message was shown again rather than changed");

            m_Input.Fixture.Set(m_Pad.leftStick, Vector2.zero);

            yield return UseCaseDialogue.Dismiss(m_Input);
        }

        [UnityTest]
        public IEnumerator ThenItIsTheNewKeyOnceRebound()
        {
            yield return UseCaseGame.Enter(UseCaseField.WINDOWS, SPAWN);
            yield return RebindConfirmToJ();
            yield return m_Input.Tap(m_Input.Keyboard.jKey);
            yield return Wait.Until(() => IsNamed("J"), 5f, "the message named the J key");

            float end = Time.realtimeSinceStartup + 8f;

            while (UseCaseDialogue.Shown() != null)
            {
                Assert.That(Time.realtimeSinceStartup, Is.LessThan(end), "J dismissed the message within eight seconds");

                yield return m_Input.Tap(m_Input.Keyboard.jKey);
                yield return Wait.Seconds(0.25f);
            }
        }

        // As a player rebinds it on the Controls page.
        private IEnumerator RebindConfirmToJ()
        {
            RebindableControl   confirm   = new RebindableControl(new[] { UseCaseProject.CONFIRM, SUBMIT }, null);
            Task<RebindOutcome> rebinding = UseCaseGame.Resolve<IInputRebindingService>().RebindAsync(confirm, SCHEME, new[] { confirm });

            m_Rebound = true;

            m_Input.Hold(m_Input.Keyboard.jKey);

            yield return Wait.Until(() => rebinding.IsCompleted, 2f, "J was taken");

            m_Input.Release(m_Input.Keyboard.jKey);

            yield return null;

            Assert.AreEqual(RebindOutcome.Bound, rebinding.Result);
        }

        private static bool IsDrawn(string icon)
        {
            VisualElement window = UseCaseDialogue.Shown();

            return window != null && UseCaseDialogue.Text(window).Contains($"<sprite name=\"{icon}\">");
        }

        // As a word of its own, wherever the player's language puts it.
        private static bool IsNamed(string button)
        {
            VisualElement window = UseCaseDialogue.Shown();

            return window != null && Regex.IsMatch(UseCaseDialogue.Text(window), $@"\b{button}\b");
        }
    }
}
