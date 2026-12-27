using System.Collections;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

namespace Test.PlayModeTests.Movement
{
    /// <summary>
    /// UseCaseCollisionArea run at, ahead held, which runs, as this project runs by default, with every frame a third of a second long, the
    /// longest Unity lets the game see: `ADD_MONEY 1` on entering it. A run would cover nearly three units in one.
    /// </summary>
    [PrebuildSetup("Test.PlayModeTests.Editor.UseCaseBundles")]
    internal sealed class WhenThePlayerMeetsATriggerInAHitch
    {
        private const int FRAMES = 20;

        private UseCaseInput m_Input;

        [SetUp]
        public void SetUp()
        {
            m_Input = new UseCaseInput();
        }

        [TearDown]
        public void TearDown()
        {
            Time.captureDeltaTime = 0f;

            m_Input.TearDown();
        }

        [UnityTest]
        public IEnumerator ThenItsEnterScriptRuns()
        {
            yield return UseCaseGame.Enter(UseCaseField.MOVEMENT, 25);

            Transform player = UseCaseMovement.Body("Player0");
            uint      before = UseCaseMovement.Money;
            Vector3   from   = player.position;

            m_Input.Hold(m_Input.Keyboard.wKey);

            Time.captureDeltaTime = 1f / 3f;

            for (int i = 0; i < FRAMES && UseCaseMovement.Money == before; i++)
            {
                yield return null;
            }

            m_Input.Release(m_Input.Keyboard.wKey);

            Assert.That(UseCaseMovement.Money, Is.EqualTo(before + 1), $"its enter script, after {UseCaseMovement.Apart(player, from)} units");
        }
    }
}
