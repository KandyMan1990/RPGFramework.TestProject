using System.Collections;
using NUnit.Framework;
using RPGFramework.Field;
using UnityEngine;
using UnityEngine.TestTools;

namespace Test.PlayModeTests.Movement
{
    /// <summary>
    /// UseCaseJoinParty: talked to, the leader walks three to the right, both members `SET_FOLLOWING false`, the leader
    /// walks four more, the first member's own script `JOIN_PARTY` — the leader walking back up to it, the second already
    /// near — and the leader walks three on from there, each stage marked by `ADD_MONEY 1`.
    /// </summary>
    [PrebuildSetup("Test.PlayModeTests.Editor.UseCaseBundles")]
    internal sealed class WhenThePartyJoinsUp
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
        public IEnumerator ThenOnThePathTheyWalkUpAndFollowAgain()
        {
            yield return UseCaseGame.Enter(UseCaseField.PARTY, 2);

            Transform player = UseCaseMovement.Body("Player0");
            Transform first  = UseCaseMovement.Body("UseCaseFollower1");
            Transform second = UseCaseMovement.Body("UseCaseFollower2");
            uint      before = UseCaseMovement.Money;

            yield return m_Input.Talk();
            yield return Wait.Until(() => UseCaseMovement.Money == before + 1, 8f, "the leader walked on without them");

            Assert.That(UseCaseMovement.Apart(first, player.position), Is.GreaterThan(3.5f), "the first stayed behind");
            Assert.That(UseCaseMovement.Apart(second, player.position), Is.GreaterThan(4.5f), "the second stayed behind");

            yield return Wait.Until(() => UseCaseMovement.Money == before + 2, 8f, "the script went on once both arrived");

            Assert.That(UseCaseMovement.Apart(player, first), Is.InRange(0.7f, 1.3f), "the leader walked back up to the first, a gap short");
            Assert.That(UseCaseMovement.Apart(second, player.position), Is.InRange(1.7f, 2.3f), "the second two gaps from the leader");

            yield return Wait.Until(() => UseCaseMovement.Money == before + 3, 8f, "the leader walked on with them");

            Assert.That(UseCaseMovement.Apart(first, player.position), Is.InRange(0.8f, 1.2f), "the first following a gap behind");
            Assert.That(UseCaseMovement.Apart(second, player.position), Is.InRange(1.8f, 2.2f), "the second two gaps behind");
        }

        [UnityTest]
        public IEnumerator ThenAroundTheLeaderTheyWalkUpAndFollowAgain()
        {
            yield return UseCaseGame.Enter(UseCaseField.PARTY, 2, new AroundTheLeaderFollowerDriver(1.5f, 12f));

            Transform player = UseCaseMovement.Body("Player0");
            Transform first  = UseCaseMovement.Body("UseCaseFollower1");
            Transform second = UseCaseMovement.Body("UseCaseFollower2");
            uint      before = UseCaseMovement.Money;

            yield return m_Input.Talk();
            yield return Wait.Until(() => UseCaseMovement.Money == before + 1, 8f, "the leader walked on without them");

            Assert.That(UseCaseMovement.Apart(first, player.position), Is.GreaterThan(3.5f), "the first stayed behind");
            Assert.That(UseCaseMovement.Apart(second, player.position), Is.GreaterThan(3.5f), "the second stayed behind");

            yield return Wait.Until(() => UseCaseMovement.Money == before + 2, 8f, "the script went on once all arrived");

            Assert.That(UseCaseMovement.Apart(player, first), Is.InRange(0.7f, 1.3f), "the leader walked back up to the first, a gap short");

            yield return Wait.Until(() => UseCaseMovement.Money == before + 3, 8f, "the leader walked on with them");
            yield return Wait.Until(() => UseCaseMovement.Apart(first, player) < 3f && UseCaseMovement.Apart(second, player) < 3f, 6f, "both following around it");
        }

        [UnityTest]
        public IEnumerator ThenInsideTheLeaderTheyWalkUpAndGoInside()
        {
            yield return UseCaseGame.Enter(UseCaseField.PARTY, 2, new UseCaseHiddenFollowers());

            Transform first  = UseCaseMovement.Body("UseCaseFollower1");
            Transform second = UseCaseMovement.Body("UseCaseFollower2");
            uint      before = UseCaseMovement.Money;

            yield return m_Input.Talk();
            yield return Wait.Until(() => UseCaseMovement.Money == before + 1, 8f, "the leader walked on without them");

            Assert.That(UseCaseMovement.IsShown(first) && UseCaseMovement.IsShown(second), Is.True, "both stepped out");

            yield return Wait.Until(() => UseCaseMovement.Money == before + 2, 8f, "the script went on once both arrived");

            Assert.That(UseCaseMovement.IsShown(first) || UseCaseMovement.IsShown(second), Is.False, "both gone inside");
        }
    }
}
