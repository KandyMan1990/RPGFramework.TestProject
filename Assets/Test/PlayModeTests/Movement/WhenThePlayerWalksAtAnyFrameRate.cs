using System.Collections;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

namespace Test.PlayModeTests.Movement
{
    /// <summary>
    /// UseCaseMovement's third spawn point, open ground to its right and the middle of the field, so its camera's bounds do
    /// not hold the view, with right held, which runs, as this project runs by default: every frame made
    /// exactly as long as the frame rate asks, which a physics step's length never divides into evenly.
    /// </summary>
    [PrebuildSetup("Test.PlayModeTests.Editor.UseCaseBundles")]
    internal sealed class WhenThePlayerWalksAtAnyFrameRate
    {
        private const float TOLERANCE = 0.001f;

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
        public IEnumerator ThenEveryFrameTakesItAsFar([Values(30, 144)] int framesASecond)
        {
            yield return SetWalking(framesASecond);

            Transform player   = UseCaseMovement.Body("Player0");
            Vector3   last     = player.position;
            float     shortest = float.MaxValue;
            float     longest  = 0f;

            for (int i = 0; i < framesASecond / 2; i++)
            {
                yield return null;

                float step = UseCaseMovement.Apart(player, last);

                shortest = Mathf.Min(shortest, step);
                longest  = Mathf.Max(longest, step);
                last     = player.position;
            }

            m_Input.Release(m_Input.Keyboard.dKey);

            Assert.That(shortest, Is.GreaterThan(TOLERANCE), "a frame it stood still in");
            Assert.That(longest - shortest, Is.LessThan(TOLERANCE), "the longest frame's step over the shortest's");
        }

        [UnityTest]
        public IEnumerator ThenTheCameraKeepsItsDistance([Values(30, 144)] int framesASecond)
        {
            yield return SetWalking(framesASecond);

            Transform player   = UseCaseMovement.Body("Player0");
            Transform view     = UseCaseScreen.View().transform;
            Vector3   distance = view.position - player.position;
            float     furthest = 0f;

            for (int i = 0; i < framesASecond / 2; i++)
            {
                yield return null;

                furthest = Mathf.Max(furthest, Vector3.Distance(distance, view.position - player.position));
            }

            m_Input.Release(m_Input.Keyboard.dKey);

            Assert.That(furthest, Is.LessThan(TOLERANCE), "how far the camera was from where it keeps to the player");
        }

        [UnityTest]
        public IEnumerator ThenItStandsAsSoonAsTheKeyIsLetGo([Values(30, 144)] int framesASecond)
        {
            yield return SetWalking(framesASecond);

            Transform player = UseCaseMovement.Body("Player0");

            m_Input.Release(m_Input.Keyboard.dKey);

            // The frame that reads the key.
            yield return null;

            Vector3 stood = player.position;

            yield return null;
            yield return null;

            Assert.That(UseCaseMovement.Apart(player, stood), Is.EqualTo(0f), "how far it went on");
        }

        private IEnumerator SetWalking(int framesASecond)
        {
            yield return UseCaseGame.Enter(UseCaseField.MOVEMENT, 2);

            Time.captureDeltaTime = 1f / framesASecond;

            m_Input.Hold(m_Input.Keyboard.dKey);

            for (int i = 0; i < framesASecond / 5; i++)
            {
                yield return null;
            }
        }
    }
}
