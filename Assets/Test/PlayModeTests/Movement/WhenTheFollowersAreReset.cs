using System.Collections;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

namespace Test.PlayModeTests.Movement
{
    /// <summary>
    /// UseCaseResetFollowers: talked to, the leader walks three to the right, its own script `SET_ENTITY_POSITION`s it
    /// four ahead, then `RESET_FOLLOWERS`, and it walks three to the right again, each stage marked by `ADD_MONEY 1`.
    /// </summary>
    [PrebuildSetup("Test.PlayModeTests.Editor.UseCaseBundles")]
    internal sealed class WhenTheFollowersAreReset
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
        public IEnumerator ThenOnThePathTheyStartAgainOnTheLeader()
        {
            yield return UseCaseGame.Enter(UseCaseField.PARTY, 3);

            Transform player = UseCaseMovement.Body("Player0");
            Transform first  = UseCaseMovement.Body("UseCaseFollower1");
            Transform second = UseCaseMovement.Body("UseCaseFollower2");
            uint      before = UseCaseMovement.Money;

            yield return m_Input.Talk();
            yield return Wait.Until(() => UseCaseMovement.Money == before + 1, 8f, "the leader was moved and the followers reset");

            Vector3 moved = player.position;

            Assert.That(UseCaseMovement.Apart(first, moved), Is.LessThan(0.05f), "the first on the leader's spot");
            Assert.That(UseCaseMovement.Apart(second, moved), Is.LessThan(0.05f), "the second on the leader's spot");

            yield return Wait.Until(() => UseCaseMovement.Money == before + 2, 8f, "the leader walked on");

            Assert.That(UseCaseMovement.Apart(first, moved + Vector3.right * 2f), Is.LessThan(0.1f), "the first a gap behind, from there");
            Assert.That(UseCaseMovement.Apart(second, moved + Vector3.right), Is.LessThan(0.1f), "the second two gaps behind, from there");
        }

        [UnityTest]
        public IEnumerator ThenInsideTheLeaderTheyStayInside()
        {
            yield return UseCaseGame.Enter(UseCaseField.PARTY, 3, new UseCaseHiddenFollowers());

            Transform first  = UseCaseMovement.Body("UseCaseFollower1");
            Transform second = UseCaseMovement.Body("UseCaseFollower2");
            uint      before = UseCaseMovement.Money;

            yield return m_Input.Talk();
            yield return Wait.Until(() => UseCaseMovement.Money == before + 2, 8f, "the leader was moved, reset and walked on");

            Assert.That(UseCaseMovement.IsShown(first) || UseCaseMovement.IsShown(second), Is.False, "both still inside");
        }
    }
}
