using System.Collections;
using NUnit.Framework;
using UnityEngine.TestTools;
using UnityEngine.UIElements;

namespace Test.PlayModeTests.Windows
{
    /// <summary>
    /// UseCaseTypingSpeed: talked to, `SET_MESSAGE_SPEED 0 10`, then eleven characters at a quarter of that and the rest at
    /// once: 4.5 seconds, where the whole line at ten a second would be 2.8, and with nothing at once 6.
    /// </summary>
    [PrebuildSetup("Test.PlayModeTests.Editor.UseCaseBundles")]
    internal sealed class WhenARunHasASpeedOfItsOwn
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
        public IEnumerator ThenALineTakesAsLongAsItsRunsDo()
        {
            yield return UseCaseGame.EnterInEnglish(UseCaseField.WINDOWS, 30);
            yield return m_Input.Talk();
            yield return UseCaseDialogue.WaitFor("Slowly now. And all at once.");

            VisualElement window = UseCaseDialogue.Shown();

            yield return Wait.Seconds(3.5f);
            yield return m_Input.Talk();
            yield return Wait.Seconds(0.4f);

            Assert.AreSame(window, UseCaseDialogue.Shown(), "a press closed the line, so its slow run was typed too soon");

            yield return Wait.Seconds(1.3f);
            yield return m_Input.Talk();
            yield return Wait.Until(() => UseCaseDialogue.Shown() == null, 0.6f, "a press closed the line once its slow run was typed, the rest shown at once");
        }
    }
}
