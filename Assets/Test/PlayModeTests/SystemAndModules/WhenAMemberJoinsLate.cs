using System.Collections;
using NUnit.Framework;
using RPGFramework.Core.Memory;
using UnityEngine.TestTools;

namespace Test.PlayModeTests.SystemAndModules
{
    /// <summary>
    /// UseCaseLateJoiner: `ADD_EXPERIENCE Everyone 300` and `GET_LEVEL Everyone`, then a character who never had,
    /// joins, 50 HP down, with `RAISE_LEVEL` to that level and `REST`.
    /// </summary>
    [PrebuildSetup("Test.PlayModeTests.Editor.UseCaseBundles")]
    internal sealed class WhenAMemberJoinsLate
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
        public IEnumerator ThenTheScriptReadTheAverageLevel()
        {
            yield return Meet();

            Assert.That(UseCaseGame.ReadUshort(UseCaseProject.ITEM_COUNT), Is.EqualTo(UseCaseMembers.PARTYS_LEVEL));
        }

        [UnityTest]
        public IEnumerator ThenTheyAreAtThatLevel()
        {
            yield return Meet();

            Assert.That(UseCaseSpoils.Level(UseCaseMembers.LateRecord), Is.EqualTo(UseCaseMembers.PARTYS_LEVEL));
        }

        [UnityTest]
        public IEnumerator ThenTheyAreRested()
        {
            yield return Meet();

            Assert.That(UseCaseItems.Hp(UseCaseMembers.LateRecord), Is.EqualTo(UseCaseItems.FULL));
        }

        [UnityTest]
        public IEnumerator ThenTheirAttackCountsEveryLevel()
        {
            yield return Meet();

            Assert.That(UseCaseGame.ReadUshort(CoreVariables.ROSTER, UseCaseMembers.LateRecord, UseCaseEquipment.ATTACK_FIELD), Is.EqualTo(UseCaseMembers.PARTYS_LEVEL), "a member with nothing on has their level's Attack");
        }

        private IEnumerator Meet()
        {
            yield return UseCaseGame.Enter(UseCaseField.PARTY, UseCaseMembers.LATE);
            yield return Join();
        }

        private IEnumerator Join()
        {
            return UseCaseMembers.Talk(m_Input, () => UseCaseMembers.HasLateJoined && UseCaseSpoils.Level(UseCaseMembers.LateRecord) > 1, "they joined and their level rose");
        }
    }
}
