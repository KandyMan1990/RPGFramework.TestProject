using System.Collections;
using NUnit.Framework;
using UnityEngine.TestTools;

namespace Test.PlayModeTests.SystemAndModules
{
    /// <summary>
    /// UseCaseStatuses: talked to, the leader poisoned; in the Item menu one of the two Antidotes a new game holds is chosen and
    /// used on them.
    /// </summary>
    [PrebuildSetup("Test.PlayModeTests.Editor.UseCaseBundles")]
    internal sealed class WhenAPoisonedMemberTakesAnAntidote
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
        public IEnumerator ThenThePoisonIsGone()
        {
            yield return UseAntidote();

            Assert.That(UseCaseStatuses.IsLeaderPoisoned, Is.False, "the leader cured");
        }

        [UnityTest]
        public IEnumerator ThenOneIsTakenAway()
        {
            yield return UseAntidote();

            Assert.That(UseCaseItems.Count(UseCaseStatuses.ANTIDOTE), Is.EqualTo(1), "one of the two Antidotes taken away");
        }

        [UnityTest]
        public IEnumerator ThenTheMenuShowsThemWell()
        {
            yield return UseAntidote();

            Assert.That(UseCaseStatuses.ShownStatuses(UseCaseStatuses.LeaderInTheItemMenu), Is.Zero, "no status shown for the leader");
            Assert.That(UseCaseStatuses.IsMarked(UseCaseStatuses.LeaderInTheItemMenu), Is.False, "the leader no longer classed as having one");
        }

        private IEnumerator UseAntidote()
        {
            yield return UseCaseStatuses.Enter(m_Input);
            yield return UseCaseStatuses.ChooseAntidote(m_Input);

            Assert.That(UseCaseStatuses.ShownStatuses(UseCaseStatuses.LeaderInTheItemMenu), Is.EqualTo(1), "the leader shown poisoned first");

            UseCaseMenu.Submit();

            yield return Wait.Until(() => UseCaseItems.Count(UseCaseStatuses.ANTIDOTE) == 1, 5f, "the Antidote used");
            yield return Wait.Seconds(0.1f);
        }
    }
}
