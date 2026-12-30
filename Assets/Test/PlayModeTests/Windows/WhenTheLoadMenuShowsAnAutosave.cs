using System.Collections;
using NUnit.Framework;
using RPGFramework.Core.SaveData;
using RPGFramework.Menu.SharedTypes.Constants;
using UnityEngine.TestTools;

namespace Test.PlayModeTests.Windows
{
    /// <summary>A playthrough the player has saved and the game has then autosaved, the Load menu opened.</summary>
    [PrebuildSetup("Test.PlayModeTests.Editor.UseCaseBundles")]
    internal sealed class WhenTheLoadMenuShowsAnAutosave
    {
        private UseCaseInput     m_Input;
        private UseCaseAutosaves m_Autosaves;
        private string           m_File;

        [SetUp]
        public void SetUp()
        {
            m_Input     = new UseCaseInput();
            m_Autosaves = new UseCaseAutosaves();
            m_File      = null;
        }

        [TearDown]
        public void TearDown()
        {
            m_Autosaves.PutBack();
            m_Input.TearDown();

            if (m_File != null)
            {
                UseCaseGame.Resolve<ISaveDataService>().TryDeleteSave(m_File);
            }
        }

        [UnityTest]
        public IEnumerator ThenItAloneIsLabelledOne()
        {
            yield return UseCaseGame.Enter(UseCaseField.WINDOWS, 8);

            ISaveDataService saves = UseCaseGame.Resolve<ISaveDataService>();

            saves.TryGetUnusedSaveFileName(out m_File);
            saves.TryCommitSave(m_File);
            saves.WriteAutosave();

            yield return UseCaseGame.OpenMenu(MenuIds.Load, 0);
            yield return Wait.Until(() => UseCaseMenu.Focused() != null, 5f, "the Load menu listed the saves");

            Assert.That(UseCaseAutosaves.ListedSlots, Is.EqualTo(saves.GetListOfSaveFiles().Length), "every save listed, the autosave among them");
            Assert.That(UseCaseAutosaves.ListedAutosaves, Is.EqualTo(1), "one slot says it is an autosave");

            yield return UseCaseGame.CloseMenu(m_Input);
        }
    }
}
