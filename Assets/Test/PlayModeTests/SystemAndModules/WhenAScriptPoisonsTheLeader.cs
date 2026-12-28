using System.Collections;
using NUnit.Framework;
using UnityEngine.TestTools;

namespace Test.PlayModeTests.SystemAndModules
{
    /// <summary>
    /// UseCaseStatuses: talked to, `SET_CHARACTER_STATUS` the leader `Poison true`, then `GET_CHARACTER_STATUS` for the same.
    /// </summary>
    [PrebuildSetup("Test.PlayModeTests.Editor.UseCaseBundles")]
    internal sealed class WhenAScriptPoisonsTheLeader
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
        public IEnumerator ThenTheyHaveIt()
        {
            yield return UseCaseStatuses.Enter(m_Input);

            Assert.That(UseCaseStatuses.IsLeaderPoisoned, Is.True, "the leader poisoned");
        }

        [UnityTest]
        public IEnumerator ThenAskingAnswersYes()
        {
            yield return UseCaseStatuses.Enter(m_Input);

            Assert.That(UseCaseStatuses.Answer, Is.True, "whether the leader is poisoned kept as true");
        }
    }
}
