using System.Collections;
using NUnit.Framework;
using UnityEngine.TestTools;

namespace Test.PlayModeTests.SystemAndModules
{
    /// <summary>
    /// UseCaseFightWhileWaiting: the third's party is placed away from the player, and a battle fought and won.
    /// </summary>
    [PrebuildSetup("Test.PlayModeTests.Editor.UseCaseBundles")]
    internal sealed class WhenABattleIsFoughtWithAPartyWaiting
    {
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
        public IEnumerator ThenItIsStillWaitingAfterwards([ValueSource(typeof(UseCaseParties), nameof(UseCaseParties.Fields))] string field)
        {
            yield return UseCaseGame.Enter(field, 11);

            uint money = UseCaseMovement.Money;

            yield return m_Input.Talk();
            yield return Wait.Until(() => UseCaseGame.Scene == UseCaseGame.BATTLE_SCENE, 10f, "the battle started");
            yield return Wait.Until(() => UseCaseGame.Scene == UseCaseGame.FIELD_SCENE && UseCaseField.Loaded() != null, 15f, "the battle was won and the field came back");
            yield return Wait.Until(() => UseCaseMovement.Money == money + 1, 5f, "the script went on");

            Assert.That(UseCaseMovement.IsShown(UseCaseParties.Third), Is.True, "the third is seen");
            Assert.That(UseCaseMovement.Apart(UseCaseParties.Third, UseCaseParties.SpawnPoint(6)), Is.LessThan(0.05f), "how far the third is from where they waited");
            Assert.That(UseCaseMovement.Apart(UseCaseParties.First, UseCaseParties.SpawnPoint(11)), Is.LessThan(0.05f), "how far the leader is from where they fought");
        }
    }
}
