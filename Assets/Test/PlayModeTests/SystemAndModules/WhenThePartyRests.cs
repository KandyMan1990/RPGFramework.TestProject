using System.Collections;
using NUnit.Framework;
using UnityEngine.TestTools;

namespace Test.PlayModeTests.SystemAndModules
{
    /// <summary>
    /// UseCaseStatuses: talked to, the leader at 50 HP and poisoned, the second member knocked out; talked to again,
    /// `REST Everyone`.
    /// </summary>
    [PrebuildSetup("Test.PlayModeTests.Editor.UseCaseBundles")]
    internal sealed class WhenThePartyRests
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
        public IEnumerator ThenEveryoneIsAtFullHp()
        {
            yield return Rest();

            Assert.That(UseCaseItems.Hp(UseCaseItems.LEADER), Is.EqualTo(UseCaseItems.FULL), "the leader's HP at its maximum");
        }

        [UnityTest]
        public IEnumerator ThenTheKnockedOutRise()
        {
            yield return Rest();

            Assert.That(UseCaseItems.Hp(UseCaseItems.KNOCKED_OUT), Is.EqualTo(UseCaseItems.FULL), "the second member up again, their HP at its maximum");
        }

        [UnityTest]
        public IEnumerator ThenNobodyHasAStatus()
        {
            yield return Rest();

            Assert.That(UseCaseStatuses.HasAnyoneAStatus, Is.False, "everyone cured");
        }

        private IEnumerator Rest()
        {
            yield return UseCaseStatuses.Enter(m_Input);

            Assert.That(UseCaseItems.Hp(UseCaseItems.LEADER), Is.EqualTo(UseCaseStatuses.HURT), "the leader hurt first");
            Assert.That(UseCaseItems.Hp(UseCaseItems.KNOCKED_OUT), Is.Zero, "the second member knocked out first");

            yield return m_Input.Talk();
            yield return Wait.Until(() => !UseCaseStatuses.IsLeaderPoisoned, 5f, "the party rested");
        }
    }
}
