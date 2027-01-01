using System.Collections;
using NUnit.Framework;
using UnityEngine.TestTools;

namespace Test.PlayModeTests.SystemAndModules
{
    /// <summary>
    /// UseCaseFormParty: talked to, `FORM_PARTY 1` with the third member, then `GET_CHARACTER_IN_PARTY_SLOT 1`.
    /// </summary>
    [PrebuildSetup("Test.PlayModeTests.Editor.UseCaseBundles")]
    internal sealed class WhenAPartyIsFormed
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
        public IEnumerator ThenTheMemberLeavesThePartyBeingPlayed()
        {
            yield return UseCaseGame.Enter(UseCaseParties.FIELD, 1);

            yield return m_Input.Talk();

            yield return Wait.Until(() => UseCaseParties.PartyOf(UseCaseParties.ThirdCharacter) == 1, 5f, "the third member is in the second party");
            yield return Wait.Until(() => UseCaseParties.Found == UseCaseParty.Second, 5f, "the second was read from slot 1");

            Assert.That(UseCaseParties.Active, Is.EqualTo(0), "the party being played");
            Assert.That(UseCaseParty.IsSlotEmpty(2), Is.True, "the third's place is empty");
        }
    }
}
