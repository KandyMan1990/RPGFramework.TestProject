using System.Collections;
using NUnit.Framework;
using UnityEngine.TestTools;

namespace Test.PlayModeTests.Audio
{
    /// <summary>
    /// UseCaseAllSounds: talked to, UseCaseSound at full volume on channel 1 and on none, `SET_ALL_SOUND_VOLUME 0.5`, then
    /// UseCaseSound at full volume on channel 2.
    /// </summary>
    [PrebuildSetup("Test.PlayModeTests.Editor.UseCaseBundles")]
    internal sealed class WhenEverySoundIsSet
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
        public IEnumerator ThenTheSoundsPlayingAreAtHalf()
        {
            yield return UseCaseGame.Enter(UseCaseField.AUDIO, 11);
            yield return UseCaseAudio.Silence();

            yield return m_Input.Talk();

            yield return Wait.Until(() => UseCaseAudio.SoundCountAt("UseCaseSound", 0.5f) == 2, 2.5f, "both sounds at half volume");
        }

        [UnityTest]
        public IEnumerator ThenASoundPlayedAfterwardsIsAtItsOwnVolume()
        {
            yield return UseCaseGame.Enter(UseCaseField.AUDIO, 11);
            yield return UseCaseAudio.Silence();

            yield return m_Input.Talk();

            yield return Wait.Until(() => UseCaseAudio.SoundCount("UseCaseSound") == 3, 2.5f, "all three sounds playing");
            yield return Wait.Until(() => UseCaseAudio.SoundCountAt("UseCaseSound", 0.5f) == 2 && UseCaseAudio.SoundCountAt("UseCaseSound", 1f) == 1, 2.5f, "the last sound alone at full volume");
        }
    }
}
