using System.Collections;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

namespace Test.PlayModeTests.SystemAndModules
{
    /// <summary>
    /// UseCasePartyElsewhere, and UseCaseSwitchBack in that field: the third's party, placed in another field, is played there, and
    /// then the leader's again.
    /// </summary>
    [PrebuildSetup("Test.PlayModeTests.Editor.UseCaseBundles")]
    internal sealed class WhenAPartyIsPlayedInAnotherField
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
        public IEnumerator ThenItBeginsAtItsSpawnPoint([ValueSource(typeof(UseCaseParties), nameof(UseCaseParties.Fields))] string field)
        {
            yield return UseCaseGame.Enter(field, 10);
            yield return m_Input.Talk();
            yield return WaitForTheOtherField();

            Assert.That(UseCaseParties.Active, Is.EqualTo(1), "the party being played");
            Assert.That(UseCaseMovement.Apart(UseCaseParties.Third, UseCaseParties.SpawnPoint(1)), Is.LessThan(0.05f), "how far the third is from the spawn point");
            Assert.That(UseCaseMovement.IsShown(UseCaseParties.Third), Is.True, "the third is seen");
            Assert.That(UseCaseMovement.IsShown(UseCaseParties.First), Is.False, "the leader is seen");
        }

        [UnityTest]
        public IEnumerator ThenTheFirstPartyIsWhereItWasLeft([ValueSource(typeof(UseCaseParties), nameof(UseCaseParties.Fields))] string field)
        {
            yield return UseCaseGame.Enter(field, 10);

            Vector3 left = UseCaseParties.First.position;

            yield return m_Input.Talk();
            yield return WaitForTheOtherField();

            yield return m_Input.Talk();
            yield return Wait.Until(() => UseCaseField.IsLoaded(field) && UseCaseGame.TakesInput(), 15f, "the first field took the player's input");

            Assert.That(UseCaseParties.Active, Is.EqualTo(0), "the party being played");
            Assert.That(UseCaseMovement.Apart(UseCaseParties.First, left), Is.LessThan(0.05f), "how far the leader is from where they were left");
            Assert.That(UseCaseParty.SlotOf(UseCaseParty.Second), Is.EqualTo(1), "the second's slot");
            Assert.That(UseCaseMovement.IsShown(UseCaseParties.Third), Is.False, "the third, in the other field, is seen");
        }

        private static IEnumerator WaitForTheOtherField()
        {
            return Wait.Until(() => UseCaseField.IsLoaded(UseCaseParties.ELSEWHERE) && UseCaseGame.TakesInput(), 15f, "the other field took the player's input");
        }
    }
}
