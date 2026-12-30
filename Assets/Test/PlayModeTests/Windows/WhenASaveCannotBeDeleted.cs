using System.Collections;
using NUnit.Framework;
using RPGFramework.Core.SaveData;
using RPGFramework.Menu.SharedTypes.Constants;
using UnityEngine.TestTools;
using UnityEngine.UIElements;

namespace Test.PlayModeTests.Windows
{
    /// <summary>A save of the test's own deleted on the Save menu, the disk refusing to.</summary>
    [PrebuildSetup("Test.PlayModeTests.Editor.UseCaseBundles")]
    internal sealed class WhenASaveCannotBeDeleted
    {
        private const string DELETE_QUESTION = "DeleteQuestionLabel";
        private const string QUESTION        = "DeleteTryAgainQuestionLabel";
        private const string YES             = "YesBtn";
        private const string NO              = "NoBtn";

        private UseCaseInput          m_Input;
        private UseCaseFolderInTheWay m_InTheWay;
        private string                m_File;
        private VisualElement         m_Slot;

        [SetUp]
        public void SetUp()
        {
            m_Input    = new UseCaseInput();
            m_InTheWay = null;
            m_File     = null;
            m_Slot     = null;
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
        public IEnumerator ThenItAsksAgainAndCancelGoesBackToTheSlot()
        {
            yield return Delete();

            yield return UseCaseMenu.TapUntil(m_Input, m_Input.Keyboard.escapeKey, () => !UseCaseUI.IsDisplayed(UseCaseUI.Find(QUESTION)), "the question closed");

            Assert.That(UseCaseMenu.Focused(), Is.SameAs(m_Slot), "the cursor went back to the slot");

            yield return UseCaseGame.CloseMenu(m_Input);
        }

        [UnityTest]
        public IEnumerator ThenYesDeletesItOnceTheDiskAllowsIt()
        {
            yield return Delete();

            int listed = UseCaseAutosaves.ListedSlots;

            m_InTheWay.Clear();

            yield return UseCaseMenu.MoveUntil(NavigationMoveEvent.Direction.Left, () => UseCaseMenu.FocusedName == YES, "the cursor reached Yes");
            yield return UseCaseMenu.SubmitUntil(() => UseCaseAutosaves.ListedSlots == listed - 1, "its slot went");

            Assert.That(UseCaseUI.IsDisplayed(UseCaseUI.Find(QUESTION)), Is.False, "the question closed");

            yield return UseCaseGame.CloseMenu(m_Input);
        }

        private IEnumerator Delete()
        {
            yield return UseCaseGame.Enter(UseCaseField.WINDOWS, 8);

            ISaveDataService saves = UseCaseGame.Resolve<ISaveDataService>();

            Assert.That(saves.TryGetUnusedSaveFileName(out m_File), Is.True, "a slot is free");
            Assert.That(saves.TryCommitSave(m_File), Is.True, "the test's own save written");

            // The current save's slot has the cursor as the menu opens.
            yield return UseCaseGame.OpenMenu(MenuIds.Save, 0);
            yield return Wait.Until(() => UseCaseMenu.Focused() != null, 5f, "the save menu listed the saves");

            m_Slot = UseCaseMenu.Focused();

            yield return UseCaseMenu.TapUntil(m_Input, m_Input.Keyboard.qKey, () => UseCaseUI.IsDisplayed(UseCaseUI.Find(DELETE_QUESTION)), "it asked whether to delete it");
            yield return UseCaseMenu.MoveUntil(NavigationMoveEvent.Direction.Left, () => UseCaseMenu.FocusedName == YES, "the cursor reached Yes");

            m_InTheWay = UseCaseFolderInTheWay.OfDeleting(m_File);

            UseCaseFolderInTheWay.ExpectADeleteRefused();

            yield return UseCaseMenu.SubmitUntil(() => UseCaseMenu.FocusedName == NO, "it asked whether to try again, the cursor on No");

            Assert.That(UseCaseUI.IsDisplayed(UseCaseUI.Find(QUESTION)), Is.True, "the question asked");
        }
    }
}
