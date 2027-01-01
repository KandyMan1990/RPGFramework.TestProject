using System.Collections;
using NUnit.Framework;
using UnityEngine.TestTools;

namespace Test.PlayModeTests.SystemAndModules
{
    /// <summary>
    /// The several parties' field, the third in a party of their own that waits: they are out of every menu's reach, though they
    /// have joined.
    /// </summary>
    [PrebuildSetup("Test.PlayModeTests.Editor.UseCaseBundles")]
    internal sealed class WhenAMenuIsOpenedWhileAPartyWaits
    {
        private const string ITEM_MENU = "ItemMenu";
        private const string PARTY_MENU = "PartyMenu";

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
        public IEnumerator ThenAnItemIsNotOfferedToThem()
        {
            yield return UseCaseGame.Enter(UseCaseParties.FIELD, 7);

            UseCaseParties.FormSecond(false);

            yield return UseCaseMenu.OpenItemMenu(m_Input);

            Assert.That(UseCaseParties.JoinedShownIn(ITEM_MENU), Is.EqualTo(UseCaseParties.JoinedCount - 1), "everyone who has joined but the third");

            yield return UseCaseGame.CloseMenu(m_Input);
        }

        [UnityTest]
        public IEnumerator ThenTheyAreNotInTheReserve()
        {
            yield return UseCaseGame.Enter(UseCaseParties.FIELD, 7);

            UseCaseParties.FormSecond(false);

            yield return UseCaseMenu.OpenPartyMenu(m_Input);

            Assert.That(UseCaseParties.ReserveShownIn(PARTY_MENU), Is.EqualTo(0), "the leader and the second being in the party, and the third in another");

            yield return UseCaseGame.CloseMenu(m_Input);
        }
    }
}
