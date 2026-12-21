using System.Collections;
using NUnit.Framework;
using RPGFramework.Core.Memory;
using UnityEngine;
using UnityEngine.TestTools;

namespace Test.PlayModeTests.SystemAndModules
{
    /// <summary>
    /// The field paused with P and resumed with it again: UseCaseCountdownRead paused during its wait of one and a half
    /// seconds, and UseCaseInputLocked's place, where right walks the player, paused before right is held.
    /// </summary>
    [PrebuildSetup("Test.PlayModeTests.Editor.UseCaseBundles")]
    internal sealed class WhenTheFieldIsPaused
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
        public IEnumerator ThenTheScriptAndTheClocksHold()
        {
            yield return UseCaseGame.Enter(UseCaseField.SYSTEM, 12);

            yield return m_Input.Talk();
            yield return Wait.Until(() => UseCaseGame.ReadBool("CountdownShown"), 2f, "the countdown shown");
            yield return Pause();

            uint playTime = UseCaseGame.ReadUint(CoreVariables.PLAY_TIME);

            yield return Wait.Seconds(2f);

            Assert.That(UseCaseGame.ReadUint(CoreVariables.PLAY_TIME), Is.EqualTo(playTime), "the play time counted while paused");
            Assert.That(UseCaseGame.ReadInt(UseCaseProject.COUNTDOWN_LEFT), Is.Zero, "the script's wait ran on while paused");

            yield return m_Input.Tap(m_Input.Keyboard.pKey);
            yield return Wait.Until(() => UseCaseGame.ReadInt(UseCaseProject.COUNTDOWN_LEFT) > 0, 5f, "the script read the countdown once resumed");

            Assert.That(UseCaseGame.ReadInt(UseCaseProject.COUNTDOWN_LEFT), Is.InRange(1, 2), "the seconds left after one and a half of three, the pause not counted");

            yield return Wait.Until(() => !UseCaseGame.ReadBool("CountdownShown"), 2f, "the countdown hidden");
        }

        [UnityTest]
        public IEnumerator ThenThePlayerWalksOnlyOnceItResumes()
        {
            yield return UseCaseGame.Enter(UseCaseField.MOVEMENT, 27);

            Transform player = UseCaseMovement.Body("Player0");
            Vector3   stood  = player.position;

            yield return Pause();

            m_Input.Hold(m_Input.Keyboard.dKey);

            yield return Wait.Seconds(1f);

            Assert.That(UseCaseMovement.Apart(player, stood), Is.LessThan(0.05f), "the player walked while paused");
            Assert.That(UseCaseField.IsPaused(), Is.True, "the field stayed paused, right held");

            yield return m_Input.Tap(m_Input.Keyboard.pKey);
            yield return Wait.Until(() => !UseCaseField.IsPaused(), 2f, "P resumed the field");
            yield return Wait.Until(() => UseCaseMovement.Apart(player, stood) > 1f, 3f, "the player walked once resumed");

            m_Input.Release(m_Input.Keyboard.dKey);
        }

        private IEnumerator Pause()
        {
            yield return m_Input.Tap(m_Input.Keyboard.pKey);
            yield return Wait.Until(UseCaseField.IsPaused, 2f, "P paused the field");
        }
    }
}
