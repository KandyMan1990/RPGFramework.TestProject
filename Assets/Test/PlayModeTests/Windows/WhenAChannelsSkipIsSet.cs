using System.Collections;
using NUnit.Framework;
using RPGFramework.Core.Memory;
using UnityEngine;
using UnityEngine.TestTools;
using UnityEngine.UIElements;

namespace Test.PlayModeTests.Windows
{
    /// <summary>
    /// UseCaseMessageSkip: talked to, a line of 20 characters at a fixed 10 a second three times — after
    /// `SET_MESSAGE_SKIP 0 1` (OnPress), `SET_MESSAGE_SKIP 0 2` (Never) and `SET_MESSAGE_SKIP 0 0` (GamesChoice) — then
    /// `SET_MESSAGE_SPEED 0 0` and `ADD_MONEY 1`. Each line takes two seconds to type, so two presses under a second in
    /// close one only where a press finishes its typing.
    /// </summary>
    [PrebuildSetup("Test.PlayModeTests.Editor.UseCaseBundles")]
    internal sealed class WhenAChannelsSkipIsSet
    {
        private const int SPAWN = 13;

        private UseCaseInput m_Input;
        private bool         m_Entered;

        [SetUp]
        public void SetUp()
        {
            m_Input   = new UseCaseInput();
            m_Entered = false;
        }

        [TearDown]
        public void TearDown()
        {
            m_Input.TearDown();

            if (m_Entered)
            {
                UseCaseGame.WriteBool(CoreVariables.PRESS_FINISHES_TYPING, false);
            }
        }

        [UnityTest]
        public IEnumerator ThenAPressFinishesTheFirstLine()
        {
            yield return Enter();
            yield return m_Input.Talk();
            yield return UseCaseDialogue.WaitForTyping(null, "the first line started to type");

            VisualElement first = UseCaseDialogue.Shown();

            yield return PressTwiceEarly();
            yield return Wait.Until(() => UseCaseDialogue.Shown() != first, 1f, "two presses under a second in closed the first line, as OnPress lets a press finish its typing");
        }

        [UnityTest]
        public IEnumerator ThenNoPressFinishesTheSecond()
        {
            yield return Enter();

            uint before = UseCaseGame.ReadUint("Money");

            yield return m_Input.Talk();
            yield return UseCaseDialogue.WaitForTyping(null, "the first line started to type");

            VisualElement first = UseCaseDialogue.Shown();

            yield return PressTwiceEarly();
            yield return UseCaseDialogue.WaitForTyping(first, "the second line started to type");

            VisualElement second = UseCaseDialogue.Shown();

            yield return PressTwiceEarly();
            yield return Wait.Seconds(0.3f);

            Assert.AreSame(second, UseCaseDialogue.Shown(), "two presses under a second in closed the second line, whose typing Never holds");

            yield return Finish(before);
        }

        [UnityTest]
        public IEnumerator ThenTheThirdFollowsTheGamesChoice()
        {
            yield return Enter();

            UseCaseGame.WriteBool(CoreVariables.PRESS_FINISHES_TYPING, true);

            uint before = UseCaseGame.ReadUint("Money");

            yield return m_Input.Talk();
            yield return UseCaseDialogue.WaitForTyping(null, "the first line started to type");

            VisualElement first = UseCaseDialogue.Shown();

            yield return PressTwiceEarly();
            yield return UseCaseDialogue.WaitForTyping(first, "the second line started to type");

            VisualElement second = UseCaseDialogue.Shown();
            float         end    = Time.realtimeSinceStartup + 5f;

            while (UseCaseDialogue.Shown() == second)
            {
                Assert.That(Time.realtimeSinceStartup, Is.LessThan(end), "the second line was dismissed within five seconds");

                yield return m_Input.Talk();
                yield return Wait.Seconds(0.25f);
            }

            yield return UseCaseDialogue.WaitForTyping(second, "the third line started to type");
            yield return PressTwiceEarly();
            yield return Wait.Until(() => UseCaseGame.ReadUint("Money") == before + 1, 1f, "two presses under a second in closed the third line, as the game's choice, set true, lets a press finish its typing");
        }

        private IEnumerator Enter()
        {
            yield return UseCaseGame.Enter(UseCaseField.WINDOWS, SPAWN);

            m_Entered = true;
        }

        private IEnumerator PressTwiceEarly()
        {
            yield return Wait.Seconds(0.3f);
            yield return m_Input.Talk();
            yield return Wait.Seconds(0.3f);
            yield return m_Input.Talk();
        }

        // Pressed only while a line shows, so a press between them cannot talk to the use case again.
        private IEnumerator Finish(uint before)
        {
            float end = Time.realtimeSinceStartup + 10f;

            while (UseCaseGame.ReadUint("Money") != before + 1)
            {
                Assert.That(Time.realtimeSinceStartup, Is.LessThan(end), "every line was dismissed within ten seconds");

                if (UseCaseDialogue.Shown() != null)
                {
                    yield return m_Input.Talk();
                }

                yield return Wait.Seconds(0.25f);
            }
        }
    }
}
