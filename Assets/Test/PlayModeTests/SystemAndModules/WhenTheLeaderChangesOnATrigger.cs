using System.Collections;
using NUnit.Framework;
using RPGFramework.Field;
using UnityEngine.TestTools;

namespace Test.PlayModeTests.SystemAndModules
{
    /// <summary>
    /// The leader on UseCasePlate, which gives 1 as it is stepped on and 100 as it is stepped off, when the second is named as the
    /// leader behind the menu: in their place where the party is hidden inside the leader, and off the plate where it stands around.
    /// </summary>
    [PrebuildSetup("Test.PlayModeTests.Editor.UseCaseBundles")]
    internal sealed class WhenTheLeaderChangesOnATrigger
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
        public IEnumerator ThenNothingRunsForOneWhoTakesTheirPlace([ValueSource(typeof(UseCaseParties), nameof(UseCaseParties.Fields))] string field)
        {
            yield return UseCaseGame.Enter(field, 5, new UseCaseHiddenFollowers());
            yield return Wait.Seconds(0.25f);

            uint money = UseCaseMovement.Money;

            yield return UseCaseParties.LeadWith(m_Input, UseCaseParty.Second);

            Assert.That(UseCaseMovement.Apart(UseCaseParties.Second, UseCaseParties.SpawnPoint(5)), Is.LessThan(0.05f), "how far the new leader is from the plate");
            Assert.That(UseCaseMovement.Money, Is.EqualTo(money), "money, 1 more were the plate stepped on again");
        }

        [UnityTest]
        public IEnumerator ThenItIsLeftOnceForOneWhoStandsOffIt([ValueSource(typeof(UseCaseParties), nameof(UseCaseParties.Fields))] string field)
        {
            yield return UseCaseGame.Enter(field, 5, new AroundTheLeaderFollowerDriver(1.5f, 12f));
            yield return Wait.Seconds(0.25f);

            uint money = UseCaseMovement.Money;

            yield return UseCaseParties.LeadWith(m_Input, UseCaseParty.Second);

            Assert.That(UseCaseMovement.Apart(UseCaseParties.Second, UseCaseParties.SpawnPoint(5)), Is.GreaterThan(0.6f), "how far the new leader is from the plate");
            Assert.That(UseCaseMovement.Money, Is.EqualTo(money + 100), "money, 100 more as the plate comes up");
        }
    }
}
