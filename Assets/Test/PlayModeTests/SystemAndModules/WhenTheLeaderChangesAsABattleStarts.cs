using System.Collections;
using NUnit.Framework;
using RPGFramework.Field;
using UnityEngine.TestTools;

namespace Test.PlayModeTests.SystemAndModules
{
    /// <summary>
    /// UseCaseFightAsLeaderChanges, with UseCasePlate, which gives 100 as it is stepped off, moved under the leader: talked to, the
    /// second, who stands beside them, leads, and a battle that gives nothing starts at once.
    /// </summary>
    [PrebuildSetup("Test.PlayModeTests.Editor.UseCaseBundles")]
    internal sealed class WhenTheLeaderChangesAsABattleStarts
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
        public IEnumerator ThenTheTriggerTheOldOneStoodInIsLeft([ValueSource(typeof(UseCaseParties), nameof(UseCaseParties.Fields))] string field)
        {
            yield return UseCaseGame.Enter(field, 14, new AroundTheLeaderFollowerDriver(1.5f, 12f));

            UseCaseMovement.Body(UseCaseParties.PLATE).position = UseCaseParties.SpawnPoint(14);

            yield return Wait.Seconds(0.25f);

            uint money = UseCaseMovement.Money;

            yield return m_Input.Talk();
            yield return Wait.Until(() => UseCaseGame.Scene == UseCaseGame.BATTLE_SCENE, 10f, "the battle started");
            yield return Wait.Until(() => UseCaseGame.Scene == UseCaseGame.FIELD_SCENE && UseCaseField.Loaded() != null && UseCaseGame.TakesInput(), 15f, "the battle was won and the field came back");
            yield return Wait.Seconds(0.5f);

            Assert.That(UseCaseMovement.Money, Is.EqualTo(money + 100), "money, 100 more as the plate comes up");
        }
    }
}
