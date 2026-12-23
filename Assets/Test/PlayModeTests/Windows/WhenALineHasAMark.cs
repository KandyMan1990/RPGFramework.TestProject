using System.Collections;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

namespace Test.PlayModeTests.Windows
{
    /// <summary>
    /// UseCaseMark: talked to, at a fixed 10 characters a second, the player locked and "I said {Mark Slam}GET OUT!" shown
    /// without waiting, `WAIT_FOR_DIALOGUE_MARK`, `ADD_MONEY 1`, `WAIT_FOR_DIALOGUE_WINDOW` and the player freed. The mark
    /// is 0.7 seconds in and the line types for 1.5.
    /// </summary>
    [PrebuildSetup("Test.PlayModeTests.Editor.UseCaseBundles")]
    internal sealed class WhenALineHasAMark
    {
        private const int SPAWN = 32;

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
        public IEnumerator ThenTheScriptGoesOnAsTheTypingPassesIt()
        {
            yield return UseCaseGame.EnterInEnglish(UseCaseField.WINDOWS, SPAWN);

            uint before = UseCaseGame.ReadUint("Money");

            yield return m_Input.Talk();
            yield return UseCaseDialogue.WaitForTyping(null, "the line started to type");

            float started = Time.realtimeSinceStartup;

            yield return Wait.Until(() => UseCaseGame.ReadUint("Money") == before + 1, 3f, "the script went on");

            Assert.That(Time.realtimeSinceStartup - started, Is.InRange(0.4f, 1.2f), "the seconds from the line starting to type to the script going on, the mark being 0.7 in and the line 1.5 long");

            yield return UseCaseDialogue.Dismiss(m_Input);
        }

        [UnityTest]
        public IEnumerator ThenAPressStillClosesTheLineAndFreesThePlayer()
        {
            yield return UseCaseGame.EnterInEnglish(UseCaseField.WINDOWS, SPAWN);

            uint before = UseCaseGame.ReadUint("Money");

            yield return m_Input.Talk();
            yield return UseCaseDialogue.WaitForTyping(null, "the line started to type");
            yield return UseCaseDialogue.Dismiss(m_Input);

            // The script frees the player a few frames after the window has gone.
            yield return Wait.Seconds(0.25f);
            yield return m_Input.Talk();
            yield return Wait.Until(() => UseCaseGame.ReadUint("Money") == before + 2, 5f, "the player, free again, talked to it a second time");
            yield return UseCaseDialogue.Dismiss(m_Input);
        }
    }
}
