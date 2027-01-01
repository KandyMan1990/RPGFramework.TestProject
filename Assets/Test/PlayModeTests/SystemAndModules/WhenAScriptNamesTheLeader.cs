using System.Collections;
using NUnit.Framework;
using UnityEngine.TestTools;

namespace Test.PlayModeTests.SystemAndModules
{
    /// <summary>
    /// UseCaseLeader: talked to, `SET_LEADER` the second member, then `GET_PARTY_SLOT` of them; talked to again, `SET_LEADER` with
    /// nobody, and the same.
    /// </summary>
    [PrebuildSetup("Test.PlayModeTests.Editor.UseCaseBundles")]
    internal sealed class WhenAScriptNamesTheLeader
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

        private const int SPAWN = 14;

        [UnityTest]
        public IEnumerator ThenTheyArePlayed()
        {
            yield return Name();
            yield return UseCaseOrder.WalkAhead(m_Input, "UseCaseFollower1", "Player0");
        }

        [UnityTest]
        public IEnumerator ThenThePartysOrderIsAsItWas()
        {
            yield return Name();

            Assert.That(UseCaseParty.SlotOf(UseCaseParty.First), Is.EqualTo(0), "the first's place");
            Assert.That(UseCaseParty.SlotOf(UseCaseParty.Second), Is.EqualTo(1), "the second's place");
        }

        [UnityTest]
        public IEnumerator ThenAScriptCountsThemAsTheLeader()
        {
            yield return Name();

            Assert.That(UseCaseGame.ReadByte(UseCaseProject.PARTY_SLOT), Is.Zero);
        }

        [UnityTest]
        public IEnumerator ThenNamingNobodyLeavesItToTheFirst()
        {
            yield return Name();
            yield return m_Input.Talk();
            yield return Wait.Until(() => UseCaseGame.ReadByte(UseCaseProject.PARTY_SLOT) == 1, 5f, "the second counted after the leader");
            yield return Wait.Seconds(0.5f);
            yield return UseCaseOrder.WalkAhead(m_Input, "Player0", "UseCaseFollower1");
        }

        private IEnumerator Name()
        {
            yield return UseCaseGame.Enter(UseCaseField.PARTY, SPAWN);
            yield return m_Input.Talk();
            yield return Wait.Until(() => UseCaseGame.ReadUlong("Leader") == UseCaseParty.Second, 5f, "the second named as the leader");
            yield return Wait.Seconds(0.5f);
        }
    }
}
