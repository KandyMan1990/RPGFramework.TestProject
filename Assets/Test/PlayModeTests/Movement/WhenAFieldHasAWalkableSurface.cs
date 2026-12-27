using System.Collections;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

namespace Test.PlayModeTests.Movement
{
    /// <summary>
    /// UseCaseMovementSurface: a ramp ahead of spawn point 0 up to a bridge three high, stairs down its far side; the floor under
    /// the bridge to the left of 1; the floor's edge two to the right of 2.
    /// </summary>
    [PrebuildSetup("Test.PlayModeTests.Editor.UseCaseBundles")]
    internal sealed class WhenAFieldHasAWalkableSurface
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
        public IEnumerator ThenThePlayerWalksUpTheRampAndDownTheStairs()
        {
            yield return UseCaseGame.Enter(UseCaseField.SURFACE, 0);

            Transform player = UseCaseMovement.Body("Player0");

            m_Input.Hold(m_Input.Keyboard.wKey);

            yield return Wait.Until(() => player.position.z > 0f, 8f, "the player reached the middle of the bridge");

            Assert.That(player.position.y, Is.EqualTo(3f).Within(0.1f), "on the bridge");

            yield return Wait.Until(() => player.position.z > 11f, 8f, "the player came down the stairs");

            m_Input.Release(m_Input.Keyboard.wKey);

            Assert.That(player.position.y, Is.EqualTo(0f).Within(0.1f), "on the floor");
        }

        [UnityTest]
        public IEnumerator ThenTheyWalkUnderTheBridge()
        {
            yield return UseCaseGame.Enter(UseCaseField.SURFACE, 1);

            Transform player  = UseCaseMovement.Body("Player0");
            float     highest = 0f;

            m_Input.Hold(m_Input.Keyboard.aKey);

            yield return Wait.Until(() =>
            {
                highest = Mathf.Max(highest, player.position.y);

                return player.position.x < -18f;
            }, 8f, "the player came out beyond the bridge");

            m_Input.Release(m_Input.Keyboard.aKey);

            Assert.That(highest, Is.LessThan(0.1f), "how high they were taken");
        }

        [UnityTest]
        public IEnumerator ThenTheyCannotLeaveTheGround()
        {
            yield return UseCaseGame.Enter(UseCaseField.SURFACE, 2);

            Transform player = UseCaseMovement.Body("Player0");

            m_Input.Hold(m_Input.Keyboard.dKey);

            yield return Wait.Seconds(1.5f);

            m_Input.Release(m_Input.Keyboard.dKey);

            Assert.That(player.position.x, Is.EqualTo(19.5f).Within(0.15f), "half a body in from the floor's edge");
            Assert.That(player.position.y, Is.EqualTo(0f).Within(0.1f), "on the floor");
        }
    }
}
