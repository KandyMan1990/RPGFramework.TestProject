using System.Collections;
using NUnit.Framework;
using UnityEngine.TestTools;

namespace Test.PlayModeTests.Windows
{
    /// <summary>
    /// UseCaseStatuses: talked to, the leader poisoned; the party menu is opened over the field.
    /// </summary>
    [PrebuildSetup("Test.PlayModeTests.Editor.UseCaseBundles")]
    internal sealed class WhenThePartyMenuShowsAPoisonedMember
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
        public IEnumerator ThenTheirIconIsShown()
        {
            yield return OpenPartyMenu();

            Assert.That(UseCaseStatuses.ShownStatuses(UseCaseStatuses.LeaderInThePartyMenu), Is.EqualTo(1), "the leader's poison shown and nothing else");

            yield return UseCaseGame.CloseMenu(m_Input);
        }

        [UnityTest]
        public IEnumerator ThenTheyAreColoured()
        {
            yield return OpenPartyMenu();

            Assert.That(UseCaseStatuses.IsMarked(UseCaseStatuses.LeaderInThePartyMenu), Is.True, "the leader classed as having a status");

            yield return UseCaseGame.CloseMenu(m_Input);
        }

        private IEnumerator OpenPartyMenu()
        {
            yield return UseCaseStatuses.Enter(m_Input);
            yield return UseCaseMenu.OpenPartyMenu(m_Input);
        }
    }
}
