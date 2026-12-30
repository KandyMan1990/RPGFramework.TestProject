using System.Collections;
using NUnit.Framework;
using UnityEngine.TestTools;

namespace Test.PlayModeTests.Audio
{
    /// <summary>
    /// UseCaseSoundWaitedFor: talked to, UseCaseSound on channel 1, `IS_SOUND_PLAYING 1` each frame until it has ended,
    /// then `ADD_MONEY 1`.
    /// </summary>
    [PrebuildSetup("Test.PlayModeTests.Editor.UseCaseBundles")]
    internal sealed class WhenAScriptWaitsForASoundToEnd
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
        public IEnumerator ThenItGoesOnOnceItHas()
        {
            yield return UseCaseGame.Enter(UseCaseField.AUDIO, 15);
            yield return UseCaseAudio.Silence();

            uint before = UseCaseGame.ReadUint("Money");

            yield return m_Input.Talk();

            yield return Wait.Until(() => UseCaseAudio.Sound("UseCaseSound") != null, 5f, "the sound playing");
            yield return Wait.Seconds(2f);

            Assert.That(UseCaseGame.ReadUint("Money"), Is.EqualTo(before), "the script went on while the sound played");

            yield return Wait.Until(() => UseCaseGame.ReadUint("Money") == before + 1, 3f, "the script went on once the sound ended");

            Assert.That(UseCaseAudio.Sound("UseCaseSound") == null, "the sound ended");
        }
    }
}
