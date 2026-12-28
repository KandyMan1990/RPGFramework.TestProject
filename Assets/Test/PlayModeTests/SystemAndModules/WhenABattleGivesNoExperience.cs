using System.Collections;
using NUnit.Framework;
using UnityEngine.TestTools;

namespace Test.PlayModeTests.SystemAndModules
{
    /// <summary>
    /// UseCaseBattleNoExperience: `START_BATTLE Wolves` with the flag that gives none.
    /// </summary>
    [PrebuildSetup("Test.PlayModeTests.Editor.UseCaseBundles")]
    internal sealed class WhenABattleGivesNoExperience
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
        public IEnumerator ThenNoneIsGained()
        {
            yield return UseCaseSpoils.Win(m_Input, UseCaseSpoils.NO_EXPERIENCE);

            uint before = UseCaseSpoils.Experience(UseCaseItems.LEADER);

            yield return UseCaseSpoils.Leave();

            Assert.That(UseCaseSpoils.Experience(UseCaseItems.LEADER), Is.EqualTo(before), "the leader's experience as it was");
        }

        [UnityTest]
        public IEnumerator ThenThePageSaysSo()
        {
            yield return UseCaseSpoils.Win(m_Input, UseCaseSpoils.NO_EXPERIENCE);

            bool said = UseCaseSpoils.Says(UseCaseItems.LEADER, UseCaseSpoils.NONE_WON);

            yield return UseCaseSpoils.Leave();

            Assert.That(said, Is.True, "No experience beside the leader");
        }

        [UnityTest]
        public IEnumerator ThenTheItemsStillAre()
        {
            yield return UseCaseSpoils.StartBattle(m_Input, UseCaseSpoils.NO_EXPERIENCE);

            int before = UseCaseItems.Count(UseCaseItems.POTION);

            yield return UseCaseSpoils.WaitForScreens();
            yield return UseCaseSpoils.Leave();

            Assert.That(UseCaseItems.Count(UseCaseItems.POTION), Is.EqualTo(before + UseCaseSpoils.WON), "both Wolves' Potions given");
        }
    }
}
