using System.Collections;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

namespace Test.PlayModeTests.Movement
{
    /// <summary>
    /// UseCaseStopFollowing: talked to, the leader walks three to the right, the first member `SET_FOLLOWING false`, the
    /// leader walks three more, the first member `SET_FOLLOWING true` and the leader three more, each stage marked by
    /// `ADD_MONEY 1`.
    /// </summary>
    [PrebuildSetup("Test.PlayModeTests.Editor.UseCaseBundles")]
    internal sealed class WhenAMemberStopsFollowing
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
        public IEnumerator ThenOnThePathItStaysAndCatchesUpOnceItFollowsAgain()
        {
            yield return UseCaseGame.Enter(UseCaseField.PARTY, 1);

            Transform player = UseCaseMovement.Body("Player0");
            Transform first  = UseCaseMovement.Body("UseCaseFollower1");
            Transform second = UseCaseMovement.Body("UseCaseFollower2");
            uint      before = UseCaseMovement.Money;

            yield return m_Input.Talk();
            yield return Wait.Until(() => UseCaseMovement.Money == before + 1, 8f, "the leader walked on");

            Vector3 stood = first.position;

            yield return Wait.Until(() => UseCaseMovement.Money == before + 2, 8f, "the leader walked on without the first");

            Assert.That(UseCaseMovement.Apart(first, stood), Is.LessThan(0.05f), "the first stayed where it stopped");
            Assert.That(UseCaseMovement.Apart(second, player.position), Is.InRange(0.9f, 1.1f), "the second closed up behind the leader");

            yield return Wait.Until(() => UseCaseMovement.Money == before + 3, 8f, "the leader walked on with both");

            Assert.That(UseCaseMovement.Apart(first, player.position), Is.InRange(0.9f, 1.1f), "the first caught up, a gap behind");
            Assert.That(UseCaseMovement.Apart(second, player.position), Is.InRange(1.9f, 2.1f), "the second fell back behind it");
        }

        [UnityTest]
        public IEnumerator ThenInsideTheLeaderItStepsOutBehindAndWalksBackIn()
        {
            yield return UseCaseGame.Enter(UseCaseField.PARTY, 1, new UseCaseHiddenFollowers());

            Transform player = UseCaseMovement.Body("Player0");
            Transform first  = UseCaseMovement.Body("UseCaseFollower1");
            Transform second = UseCaseMovement.Body("UseCaseFollower2");
            uint      before = UseCaseMovement.Money;

            yield return m_Input.Talk();
            yield return Wait.Until(() => UseCaseMovement.Money == before + 1, 8f, "the leader walked on");

            Vector3 behind = player.position - Vector3.right;

            yield return Wait.Until(() => UseCaseMovement.Money == before + 2, 8f, "the leader walked on without the first");

            Assert.That(UseCaseMovement.IsShown(first), Is.True, "the first stepped out");
            Assert.That(UseCaseMovement.Apart(first, behind), Is.LessThan(0.15f), "a gap behind where the leader stood, and stayed");
            Assert.That(UseCaseMovement.IsShown(second), Is.False, "the second still inside");

            yield return Wait.Until(() => !UseCaseMovement.IsShown(first), 8f, "the first walked back in");
        }
    }
}
