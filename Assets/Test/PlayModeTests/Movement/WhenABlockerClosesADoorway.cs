using System.Collections;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

namespace Test.PlayModeTests.Movement
{
    /// <summary>
    /// UseCaseMovementSurface's spawn point 3, facing a doorway four ahead that its blocker closes. UseCaseBlockerOpened, talked to
    /// from there: `BLOCKER_ACTIVATION 0 false` and `ADD_MONEY 1`.
    /// </summary>
    [PrebuildSetup("Test.PlayModeTests.Editor.UseCaseBundles")]
    internal sealed class WhenABlockerClosesADoorway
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
        public IEnumerator ThenThePlayerStopsAtIt()
        {
            yield return UseCaseGame.Enter(UseCaseField.SURFACE, 3);

            Transform player = UseCaseMovement.Body("Player0");

            m_Input.Hold(m_Input.Keyboard.wKey);

            yield return Wait.Seconds(1.5f);

            m_Input.Release(m_Input.Keyboard.wKey);

            Assert.That(player.position.z, Is.InRange(2f, 3.6f), "up to the door and no further");
        }

        [UnityTest]
        public IEnumerator ThenOnceItOpensTheyWalkThrough()
        {
            yield return UseCaseGame.Enter(UseCaseField.SURFACE, 3);

            Transform player = UseCaseMovement.Body("Player0");
            uint      before = UseCaseMovement.Money;

            yield return m_Input.Talk();
            yield return Wait.Until(() => UseCaseMovement.Money == before + 1, 5f, "the door opened");

            m_Input.Hold(m_Input.Keyboard.wKey);

            yield return Wait.Until(() => player.position.z > 6f, 5f, "the player walked through the doorway");

            m_Input.Release(m_Input.Keyboard.wKey);
        }
    }
}
