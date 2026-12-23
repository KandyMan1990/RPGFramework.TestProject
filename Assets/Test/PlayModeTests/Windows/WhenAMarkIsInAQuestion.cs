using System.Collections;
using NUnit.Framework;
using UnityEngine.TestTools;

namespace Test.PlayModeTests.Windows
{
    /// <summary>
    /// UseCaseMarkQuestion: talked to, at a fixed 10 characters a second, UseCaseMarkListener asked to wait for the mark in
    /// "Was that {Mark Knock}the door?" and then `ADD_MONEY 1`, and the question asked with two answers. The mark is 0.9
    /// seconds in, and the question and its answers type for longer than the test waits.
    /// </summary>
    [PrebuildSetup("Test.PlayModeTests.Editor.UseCaseBundles")]
    internal sealed class WhenAMarkIsInAQuestion
    {
        private const int SPAWN = 34;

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
        public IEnumerator ThenAnotherEntitysScriptGoesOnBeforeItIsAnswered()
        {
            yield return UseCaseGame.EnterInEnglish(UseCaseField.WINDOWS, SPAWN);

            uint before = UseCaseGame.ReadUint("Money");

            yield return m_Input.Talk();
            yield return UseCaseDialogue.WaitForTyping(null, "the question started to type");

            Assert.That(UseCaseGame.ReadUint("Money"), Is.EqualTo(before), "the other script went on before the question had typed as far as the mark");

            yield return Wait.Until(() => UseCaseGame.ReadUint("Money") == before + 1, 3f, "the other script went on");

            Assert.That(UseCaseDialogue.FocusedAnswer(UseCaseDialogue.Shown()), Is.EqualTo(-1), "the other script waited for the question and its answers to type");

            yield return Wait.Until(() => UseCaseDialogue.FocusedAnswer(UseCaseDialogue.Shown()) == 0, 8f, "the question typed, its first answer focused");
            yield return m_Input.Talk();
            yield return Wait.Until(() => UseCaseDialogue.Shown() == null, 5f, "the question answered and closed");
        }
    }
}
