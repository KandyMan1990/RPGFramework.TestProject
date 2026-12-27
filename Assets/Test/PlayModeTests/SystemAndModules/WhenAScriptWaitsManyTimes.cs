using System.Collections;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

namespace Test.PlayModeTests.SystemAndModules
{
    /// <summary>
    /// UseCaseManyWaits: talked to, `ADD_MONEY 1`, thirty `WAIT_SECONDS 0.1`, then `ADD_MONEY 1`, every frame made exactly as
    /// long as the frame rate asks.
    /// </summary>
    [PrebuildSetup("Test.PlayModeTests.Editor.UseCaseBundles")]
    internal sealed class WhenAScriptWaitsManyTimes
    {
        private const float SECONDS = 3f;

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
        public IEnumerator ThenItTakesAsLongAsItsWaitsSay([Values(30, 144)] int framesASecond)
        {
            yield return UseCaseGame.Enter(UseCaseField.SYSTEM, 26);

            float frame  = 1f / framesASecond;
            uint  before = UseCaseGame.ReadUint("Money");

            Time.captureDeltaTime = frame;

            m_Input.Hold(m_Input.Keyboard.eKey);

            yield return Wait.Until(() => UseCaseGame.ReadUint("Money") == before + 1, 5f, "the script began");

            float began = Time.time;

            m_Input.Release(m_Input.Keyboard.eKey);

            yield return Wait.Until(() => UseCaseGame.ReadUint("Money") == before + 2, 20f, "the script ended");

            Assert.That(Time.time - began, Is.EqualTo(SECONDS).Within(frame * 1.01f), "how long its waits took");
        }
    }
}
