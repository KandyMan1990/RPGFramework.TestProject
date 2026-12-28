using System.Collections;
using NUnit.Framework;
using RPGFramework.Core.Store;
using RPGFramework.Hashing;
using UnityEngine.TestTools;

namespace Test.PlayModeTests.SystemAndModules
{
    /// <summary>
    /// UseCaseBattleSpoils: the party already holding as many Potions as it can.
    /// </summary>
    [PrebuildSetup("Test.PlayModeTests.Editor.UseCaseBundles")]
    internal sealed class WhenThereIsNoRoomForWhatWasWon
    {
        private UseCaseInput m_Input;

        // How many Potions the party holds with no room for more.
        private int m_Most;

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
        public IEnumerator ThenTheCountStaysAtItsMost()
        {
            yield return WinWithoutRoom();

            int after = UseCaseItems.Count(UseCaseItems.POTION);

            yield return UseCaseSpoils.Leave();

            Assert.That(after, Is.EqualTo(m_Most), "the Potions won lost");
        }

        [UnityTest]
        public IEnumerator ThenTheirRowSaysSo()
        {
            yield return WinWithoutRoom();
            yield return UseCaseSpoils.TurnToGoods();

            bool said = UseCaseSpoils.SaysNoRoom();

            yield return UseCaseSpoils.Leave();

            Assert.That(said, Is.True, "No room for all of them on the Potions' row");
        }

        private IEnumerator WinWithoutRoom()
        {
            yield return UseCaseSpoils.StartBattle(m_Input, UseCaseSpoils.SPOILS);

            UseCaseGame.Resolve<IInventoryStore>().AddItem(Fnv1a64.Hash(UseCaseItems.POTION), 1000);
            m_Most = UseCaseItems.Count(UseCaseItems.POTION);

            yield return UseCaseSpoils.WaitForScreens();
        }
    }
}
