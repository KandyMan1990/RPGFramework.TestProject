using System.Collections;
using NUnit.Framework;
using RPGFramework.Field;
using UnityEngine;
using UnityEngine.TestTools;

namespace Test.PlayModeTests.Movement
{
    /// <summary>
    /// UseCaseParty under the field's around-the-leader driver, bound globally as a game's own would be. Each spot 1.5 behind the leader, caught up past 12.
    /// </summary>
    [PrebuildSetup("Test.PlayModeTests.Editor.UseCaseBundles")]
    internal sealed class WhenThePartyFollowsAroundTheLeader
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

        /// <summary>
        /// UseCaseAroundCorner: talked to, the leader runs faster than a member can, along a wall two ahead, past its end,
        /// and back behind it, then `ADD_MONEY 1`.
        /// </summary>
        [UnityTest]
        public IEnumerator ThenTheyRoundTheWallTheLeaderRounded()
        {
            yield return UseCaseGame.Enter(UseCaseField.PARTY, 4, new AroundTheLeaderFollowerDriver(1.5f, 12f));

            Transform player = UseCaseMovement.Body("Player0");
            Transform first  = UseCaseMovement.Body("UseCaseFollower1");
            Transform second = UseCaseMovement.Body("UseCaseFollower2");
            uint      before = UseCaseMovement.Money;

            yield return m_Input.Talk();
            yield return Wait.Until(() => UseCaseMovement.Money == before + 1, 8f, "the leader ran round behind the wall");
            yield return Wait.Until(() => IsBeside(first, player) && IsBeside(second, player), 10f, "both came round the wall to the leader");
        }

        /// <summary>UseCaseCatchUp: talked to, the leader's own script puts it fourteen to the right, then `ADD_MONEY 1`.</summary>
        [UnityTest]
        public IEnumerator ThenTooFarBehindTheyArePutNearIt()
        {
            yield return UseCaseGame.Enter(UseCaseField.PARTY, 5, new AroundTheLeaderFollowerDriver(1.5f, 12f));

            Transform player = UseCaseMovement.Body("Player0");
            Transform first  = UseCaseMovement.Body("UseCaseFollower1");
            Transform second = UseCaseMovement.Body("UseCaseFollower2");
            uint      before = UseCaseMovement.Money;

            yield return m_Input.Talk();
            yield return Wait.Until(() => UseCaseMovement.Money == before + 1, 8f, "the leader was moved");
            yield return Wait.Seconds(0.2f);

            Assert.That(UseCaseMovement.Apart(first, player), Is.LessThan(2.5f), "the first put near it");
            Assert.That(UseCaseMovement.Apart(second, player), Is.LessThan(2.5f), "the second put near it");
        }

        // Near the leader and on its side of the wall, which stands two short of it.
        private static bool IsBeside(Transform member, Transform leader)
        {
            return UseCaseMovement.Apart(member, leader) < 3f && UseCaseMovement.Ahead(member) > UseCaseMovement.Ahead(leader) - 1.75f;
        }
    }
}
