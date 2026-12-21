using System.Collections;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

namespace Test.PlayModeTests.Movement
{
    /// <summary>
    /// UseCaseRunningDisabled: talked to, `SET_RUNNING_ENABLED false`, `WAIT_SECONDS 1.5`, `SET_RUNNING_ENABLED true` and
    /// `ADD_MONEY 1`, left held throughout, which runs where running is allowed, as this project runs by default.
    /// </summary>
    [PrebuildSetup("Test.PlayModeTests.Editor.UseCaseBundles")]
    internal sealed class WhenRunningIsDisabled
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
        public IEnumerator ThenThePlayerWalksUntilItIsAllowedAgain()
        {
            yield return UseCaseGame.Enter(UseCaseField.MOVEMENT, 35);

            uint money = UseCaseMovement.Money;

            yield return m_Input.Talk();
            yield return Wait.Seconds(0.1f);

            m_Input.Hold(m_Input.Keyboard.aKey);

            yield return MeasureSpeed();

            float walk = m_Speed;

            yield return Wait.Until(() => UseCaseMovement.Money > money, 3f, "running allowed again");
            yield return MeasureSpeed();

            float run = m_Speed;

            m_Input.Release(m_Input.Keyboard.aKey);

            Assert.That(walk, Is.InRange(2.7f, 3.3f), "the walk while running was stopped");
            Assert.That(run / walk, Is.InRange(2.6f, 3.3f), "the run once it was allowed again");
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
