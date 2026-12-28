using System.Collections;
using NUnit.Framework;
using RPGFramework.Core.Store;
using UnityEngine.TestTools;

namespace Test.PlayModeTests.SystemAndModules
{
    /// <summary>
    /// UseCaseBattleSpoils: the second member at no HP as the battle is won.
    /// </summary>
    [PrebuildSetup("Test.PlayModeTests.Editor.UseCaseBundles")]
    internal sealed class WhenAMemberIsKnockedOut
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
        public IEnumerator ThenTheyGainNone()
        {
            yield return WinWithoutThem();

            uint before = UseCaseSpoils.Experience(UseCaseSpoils.SECOND);

            yield return UseCaseSpoils.Leave();

            Assert.That(UseCaseSpoils.Experience(UseCaseSpoils.SECOND), Is.EqualTo(before), "the second member's experience as it was");
            Assert.That(UseCaseSpoils.Experience(UseCaseItems.LEADER), Is.EqualTo(UseCaseSpoils.AFTER), "the leader's all given");
        }

        [UnityTest]
        public IEnumerator ThenThePageSaysSo()
        {
            yield return WinWithoutThem();

            bool second = UseCaseSpoils.Says(UseCaseSpoils.SECOND, UseCaseSpoils.NONE_WON);
            bool leader = UseCaseSpoils.Says(UseCaseItems.LEADER, UseCaseSpoils.NONE_WON);

            yield return UseCaseSpoils.Leave();

            Assert.That(second, Is.True, "No experience beside the second member");
            Assert.That(leader, Is.False, "and not beside the leader");
        }

        private IEnumerator WinWithoutThem()
        {
            yield return UseCaseSpoils.StartBattle(m_Input, UseCaseSpoils.SPOILS);

            UseCaseGame.Resolve<IHitPointStore>().SetHitPoints(UseCaseSpoils.SECOND, 0);

            yield return UseCaseSpoils.WaitForScreens();
        }
    }
}
