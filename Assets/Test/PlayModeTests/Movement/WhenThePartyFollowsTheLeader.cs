using System.Collections;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

namespace Test.PlayModeTests.Movement
{
    /// <summary>
    /// UseCaseParty: the party set to the player and two more members as the field loads, followed on the leader's path a
    /// gap of one apart, and the player walking right.
    /// </summary>
    [PrebuildSetup("Test.PlayModeTests.Editor.UseCaseBundles")]
    internal sealed class WhenThePartyFollowsTheLeader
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
        public IEnumerator ThenTheyWalkBehindItAGapApart()
        {
            yield return UseCaseGame.Enter(UseCaseField.PARTY, 0);

            Transform player = UseCaseMovement.Body("Player0");
            Transform first  = UseCaseMovement.Body("UseCaseFollower1");
            Transform second = UseCaseMovement.Body("UseCaseFollower2");

            Assert.That(UseCaseMovement.Apart(first, player.position), Is.LessThan(0.05f), "the first member started on the leader's spot");
            Assert.That(UseCaseMovement.Apart(second, player.position), Is.LessThan(0.05f), "the second member started on the leader's spot");

            // Walked, as its time was set at a walk: this project runs by default.
            m_Input.Hold(m_Input.Keyboard.leftShiftKey);
            m_Input.Hold(m_Input.Keyboard.dKey);

            yield return Wait.Seconds(1.5f);

            m_Input.Release(m_Input.Keyboard.leftShiftKey);
            m_Input.Release(m_Input.Keyboard.dKey);

            yield return Wait.Seconds(0.5f);

            Assert.That(UseCaseMovement.Apart(first, player.position), Is.InRange(0.9f, 1.1f), "the first member a gap behind");
            Assert.That(UseCaseMovement.Apart(second, player.position), Is.InRange(1.9f, 2.1f), "the second member two gaps behind");
            Assert.That(second.position.x, Is.LessThan(first.position.x), "the second behind the first");
            Assert.That(first.position.x, Is.LessThan(player.position.x), "the first behind the leader");
        }
    }
}
