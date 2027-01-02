using System.Collections;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

namespace Test.PlayModeTests.SystemAndModules
{
    /// <summary>
    /// UseCasePlate, which gives 1 as it is stepped on and 100 as it is stepped off, moved to where the second's hidden body was
    /// left, who is then named as the leader behind the menu and steps out where the old leader stood.
    /// </summary>
    [PrebuildSetup("Test.PlayModeTests.Editor.UseCaseBundles")]
    internal sealed class WhenTheNewLeaderWasLeftInATrigger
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
        public IEnumerator ThenNothingRuns([ValueSource(typeof(UseCaseParties), nameof(UseCaseParties.Fields))] string field)
        {
            yield return UseCaseGame.Enter(field, 3, new UseCaseHiddenFollowers());

            Vector3 left = UseCaseParties.Second.position;

            UseCaseMovement.Body(UseCaseParties.PLATE).position = left;

            yield return Wait.Seconds(0.25f);

            uint money = UseCaseMovement.Money;

            yield return UseCaseParties.LeadWith(m_Input, UseCaseParty.Second);

            Assert.That(UseCaseMovement.Apart(UseCaseParties.Second, left), Is.GreaterThan(1f), "how far the new leader is from where they were left");
            Assert.That(UseCaseMovement.Money, Is.EqualTo(money), "money, 1 more were the plate stepped on and 100 more were it stepped off");
        }
    }
}
