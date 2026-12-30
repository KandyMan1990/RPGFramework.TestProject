using System.Collections;
using NUnit.Framework;
using UnityEngine.TestTools;

namespace Test.PlayModeTests.Audio
{
    /// <summary>
    /// UseCaseAllSoundsFaded: talked to, UseCaseSound at full volume on channel 1 and on none, half a second, then
    /// `FADE_ALL_SOUND_VOLUME 0.25 0.5`.
    /// </summary>
    [PrebuildSetup("Test.PlayModeTests.Editor.UseCaseBundles")]
    internal sealed class WhenEverySoundIsFaded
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
        public IEnumerator ThenBothSoundsFadeToAQuarter()
        {
            yield return UseCaseGame.Enter(UseCaseField.AUDIO, 12);
            yield return UseCaseAudio.Silence();

            yield return m_Input.Talk();

            yield return Wait.Until(() => UseCaseAudio.SoundCountAt("UseCaseSound", 1f) == 2, 2.5f, "both sounds at full volume");
            yield return Wait.Until(() => UseCaseAudio.SoundCountAt("UseCaseSound", 0.25f) == 2, 2.5f, "both sounds at a quarter volume");
        }
    }
}
