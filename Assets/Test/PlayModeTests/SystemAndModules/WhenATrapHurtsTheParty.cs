using System.Collections;
using NUnit.Framework;
using UnityEngine.TestTools;

namespace Test.PlayModeTests.SystemAndModules
{
    /// <summary>
    /// UseCaseTrap: talked to at full health, `ADD_HP Party -50 0 false`; again, `ADD_HP Party 0 -100 false`; again, on their
    /// last, `ADD_HP Party -50 0 true`. Each time `GET_HP Party false`.
    /// </summary>
    [PrebuildSetup("Test.PlayModeTests.Editor.UseCaseBundles")]
    internal sealed class WhenATrapHurtsTheParty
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
        public IEnumerator ThenEachOfThemLosesTheAmount()
        {
            yield return Enter();
            yield return Hurt(50);

            Assert.That(UseCaseGame.ReadInt(UseCaseProject.COUNTDOWN_LEFT), Is.EqualTo(150), "what the three have left, counted together");
        }

        [UnityTest]
        public IEnumerator ThenAllOfTheirMaximumLeavesThemAtOne()
        {
            yield return Enter();
            yield return Hurt(50);
            yield return Hurt(1);

            Assert.That(UseCaseGame.ReadInt(UseCaseProject.COUNTDOWN_LEFT), Is.EqualTo(3));
        }

        [UnityTest]
        public IEnumerator ThenOneThatMayKnocksThemAllOut()
        {
            yield return Enter();
            yield return Hurt(50);
            yield return Hurt(1);
            yield return Hurt(0);

            Assert.That(UseCaseGame.ReadInt(UseCaseProject.COUNTDOWN_LEFT), Is.Zero, "the script reads that no one stands");
        }

        private static IEnumerator Enter()
        {
            yield return UseCaseGame.Enter(UseCaseField.PARTY, UseCaseMembers.TRAP);

            Assert.That(UseCaseMembers.AllHave(UseCaseItems.FULL), Is.True, "a new game's party at full health");
        }

        private IEnumerator Hurt(uint left)
        {
            return UseCaseMembers.Talk(m_Input, () => UseCaseMembers.AllHave(left), $"the trap left each of them {left} HP");
        }
    }
}
