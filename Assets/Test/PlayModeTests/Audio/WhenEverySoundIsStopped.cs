using System.Collections;
using NUnit.Framework;
using UnityEngine.TestTools;

namespace Test.PlayModeTests.Audio
{
    /// <summary>
    /// UseCaseAllSoundsStopped: talked to, UseCaseSound on channels 1 and 2 and on none, half a second, then
    /// `STOP_ALL_SOUNDS`, well before their three seconds end.
    /// </summary>
    [PrebuildSetup("Test.PlayModeTests.Editor.UseCaseBundles")]
    internal sealed class WhenEverySoundIsStopped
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
        public IEnumerator ThenNoneIsPlaying()
        {
            yield return UseCaseGame.Enter(UseCaseField.AUDIO, 14);
            yield return UseCaseAudio.Silence();

            yield return m_Input.Talk();

            yield return Wait.Until(() => UseCaseAudio.SoundCount("UseCaseSound") == 3, 5f, "all three sounds playing");
            yield return Wait.Until(() => UseCaseAudio.SoundCount("UseCaseSound") == 0, 1.5f, "all three stopped before they ended");
        }
    }
}
