using System.Collections;
using NUnit.Framework;
using RPGFramework.Field;
using UnityEngine;
using UnityEngine.TestTools;

namespace Test.PlayModeTests.Movement
{
    /// <summary>
    /// UseCasePartySurface under the field's around-the-leader driver, bound globally as a game's own would be, on ground the
    /// members find their way over. Each scene's leader is put beyond a wall by its own script, nearer than they are caught
    /// up from, then `ADD_MONEY 1`, so it leaves no path round to walk.
    /// </summary>
    [PrebuildSetup("Test.PlayModeTests.Editor.UseCaseBundles")]
    internal sealed class WhenThePartyFindsItsOwnWayRound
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

        /// <summary>UseCaseRoundTheWall: a wall eight long straight ahead, open at both its ends.</summary>
        [UnityTest]
        public IEnumerator ThenTheyRoundAWallTheLeaderDidNot()
        {
            yield return PutTheLeaderBeyondTheWall(1);
        }

        /// <summary>UseCaseThroughTheOpenDoor: a wall with a doorway a blocker closes straight ahead, and another open to its right.</summary>
        [UnityTest]
        public IEnumerator ThenTheyGoByTheDoorwayThatIsOpen()
        {
            yield return PutTheLeaderBeyondTheWall(2);
        }

        private IEnumerator PutTheLeaderBeyondTheWall(int spawn)
        {
            yield return UseCaseGame.Enter(UseCaseField.PARTY_SURFACE, spawn, new AroundTheLeaderFollowerDriver(1.5f, 12f));

            Transform player = UseCaseMovement.Body("Player0");
            Transform first  = UseCaseMovement.Body("UseCaseFollower1");
            Transform second = UseCaseMovement.Body("UseCaseFollower2");
            uint      before = UseCaseMovement.Money;

            yield return m_Input.Talk();
            yield return Wait.Until(() => UseCaseMovement.Money == before + 1, 8f, "the leader was put beyond the wall");

            Assert.That(UseCaseMovement.Apart(first, player), Is.GreaterThan(4f), "the first left behind it");

            yield return Wait.Until(() => IsBeside(first, player) && IsBeside(second, player), 12f, "both came round to the leader");
        }

        // Near the leader and on its side of the wall, which stands three short of it.
        private static bool IsBeside(Transform member, Transform leader)
        {
            return UseCaseMovement.Apart(member, leader) < 3f && UseCaseMovement.Ahead(member) > UseCaseMovement.Ahead(leader) - 2.5f;
        }
    }
}
