using System.Collections;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

namespace Test.PlayModeTests.SystemAndModules
{
    /// <summary>
    /// X while there is another party to play: before a script allows it, in the middle of a jump, while a question or a script holds
    /// the player, and while the menu is blocked.
    /// </summary>
    [PrebuildSetup("Test.PlayModeTests.Editor.UseCaseBundles")]
    internal sealed class WhenTheSwitchIsRefused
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
        public IEnumerator ThenItDoesNothingBeforeAScriptAllowsIt([ValueSource(typeof(UseCaseParties), nameof(UseCaseParties.Fields))] string field)
        {
            yield return UseCaseGame.Enter(field, 7);

            UseCaseParties.FormSecond(false);

            yield return PressAndSeeNothing();
        }

        [UnityTest]
        public IEnumerator ThenItDoesNothingInAJump([ValueSource(typeof(UseCaseParties), nameof(UseCaseParties.Fields))] string field)
        {
            yield return UseCaseGame.Enter(field, 12);

            Vector3 stood = UseCaseParties.First.position;
            uint    money = UseCaseMovement.Money;

            yield return m_Input.Talk();
            yield return Wait.Until(() => (UseCaseParties.First.position - stood).magnitude > 0.3f, 5f, "the leader jumped");
            yield return m_Input.Tap(m_Input.Keyboard.xKey);
            yield return Wait.Until(() => UseCaseMovement.Money == money + 1, 5f, "the leader landed");
            yield return Wait.Seconds(0.5f);

            Assert.That(UseCaseParties.Active, Is.EqualTo(0), "the party being played, X pressed in the air");

            yield return m_Input.Tap(m_Input.Keyboard.xKey);
            yield return UseCaseParties.WaitForParty(1);
        }

        [UnityTest]
        public IEnumerator ThenItDoesNothingWhileAScriptHoldsThePlayer()
        {
            yield return UseCaseGame.Enter(UseCaseField.MOVEMENT, 27);

            UseCaseParties.FormSecond(true);

            yield return m_Input.Talk();
            yield return Wait.Seconds(0.1f);
            yield return PressAndSeeNothing();
            yield return Wait.Seconds(1.5f);
        }

        [UnityTest]
        public IEnumerator ThenItDoesNothingWhileAQuestionIsAsked()
        {
            yield return UseCaseGame.Enter(UseCaseField.WINDOWS, 5);

            UseCaseParties.FormSecond(true);

            yield return m_Input.Talk();
            yield return Wait.Until(() => UseCaseDialogue.Shown() != null && UseCaseDialogue.FocusedAnswer(UseCaseDialogue.Shown()) == 0, 5f, "the question typed, its first answer focused");
            yield return PressAndSeeNothing();
            yield return m_Input.Talk();
            yield return Wait.Until(() => UseCaseDialogue.Shown() == null, 5f, "the question answered and closed");
        }

        [UnityTest]
        public IEnumerator ThenItDoesNothingWhileTheMenuIsBlocked()
        {
            yield return UseCaseGame.Enter(UseCaseField.WINDOWS, 7);

            UseCaseParties.FormSecond(true);

            yield return m_Input.Talk();
            yield return Wait.Seconds(0.5f);
            yield return PressAndSeeNothing();
        }

        private IEnumerator PressAndSeeNothing()
        {
            yield return m_Input.Tap(m_Input.Keyboard.xKey);
            yield return Wait.Seconds(0.5f);

            Assert.That(UseCaseParties.Active, Is.EqualTo(0), "the party being played once X was pressed");
        }
    }
}
