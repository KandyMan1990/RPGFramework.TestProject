using System.Collections;
using NUnit.Framework;
using UnityEngine.TestTools;

namespace Test.PlayModeTests.SystemAndModules
{
    /// <summary>
    /// UseCaseQuestReward: talked to, `ADD_EXPERIENCE Party 100`, what level 2 takes, then `GET_LEVEL Party`.
    /// </summary>
    [PrebuildSetup("Test.PlayModeTests.Editor.UseCaseBundles")]
    internal sealed class WhenAQuestGivesExperience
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
        public IEnumerator ThenEachOfThemHasAllOfIt()
        {
            yield return Finish();

            for (int record = 0; record < UseCaseMembers.PARTY; record++)
            {
                Assert.That(UseCaseSpoils.Experience(record), Is.EqualTo(100), $"record {record}'s experience");
            }
        }

        [UnityTest]
        public IEnumerator ThenEachOfThemGainsTheLevel()
        {
            yield return Finish();

            for (int record = 0; record < UseCaseMembers.PARTY; record++)
            {
                Assert.That(UseCaseSpoils.Level(record), Is.EqualTo(2), $"record {record}'s level");
            }
        }

        [UnityTest]
        public IEnumerator ThenTheLeadersAttackCountsIt()
        {
            yield return UseCaseGame.Enter(UseCaseField.PARTY, UseCaseMembers.QUEST);

            int before = UseCaseEquipment.Attack();

            yield return Talk();

            Assert.That(UseCaseEquipment.Attack(), Is.EqualTo(before + 1));
        }

        [UnityTest]
        public IEnumerator ThenTheScriptReadsTheirLevel()
        {
            yield return Finish();

            Assert.That(UseCaseGame.ReadUshort(UseCaseProject.ITEM_COUNT), Is.EqualTo(2));
        }

        private IEnumerator Finish()
        {
            yield return UseCaseGame.Enter(UseCaseField.PARTY, UseCaseMembers.QUEST);
            yield return Talk();
        }

        private IEnumerator Talk()
        {
            return UseCaseMembers.Talk(m_Input, () => UseCaseSpoils.Level(UseCaseItems.LEADER) > 1, "the leader's level rose");
        }
    }
}
