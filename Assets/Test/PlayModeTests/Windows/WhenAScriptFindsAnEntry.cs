using System.Collections;
using NUnit.Framework;
using RPGFramework.Localisation;
using UnityEngine.TestTools;

namespace Test.PlayModeTests.Windows
{
    /// <summary>
    /// UseCaseCodex, from spawn point 19 of UseCaseWindows: talked to, `SET_CODEX_STATE` puts OldLetter, a quest, in state
    /// 1, started; then the party menu's Codex, its Quests listed.
    /// </summary>
    [PrebuildSetup("Test.PlayModeTests.Editor.UseCaseBundles")]
    internal sealed class WhenAScriptFindsAnEntry
    {
        private const int    SPAWN   = 19;
        private const byte   SET     = 1;
        private const string STARTED = "Quests/Started";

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
        public IEnumerator ThenItIsListedInItsCategory()
        {
            yield return FindAndList();

            Assert.That(UseCaseMenu.ListedEntries, Is.EqualTo(1), "the quest listed, the category's only entry");

            yield return UseCaseGame.CloseMenu(m_Input);
        }

        [UnityTest]
        public IEnumerator ThenItsStateIsStarted()
        {
            yield return FindAndList();

            string started = UseCaseGame.Resolve<ILocalisationService>().Get(STARTED);

            Assert.That(UseCaseMenu.ShownState(0), Is.EqualTo(started), "the quest's state shown by the name its category gives it");

            yield return UseCaseGame.CloseMenu(m_Input);
        }

        private IEnumerator FindAndList()
        {
            yield return UseCaseGame.Enter(UseCaseField.WINDOWS, SPAWN);
            yield return m_Input.Talk();
            yield return Wait.Until(() => UseCaseGame.ReadByte(UseCaseProject.CODEX_ARRAY, UseCaseProject.CODEX_ELEMENT) == SET, 5f, "the quest started");
            yield return UseCaseMenu.OpenCodex(m_Input, UseCaseProject.CODEX_CATEGORY);
        }
    }
}
