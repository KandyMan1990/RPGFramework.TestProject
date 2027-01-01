using System.Collections;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

namespace Test.PlayModeTests.SystemAndModules
{
    /// <summary>
    /// UseCaseSameSpot: the third's party is placed where the player stands and played at once.
    /// </summary>
    [PrebuildSetup("Test.PlayModeTests.Editor.UseCaseBundles")]
    internal sealed class WhenTwoPartiesStandOnOneSpot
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
        public IEnumerator ThenTheSecondWalksOffOnTheGround([ValueSource(typeof(UseCaseParties), nameof(UseCaseParties.Fields))] string field)
        {
            yield return UseCaseGame.Enter(field, 9);
            yield return m_Input.Talk();
            yield return UseCaseParties.WaitForTheThird();

            Vector3 stood = UseCaseParties.SpawnPoint(9);

            m_Input.Hold(m_Input.Keyboard.dKey);

            yield return Wait.Until(() => UseCaseMovement.Apart(UseCaseParties.Third, stood) > 1.5f, 5f, "the third walked off");

            Assert.That(Vector3.Dot(UseCaseParties.Third.position - stood, UseCaseProject.Up), Is.EqualTo(0f).Within(0.02f), "how high the third is");
            Assert.That(UseCaseMovement.Apart(UseCaseParties.First, stood), Is.LessThan(0.05f), "how far the leader was pushed");
        }
    }
}
