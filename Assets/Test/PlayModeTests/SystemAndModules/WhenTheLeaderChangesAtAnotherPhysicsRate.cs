using System.Collections;
using NUnit.Framework;
using RPGFramework.Field;
using UnityEngine;
using UnityEngine.TestTools;

namespace Test.PlayModeTests.SystemAndModules
{
    /// <summary>
    /// WhenTheLeaderChangesOnATrigger again, in a game whose physics runs ten steps a second and in one whose runs two hundred.
    /// </summary>
    [PrebuildSetup("Test.PlayModeTests.Editor.UseCaseBundles")]
    internal sealed class WhenTheLeaderChangesAtAnotherPhysicsRate
    {
        private UseCaseInput m_Input;
        private float        m_StepSeconds;

        [SetUp]
        public void SetUp()
        {
            m_Input       = new UseCaseInput();
            m_StepSeconds = Time.fixedDeltaTime;
        }

        [TearDown]
        public void TearDown()
        {
            Time.fixedDeltaTime = m_StepSeconds;

            m_Input.TearDown();
        }

        [UnityTest]
        public IEnumerator ThenNothingRunsForOneWhoTakesTheirPlace([ValueSource(typeof(UseCaseParties), nameof(UseCaseParties.Fields))] string field, [Values(0.1f, 0.005f)] float stepSeconds)
        {
            Time.fixedDeltaTime = stepSeconds;

            yield return UseCaseGame.Enter(field, 5, new UseCaseHiddenFollowers());
            yield return Wait.Seconds(0.5f);

            uint money = UseCaseMovement.Money;

            yield return UseCaseParties.LeadWith(m_Input, UseCaseParty.Second);

            Assert.That(UseCaseMovement.Money, Is.EqualTo(money), "money, 1 more were the plate stepped on again");
        }

        [UnityTest]
        public IEnumerator ThenItIsLeftOnceForOneWhoStandsOffIt([ValueSource(typeof(UseCaseParties), nameof(UseCaseParties.Fields))] string field, [Values(0.1f, 0.005f)] float stepSeconds)
        {
            Time.fixedDeltaTime = stepSeconds;

            yield return UseCaseGame.Enter(field, 5, new AroundTheLeaderFollowerDriver(1.5f, 12f));
            yield return Wait.Seconds(0.5f);

            uint money = UseCaseMovement.Money;

            yield return UseCaseParties.LeadWith(m_Input, UseCaseParty.Second);

            Assert.That(UseCaseMovement.Money, Is.EqualTo(money + 100), "money, 100 more as the plate comes up");
        }
    }
}
