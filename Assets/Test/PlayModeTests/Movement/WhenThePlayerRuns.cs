using System.Collections;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

namespace Test.PlayModeTests.Movement
{
    /// <summary>
    /// UseCaseMovement's first spawn point, open ground to its right: right held, which runs, as this project runs by
    /// default, then Shift held as well, which walks.
    /// </summary>
    [PrebuildSetup("Test.PlayModeTests.Editor.UseCaseBundles")]
    internal sealed class WhenThePlayerRuns
    {
        private UseCaseInput m_Input;
        private float        m_Speed;

        [SetUp]
        public void SetUp()
        {
            m_Input = new UseCaseInput();
            m_Speed = 0f;
        }

        [TearDown]
        public void TearDown()
        {
            m_Input.TearDown();
        }

        [UnityTest]
        public IEnumerator ThenItGoesNearlyThreeTimesAsFastAsItWalks()
        {
            yield return UseCaseGame.Enter(UseCaseField.MOVEMENT, 0);

            m_Input.Hold(m_Input.Keyboard.dKey);

            yield return MeasureSpeed();

            float run = m_Speed;

            m_Input.Hold(m_Input.Keyboard.leftShiftKey);

            yield return MeasureSpeed();

            float walk = m_Speed;

            m_Input.Release(m_Input.Keyboard.leftShiftKey);
            m_Input.Release(m_Input.Keyboard.dKey);

            Assert.That(walk, Is.InRange(2.7f, 3.3f), "the walk at the player's own speed");
            Assert.That(run / walk, Is.InRange(2.6f, 3.3f), "the run nearly three times the walk");
        }

        // Once the speed has changed, half a second's ground over its time.
        private IEnumerator MeasureSpeed()
        {
            Transform player = UseCaseMovement.Body("Player0");

            yield return Wait.Seconds(0.2f);

            Vector3 from    = player.position;
            float   started = Time.time;

            yield return Wait.Seconds(0.5f);

            m_Speed = UseCaseMovement.Apart(player, from) / (Time.time - started);
        }
    }
}
