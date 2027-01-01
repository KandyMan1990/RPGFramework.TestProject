using System.Collections;
using NUnit.Framework;
using UnityEngine.TestTools;

namespace Test.PlayModeTests.SystemAndModules
{
    /// <summary>
    /// UseCaseSpring: talked to, the leader brought to 50 HP and the second member knocked out, then `ADD_HP Party 0 25 false`;
    /// again, `ADD_HP Party 0 25 true`.
    /// </summary>
    [PrebuildSetup("Test.PlayModeTests.Editor.UseCaseBundles")]
    internal sealed class WhenASpringHealsTheParty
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
        public IEnumerator ThenTheStandingHaveAQuarterMore()
        {
            yield return Drink();

            Assert.That(UseCaseItems.Hp(UseCaseItems.LEADER), Is.EqualTo(75));
        }

        [UnityTest]
        public IEnumerator ThenTheKnockedOutArePassedOver()
        {
            yield return Drink();

            Assert.That(UseCaseItems.Hp(UseCaseItems.KNOCKED_OUT), Is.Zero);
        }

        [UnityTest]
        public IEnumerator ThenOneThatMayStandsThemUp()
        {
            yield return Drink();
            yield return UseCaseMembers.Talk(m_Input, () => UseCaseItems.Hp(UseCaseItems.KNOCKED_OUT) == 25, "the second member stood up on a quarter of their maximum");

            Assert.That(UseCaseItems.Hp(UseCaseItems.LEADER), Is.EqualTo(UseCaseItems.FULL), "the leader's HP at its maximum");
        }

        private IEnumerator Drink()
        {
            yield return UseCaseGame.Enter(UseCaseField.PARTY, UseCaseMembers.SPRING);
            yield return UseCaseMembers.Talk(m_Input, () => UseCaseItems.Hp(UseCaseItems.LEADER) == 75, "the leader healed");
        }
    }
}
