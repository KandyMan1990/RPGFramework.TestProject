using System.Collections;
using NUnit.Framework;
using UnityEngine.TestTools;

namespace Test.PlayModeTests.SystemAndModules
{
    /// <summary>
    /// UseCaseBattleSpoils: talked to, `START_BATTLE Wolves` without the victory music; won, it opens the victory screens.
    /// </summary>
    [PrebuildSetup("Test.PlayModeTests.Editor.UseCaseBundles")]
    internal sealed class WhenABattleGivesSomething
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
        public IEnumerator ThenTheItemsAreThePartys()
        {
            yield return UseCaseSpoils.StartBattle(m_Input, UseCaseSpoils.SPOILS);

            int before = UseCaseItems.Count(UseCaseItems.POTION);

            yield return UseCaseSpoils.WaitForScreens();

            int after = UseCaseItems.Count(UseCaseItems.POTION);

            yield return UseCaseSpoils.Leave();

            Assert.That(after, Is.EqualTo(before + UseCaseSpoils.WON), "both Wolves' Potions given as the screens opened");
        }

        [UnityTest]
        public IEnumerator ThenTheMoneyIsThePartys()
        {
            yield return UseCaseSpoils.Win(m_Input, UseCaseSpoils.SPOILS);

            uint before = UseCaseSpoils.Money;

            yield return UseCaseSpoils.Leave();

            Assert.That(UseCaseSpoils.Money, Is.EqualTo(before + UseCaseSpoils.MONEY), "both Wolves' money given as it was counted");
        }

        [UnityTest]
        public IEnumerator ThenTheLastPressBringsTheFieldBackAndItsSong()
        {
            yield return UseCaseSpoils.Win(m_Input, UseCaseSpoils.SPOILS);

            UseCaseClock.PlayInRealTime();

            yield return UseCaseSpoils.Leave();

            Assert.That(UseCaseGame.Scene, Is.EqualTo(UseCaseGame.FIELD_SCENE), "only the field left");

            yield return Wait.Until(() => UseCaseAudio.MusicLevel("UseCaseSongFirst") > 0.5f, 5f, "the field's song sounding");
        }
    }
}
