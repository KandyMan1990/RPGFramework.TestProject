using System.Collections;
using NUnit.Framework;
using UnityEngine.TestTools;

namespace Test.PlayModeTests.Windows
{
    /// <summary>
    /// UseCaseCodex, from spawn point 19 of UseCaseWindows: talked to, `SET_CODEX_STATE` puts an entry of the codex in state 1,
    /// the only one of its category known, and the category is listed.
    /// </summary>
    [PrebuildSetup("Test.PlayModeTests.Editor.UseCaseBundles")]
    internal sealed class WhenAnEntryIsNotYetRead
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
        public IEnumerator ThenItsRowIsMarked()
        {
            yield return FindAndList();

            Assert.That(UseCaseMenu.IsRowUnread(0), Is.True, "the row of the entry just found marked");

            yield return UseCaseGame.CloseMenu(m_Input);
        }

        [UnityTest]
        public IEnumerator ThenItsCategoryIsMarked()
        {
            yield return FindAndList();

            Assert.That(UseCaseMenu.IsCategoryUnread(UseCaseProject.CODEX_CATEGORY), Is.True, "the category holding it marked");

            yield return UseCaseGame.CloseMenu(m_Input);
        }

        private IEnumerator FindAndList()
        {
            yield return UseCaseGame.Enter(UseCaseField.WINDOWS, SPAWN);
            yield return m_Input.Talk();
            yield return Wait.Until(() => UseCaseGame.ReadByte(UseCaseProject.CODEX_ARRAY, UseCaseProject.CODEX_ELEMENT) == SET, 5f, "the entry found");
            yield return UseCaseMenu.OpenCodex(m_Input, UseCaseProject.CODEX_CATEGORY);
        }
    }
}
