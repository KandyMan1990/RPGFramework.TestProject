using System.Collections;
using NUnit.Framework;
using RPGFramework.Core.SaveData;
using UnityEngine;
using UnityEngine.TestTools;

namespace Test.PlayModeTests.SystemAndModules
{
    /// <summary>
    /// UseCasePlaceParty: the third's party waits to the right, the player walks up to it, and the game is saved from the menu over
    /// the field and loaded.
    /// </summary>
    [PrebuildSetup("Test.PlayModeTests.Editor.UseCaseBundles")]
    internal sealed class WhenAGameIsLoadedWithAPartyWaiting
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
        public IEnumerator ThenBothStandWhereTheyStood([ValueSource(typeof(UseCaseParties), nameof(UseCaseParties.Fields))] string field)
        {
            yield return UseCaseGame.Enter(field, 7);
            yield return m_Input.Talk();

            yield return Wait.Until(() => UseCaseMovement.IsShown(UseCaseParties.Third), 5f, "the third is seen");

            m_Input.Hold(m_Input.Keyboard.dKey);

            yield return Wait.Seconds(2f);

            m_Input.Release(m_Input.Keyboard.dKey);

            yield return Wait.Seconds(0.5f);

            Vector3 leader = UseCaseParties.First.position;

            yield return m_Input.Tap(m_Input.Keyboard.qKey);
            yield return Wait.Until(() => UseCaseGame.IsMenuOpen, 5f, "the menu opened over the field");

            ISaveDataService saves = UseCaseGame.Resolve<ISaveDataService>();

            saves.TryGetUnusedSaveFileName(out m_File);
            saves.TryCommitSave(m_File);

            yield return UseCaseGame.CloseMenu(m_Input);
            yield return UseCaseGame.Load(m_File);

            Assert.That(UseCaseMovement.Apart(UseCaseParties.First, leader), Is.LessThan(0.05f), "how far the leader is from where they stood");
            Assert.That(UseCaseMovement.IsShown(UseCaseParties.Third), Is.True, "the third is seen waiting");
            Assert.That(UseCaseMovement.Apart(UseCaseParties.Third, UseCaseParties.SpawnPoint(8)), Is.LessThan(0.05f), "how far the third is from where they waited");

            yield return m_Input.Talk();
            yield return UseCaseParties.WaitForTheThird();
        }
    }
}
