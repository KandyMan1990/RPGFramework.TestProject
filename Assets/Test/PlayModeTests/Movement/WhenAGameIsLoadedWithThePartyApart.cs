using System.Collections;
using NUnit.Framework;
using RPGFramework.Core.SaveData;
using UnityEngine;
using UnityEngine.TestTools;

namespace Test.PlayModeTests.Movement
{
    /// <summary>
    /// UseCaseParty: the player walking right, so the members stand on the path a gap apart, the game saved from the menu
    /// over the field, where the party's poses are written, then that save loaded.
    /// </summary>
    [PrebuildSetup("Test.PlayModeTests.Editor.UseCaseBundles")]
    internal sealed class WhenAGameIsLoadedWithThePartyApart
    {
        private UseCaseInput m_Input;
        private string       m_File;

        [SetUp]
        public void SetUp()
        {
            m_Input = new UseCaseInput();
            m_File  = null;
        }

        [TearDown]
        public void TearDown()
        {
            m_Input.TearDown();

            if (m_File != null)
            {
                UseCaseGame.Resolve<ISaveDataService>().TryDeleteSave(m_File);
            }
        }

        [UnityTest]
        public IEnumerator ThenEachMemberStandsWhereItStood()
        {
            yield return UseCaseGame.Enter(UseCaseField.PARTY, 0);

            // Walked, as its time was set at a walk: this project runs by default.
            m_Input.Hold(m_Input.Keyboard.leftShiftKey);
            m_Input.Hold(m_Input.Keyboard.dKey);

            yield return Wait.Seconds(1.5f);

            m_Input.Release(m_Input.Keyboard.leftShiftKey);
            m_Input.Release(m_Input.Keyboard.dKey);

            yield return Wait.Seconds(0.5f);

            Vector3 leader = UseCaseMovement.Body("Player0").position;
            Vector3 first  = UseCaseMovement.Body("UseCaseFollower1").position;
            Vector3 second = UseCaseMovement.Body("UseCaseFollower2").position;

            yield return m_Input.Tap(m_Input.Keyboard.qKey);
            yield return Wait.Until(() => UseCaseGame.IsMenuOpen, 5f, "the menu opened over the field");

            ISaveDataService saves = UseCaseGame.Resolve<ISaveDataService>();

            saves.TryGetUnusedSaveFileName(out m_File);
            saves.TryCommitSave(m_File);

            yield return UseCaseGame.CloseMenu(m_Input);
            yield return UseCaseGame.Load(m_File);

            Assert.That(UseCaseField.GroundDistance(first, leader, UseCaseProject.Up), Is.InRange(0.9f, 1.1f), "the first stood a gap behind when the game was saved");
            Assert.That(UseCaseMovement.Apart(UseCaseMovement.Body("Player0"), leader), Is.LessThan(0.05f), "the leader where it stood");
            Assert.That(UseCaseMovement.Apart(UseCaseMovement.Body("UseCaseFollower1"), first), Is.LessThan(0.05f), "the first where it stood, not on the leader");
            Assert.That(UseCaseMovement.Apart(UseCaseMovement.Body("UseCaseFollower2"), second), Is.LessThan(0.05f), "the second where it stood");
        }
    }
}
