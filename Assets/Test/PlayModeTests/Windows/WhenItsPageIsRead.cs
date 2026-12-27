using System.Collections;
using NUnit.Framework;
using UnityEngine.TestTools;

namespace Test.PlayModeTests.Windows
{
    /// <summary>
    /// UseCaseCodex, from spawn point 19 of UseCaseWindows: talked to, `SET_CODEX_STATE` puts an entry of the codex in state 1,
    /// the only one of its category known; its page is read, and Cancel goes back to the list.
    /// </summary>
    [PrebuildSetup("Test.PlayModeTests.Editor.UseCaseBundles")]
    internal sealed class WhenItsPageIsRead
    {
        private const int  SPAWN = 19;
        private const byte SET   = 1;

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
        public IEnumerator ThenNeitherItsRowNorItsCategoryIsMarked()
        {
            yield return UseCaseGame.Enter(UseCaseField.WINDOWS, SPAWN);
            yield return m_Input.Talk();
            yield return Wait.Until(() => UseCaseGame.ReadByte(UseCaseProject.CODEX_ARRAY, UseCaseProject.CODEX_ELEMENT) == SET, 5f, "the entry found");
            yield return UseCaseMenu.OpenCodex(m_Input, UseCaseProject.CODEX_CATEGORY);
            yield return UseCaseMenu.ReadEntry();
            yield return UseCaseMenu.TapUntil(m_Input, m_Input.Keyboard.escapeKey, () => UseCaseMenu.FocusedEntryRow == 0, "the cursor back on the entry's row");

            Assert.That(UseCaseMenu.IsRowUnread(0), Is.False, "the row of the entry read no longer marked");
            Assert.That(UseCaseMenu.IsCategoryUnread(UseCaseProject.CODEX_CATEGORY), Is.False, "nor its category, everything in it read");

            yield return UseCaseGame.CloseMenu(m_Input);
        }
    }
}
