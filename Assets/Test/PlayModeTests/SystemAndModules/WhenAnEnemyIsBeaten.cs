using System.Collections;
using NUnit.Framework;
using UnityEngine.TestTools;

namespace Test.PlayModeTests.SystemAndModules
{
    /// <summary>
    /// UseCaseBattleWon: talked to, a battle of Slimes without fanfare or experience, which the placeholder wins after three
    /// seconds. The bestiary's Slime is beaten, and its page shows what it shows from then.
    /// </summary>
    [PrebuildSetup("Test.PlayModeTests.Editor.UseCaseBundles")]
    internal sealed class WhenAnEnemyIsBeaten
    {
        private const byte BEATEN = 2;

        // The Slime's text and what it says once beaten.
        private const int BEATEN_PARAGRAPHS = 2;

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
        public IEnumerator ThenItsEntryIsBeaten()
        {
            yield return WinBattle();

            Assert.That(State, Is.EqualTo(BEATEN), "the Slime beaten");
        }

        [UnityTest]
        public IEnumerator ThenItsBeatenParagraphShows()
        {
            yield return WinBattle();
            yield return UseCaseMenu.OpenCodex(m_Input, UseCaseProject.BESTIARY);
            yield return UseCaseMenu.FocusEntryRow(UseCaseProject.SLIME_ROW);
            yield return UseCaseMenu.ReadEntry();

            Assert.That(UseCaseMenu.ShownParagraphs, Is.EqualTo(BEATEN_PARAGRAPHS), "the Slime's text and what it says once beaten shown");

            yield return UseCaseGame.CloseMenu(m_Input);
        }

        private IEnumerator WinBattle()
        {
            yield return UseCaseGame.Enter(UseCaseField.SYSTEM, 4);
            yield return m_Input.Talk();

            yield return Wait.Until(() => UseCaseGame.Scene == UseCaseGame.BATTLE_SCENE, 10f, "the battle started");
            yield return Wait.Until(() => UseCaseGame.Scene == UseCaseGame.FIELD_SCENE && UseCaseField.Loaded() != null, 15f, "the battle was won and the field came back");
        }

        private static byte State => UseCaseGame.ReadByte(UseCaseProject.BESTIARY_ARRAY, UseCaseProject.SLIME_ELEMENT);
    }
}
