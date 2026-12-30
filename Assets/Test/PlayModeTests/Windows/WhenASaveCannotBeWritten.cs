using System.Collections;
using NUnit.Framework;
using RPGFramework.Core.SaveData;
using RPGFramework.Menu.SharedTypes.Constants;
using UnityEngine.TestTools;
using UnityEngine.UIElements;

namespace Test.PlayModeTests.Windows
{
    /// <summary>New Save chosen on the Save menu, the disk refusing the file.</summary>
    [PrebuildSetup("Test.PlayModeTests.Editor.UseCaseBundles")]
    internal sealed class WhenASaveCannotBeWritten
    {
        private const string QUESTION = "TryAgainQuestionLabel";
        private const string NEW_SAVE = "NewSaveBtn";
        private const string YES      = "YesBtn";
        private const string NO       = "NoBtn";

        private UseCaseInput          m_Input;
        private UseCaseFolderInTheWay m_InTheWay;
        private string                m_File;

        [SetUp]
        public void SetUp()
        {
            m_Input    = new UseCaseInput();
            m_InTheWay = null;
            m_File     = null;
        }

        [TearDown]
        public void TearDown()
        {
            m_InTheWay?.Clear();
            m_Input.TearDown();

            if (m_File != null)
            {
                UseCaseGame.Resolve<ISaveDataService>().TryDeleteSave(m_File);
            }
        }

        [UnityTest]
        public IEnumerator ThenItAsksAgainAndCancelGoesBackToNewSave()
        {
            yield return ChooseNewSave();

            UseCaseFolderInTheWay.ExpectAWriteRefused();

            yield return UseCaseMenu.MoveUntil(NavigationMoveEvent.Direction.Left, () => UseCaseMenu.FocusedName == YES, "the cursor reached Yes");
            yield return UseCaseMenu.SubmitUntil(() => UseCaseMenu.FocusedName == NO, "it was asked again, the cursor on No");

            Assert.That(UseCaseUI.IsDisplayed(UseCaseUI.Find(QUESTION)), Is.True, "the same question");

            yield return UseCaseMenu.TapUntil(m_Input, m_Input.Keyboard.escapeKey, () => UseCaseMenu.FocusedName == NEW_SAVE, "the cursor went back to New Save");

            Assert.That(UseCaseUI.IsDisplayed(UseCaseUI.Find(QUESTION)), Is.False, "the question closed");
            Assert.That(UseCaseGame.Resolve<ISaveDataService>().GetCurrentSaveFileName(), Is.Null, "no save became the current one");

            yield return UseCaseGame.CloseMenu(m_Input);
        }

        [UnityTest]
        public IEnumerator ThenYesSavesOnceTheDiskTakesIt()
        {
            yield return ChooseNewSave();

            m_InTheWay.Clear();

            yield return UseCaseMenu.MoveUntil(NavigationMoveEvent.Direction.Left, () => UseCaseMenu.FocusedName == YES, "the cursor reached Yes");
            yield return UseCaseMenu.SubmitUntil(() => UseCaseGame.Resolve<ISaveDataService>().GetCurrentSaveFileName() == m_File, "it was saved");

            Assert.That(UseCaseGame.Resolve<ISaveDataService>().ReadPreview(m_File).CanLoad, Is.True, "it can be loaded");
            Assert.That(UseCaseUI.IsDisplayed(UseCaseUI.Find(QUESTION)), Is.False, "the question closed");

            yield return UseCaseGame.CloseMenu(m_Input);
        }

        private IEnumerator ChooseNewSave()
        {
            yield return UseCaseGame.Enter(UseCaseField.WINDOWS, 8);

            Assert.That(UseCaseGame.Resolve<ISaveDataService>().TryGetUnusedSaveFileName(out m_File), Is.True, "a slot is free");

            m_InTheWay = UseCaseFolderInTheWay.OfWriting(m_File);

            UseCaseFolderInTheWay.ExpectAWriteRefused();

            yield return UseCaseGame.OpenMenu(MenuIds.Save, 0);
            yield return Wait.Until(() => UseCaseMenu.FocusedName == NEW_SAVE, 5f, "the cursor is on New Save");
            yield return UseCaseMenu.SubmitUntil(() => UseCaseMenu.FocusedName == NO, "it asked whether to try again, the cursor on No");

            Assert.That(UseCaseUI.IsDisplayed(UseCaseUI.Find(QUESTION)), Is.True, "the question asked");
        }
    }
}
