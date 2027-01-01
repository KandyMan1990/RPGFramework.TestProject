using System.Collections;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

namespace Test.PlayModeTests.SystemAndModules
{
    /// <summary>
    /// UseCaseRejoinParties: talked to, the third's party is played and then the first again, and `REJOIN_PARTIES`.
    /// </summary>
    [PrebuildSetup("Test.PlayModeTests.Editor.UseCaseBundles")]
    internal sealed class WhenThePartiesJoinAgain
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
        public IEnumerator ThenTheFirstPartyIsBackInItsOrder()
        {
            yield return UseCaseGame.Enter(UseCaseParties.FIELD, 3);

            Vector3 stood = UseCaseParties.First.position;

            UseCaseGame.WriteBool("PartySwitchEnabled", true);

            yield return m_Input.Talk();

            yield return Wait.Until(() => UseCaseParties.Found == UseCaseParty.First, 5f, "the leader leads again");

            Assert.That(UseCaseParty.SlotOf(UseCaseParty.Second), Is.EqualTo(1), "the second's slot");
            Assert.That(UseCaseParties.PartyOf(UseCaseParties.ThirdCharacter), Is.EqualTo(-1), "the third's party");
            Assert.That(UseCaseParties.IsSwitchEnabled, Is.False, "the player's switch");
            Assert.That(UseCaseMovement.Apart(UseCaseParties.First, stood), Is.LessThan(0.1f), "how far the leader is from where they stood");
            Assert.That(UseCaseMovement.IsShown(UseCaseParties.First), Is.True, "the leader is seen");
            Assert.That(UseCaseMovement.IsShown(UseCaseParties.Third), Is.False, "the third is seen");
        }
    }
}
