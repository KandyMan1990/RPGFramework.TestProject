using System.Collections;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

namespace Test.PlayModeTests.Movement
{
    /// <summary>
    /// UseCaseWalkedUpARamp, on UseCaseMovementSurface: talked to, `MOVE_ENTITY_AND_WAIT` to a landing two high, up a ramp to its
    /// right, and `ADD_MONEY 1`.
    /// </summary>
    [PrebuildSetup("Test.PlayModeTests.Editor.UseCaseBundles")]
    internal sealed class WhenACharacterIsWalkedUpARamp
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
        public IEnumerator ThenItArrivesOnTheLanding()
        {
            yield return UseCaseGame.Enter(UseCaseField.SURFACE, 4);

            Transform actor  = UseCaseMovement.Body("UseCaseWalkedUpARamp");
            uint      before = UseCaseMovement.Money;

            yield return m_Input.Talk();
            yield return Wait.Until(() => UseCaseMovement.Money == before + 1, 8f, "the script went on once it arrived");

            Assert.That(Vector3.Distance(actor.position, new Vector3(12.5f, 2f, -10f)), Is.LessThan(0.15f), "how far from the point");
        }
    }
}
