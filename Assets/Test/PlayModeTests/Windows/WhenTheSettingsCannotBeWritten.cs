using System.Collections;
using NUnit.Framework;
using RPGFramework.Core.Store;
using RPGFramework.Menu.SharedTypes.Constants;
using UnityEngine.TestTools;

namespace Test.PlayModeTests.Windows
{
    /// <summary>Config closed with the music's volume changed, the disk refusing the settings file.</summary>
    [PrebuildSetup("Test.PlayModeTests.Editor.UseCaseBundles")]
    internal sealed class WhenTheSettingsCannotBeWritten
    {
        private UseCaseInput          m_Input;
        private UseCaseFolderInTheWay m_InTheWay;

        [SetUp]
        public void SetUp()
        {
            m_Input    = new UseCaseInput();
            m_InTheWay = null;
        }

        [TearDown]
        public void TearDown()
        {
            m_InTheWay?.Clear();
            m_Input.TearDown();
        }

        [UnityTest]
        public IEnumerator ThenConfigClosesAndTheFieldTakesInput()
        {
            yield return UseCaseGame.Enter(UseCaseField.WINDOWS, 8);

            ISettingsStore settings = UseCaseGame.Resolve<ISettingsStore>();
            float          before   = settings.MusicVolume;
            float          changed  = before > 0.5f ? 0.25f : 0.75f;

            yield return UseCaseGame.OpenMenu(MenuIds.Config, 0);
            yield return Wait.Until(() => UseCaseMenu.Focused() != null, 5f, "Config opened");

            settings.SetMusicVolume(changed);

            m_InTheWay = UseCaseFolderInTheWay.OfWriting("settings.dat");

            UseCaseFolderInTheWay.ExpectAWriteRefused();

            try
            {
                yield return UseCaseGame.CloseMenu(m_Input);
                yield return Wait.Until(UseCaseGame.TakesInput, 5f, "the field took input again");

                Assert.That(settings.MusicVolume, Is.EqualTo(changed), "the volume kept, though not written");
            }
            finally
            {
                settings.SetMusicVolume(before);
            }
        }
    }
}
