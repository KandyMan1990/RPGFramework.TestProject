using System.Collections;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

namespace Test.PlayModeTests.SystemAndModules
{
    /// <summary>
    /// UseCasePlaceParty: talked to, the third's party is formed and `PLACE_PARTY` has it wait at a spawn point two to the right.
    /// The third, talked to, is played.
    /// </summary>
    [PrebuildSetup("Test.PlayModeTests.Editor.UseCaseBundles")]
    internal sealed class WhenAPartyIsPlacedInTheField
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
        public IEnumerator ThenItsLeaderIsSeenThere([ValueSource(typeof(UseCaseParties), nameof(UseCaseParties.Fields))] string field)
        {
            yield return UseCaseGame.Enter(field, 7);

            Vector3 stood = UseCaseParties.First.position;

            yield return m_Input.Talk();

            yield return Wait.Until(() => UseCaseMovement.IsShown(UseCaseParties.Third), 5f, "the third is seen");

            Assert.That(UseCaseMovement.Apart(UseCaseParties.Third, UseCaseParties.SpawnPoint(8)), Is.LessThan(0.05f), "how far the third is from the spawn point");
            Assert.That(UseCaseParties.Active, Is.EqualTo(0), "the party being played");
            Assert.That(UseCaseMovement.Apart(UseCaseParties.First, stood), Is.LessThan(0.05f), "how far the leader went");
        }

        [UnityTest]
        public IEnumerator ThenItsLeaderIsInTheWay([ValueSource(typeof(UseCaseParties), nameof(UseCaseParties.Fields))] string field)
        {
            yield return UseCaseGame.Enter(field, 7);
            yield return m_Input.Talk();

            yield return Wait.Until(() => UseCaseMovement.IsShown(UseCaseParties.Third), 5f, "the third is seen");

            m_Input.Hold(m_Input.Keyboard.dKey);

            yield return Wait.Seconds(2f);

            m_Input.Release(m_Input.Keyboard.dKey);

            Assert.That(UseCaseMovement.Apart(UseCaseParties.First, UseCaseParties.Third), Is.InRange(0.5f, 1.1f), "how far apart the leaders are");
            Assert.That(UseCaseMovement.Apart(UseCaseParties.Third, UseCaseParties.SpawnPoint(8)), Is.LessThan(0.05f), "how far the third was pushed");
        }

        [UnityTest]
        public IEnumerator ThenItsLeaderTalkedToIsPlayed([ValueSource(typeof(UseCaseParties), nameof(UseCaseParties.Fields))] string field)
        {
            yield return UseCaseGame.Enter(field, 7);
            yield return m_Input.Talk();

            yield return Wait.Until(() => UseCaseMovement.IsShown(UseCaseParties.Third), 5f, "the third is seen");

            m_Input.Hold(m_Input.Keyboard.dKey);

            yield return Wait.Seconds(2f);

            m_Input.Release(m_Input.Keyboard.dKey);

            yield return Wait.Seconds(0.25f);

            Vector3 left   = UseCaseParties.First.position;
            Vector3 behind = UseCaseParties.Second.position;

            yield return m_Input.Talk();
            yield return UseCaseParties.WaitForTheThird();

            Assert.That(UseCaseMovement.Apart(UseCaseParties.Third, UseCaseParties.SpawnPoint(8)), Is.LessThan(0.05f), "how far the third is from where they waited");
            Assert.That(UseCaseMovement.Apart(UseCaseParties.First, left), Is.LessThan(0.05f), "how far the leader is from where they were left");
            Assert.That(UseCaseMovement.IsShown(UseCaseParties.First), Is.True, "the leader is seen waiting");
            Assert.That(UseCaseMovement.IsShown(UseCaseParties.Second), Is.True, "the second is seen waiting");
            Assert.That(UseCaseMovement.Apart(UseCaseParties.Second, behind), Is.LessThan(0.05f), "how far the second is from where they were left");
        }

        [UnityTest]
        public IEnumerator ThenItsFollowersStayHiddenInAGameThatHidesThem([ValueSource(typeof(UseCaseParties), nameof(UseCaseParties.Fields))] string field)
        {
            yield return UseCaseGame.Enter(field, 5, new UseCaseHiddenFollowers());
            yield return m_Input.Talk();
            yield return UseCaseParties.WaitForTheThird();

            Assert.That(UseCaseMovement.IsShown(UseCaseParties.First), Is.True, "the leader is seen waiting");
            Assert.That(UseCaseMovement.IsShown(UseCaseParties.Second), Is.False, "the second, inside the leader, is seen");
        }
    }
}
