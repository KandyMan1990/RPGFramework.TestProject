using System.Collections;
using NUnit.Framework;
using RPGFramework.Core.Store;
using UnityEngine.TestTools;

namespace Test.PlayModeTests.SystemAndModules
{
    /// <summary>
    /// UseCaseParty's party of three, its first named as the leader and then moved behind the second on the party menu.
    /// </summary>
    [PrebuildSetup("Test.PlayModeTests.Editor.UseCaseBundles")]
    internal sealed class WhenTheOrderChangesUnderANamedLeader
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
        public IEnumerator ThenTheyAreStillPlayed()
        {
            yield return UseCaseGame.Enter(UseCaseField.PARTY, 0);

            UseCaseGame.Resolve<IPartyStore>().SetLeader(UseCaseParty.First);

            yield return UseCaseOrder.Open(m_Input);
            yield return UseCaseOrder.Pick(0);
            yield return UseCaseOrder.ChangeWith(0, 1);
            yield return UseCaseGame.CloseMenu(m_Input);
            yield return Wait.Until(UseCaseGame.TakesInput, 5f, "the field took the player's input");
            yield return Wait.Seconds(0.5f);

            Assert.That(UseCaseParty.SlotOf(UseCaseParty.First), Is.EqualTo(1), "the first's place");

            yield return UseCaseOrder.WalkAhead(m_Input, "Player0", "UseCaseFollower1");
        }
    }
}
