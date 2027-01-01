using System.Collections;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

namespace Test.PlayModeTests.SystemAndModules
{
    /// <summary>
    /// UseCasePlaceParty and UseCasePartyElsewhere, then X, the button a game may map: the next party is played, in this field or
    /// in another, and the first again after the last.
    /// </summary>
    [PrebuildSetup("Test.PlayModeTests.Editor.UseCaseBundles")]
    internal sealed class WhenTheSwitchIsPressed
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
        public IEnumerator ThenTheNextPartyIsPlayed([ValueSource(typeof(UseCaseParties), nameof(UseCaseParties.Fields))] string field)
        {
            yield return UseCaseGame.Enter(field, 7);
            yield return m_Input.Talk();
            yield return Wait.Until(() => UseCaseParties.IsSwitchEnabled, 5f, "the player may switch");
            yield return UseCaseParties.SwitchTo(m_Input, 1);

            Assert.That(UseCaseMovement.Apart(UseCaseParties.Third, UseCaseParties.SpawnPoint(8)), Is.LessThan(0.05f), "how far the third is from where they waited");
            Assert.That(UseCaseMovement.Apart(UseCaseParties.First, UseCaseParties.SpawnPoint(7)), Is.LessThan(0.05f), "how far the leader is from where they were left");
        }

        [UnityTest]
        public IEnumerator ThenAfterTheLastItIsTheFirst([ValueSource(typeof(UseCaseParties), nameof(UseCaseParties.Fields))] string field)
        {
            yield return UseCaseGame.Enter(field, 7);
            yield return m_Input.Talk();
            yield return Wait.Until(() => UseCaseParties.IsSwitchEnabled, 5f, "the player may switch");
            yield return UseCaseParties.SwitchTo(m_Input, 1);
            yield return UseCaseParties.SwitchTo(m_Input, 0);

            Assert.That(UseCaseMovement.Apart(UseCaseParties.First, UseCaseParties.SpawnPoint(7)), Is.LessThan(0.05f), "how far the leader is from where they were left");
        }

        [UnityTest]
        public IEnumerator ThenAPartyInAnotherFieldIsWhereItWasLeft([ValueSource(typeof(UseCaseParties), nameof(UseCaseParties.Fields))] string field)
        {
            yield return UseCaseGame.Enter(field, 10);
            yield return m_Input.Talk();
            yield return Wait.Until(() => UseCaseField.IsLoaded(UseCaseParties.ELSEWHERE) && UseCaseGame.TakesInput(), 15f, "the other field took the player's input");

            Vector3 began = UseCaseParties.Third.position;

            m_Input.Hold(m_Input.Keyboard.sKey);

            yield return Wait.Until(() => UseCaseMovement.Apart(UseCaseParties.Third, began) > 1f, 5f, "the third walked off");

            m_Input.Release(m_Input.Keyboard.sKey);

            yield return Wait.Seconds(0.5f);

            Vector3 left = UseCaseParties.Third.position;

            yield return UseCaseParties.SwitchTo(m_Input, 0);

            Assert.That(UseCaseField.IsLoaded(field), Is.True, "the first field is loaded");

            yield return UseCaseParties.SwitchTo(m_Input, 1);

            Assert.That(UseCaseField.IsLoaded(UseCaseParties.ELSEWHERE), Is.True, "the other field is loaded again");

            Assert.That(UseCaseMovement.Apart(UseCaseParties.Third, left), Is.LessThan(0.05f), "how far the third is from where they were left");
        }

        [UnityTest]
        public IEnumerator ThenTwoThatWalkTogetherChangePlacesOnTheSpot([ValueSource(typeof(UseCaseParties), nameof(UseCaseParties.Fields))] string field)
        {
            yield return UseCaseGame.Enter(field, 7);

            UseCaseParties.FormSecond(true);

            yield return UseCaseParties.SwitchTo(m_Input, 1);

            Assert.That(UseCaseMovement.Apart(UseCaseParties.Third, UseCaseParties.SpawnPoint(7)), Is.LessThan(0.05f), "how far the third is from where the leader stood");
        }
    }
}
