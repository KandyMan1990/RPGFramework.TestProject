using System.Collections;
using NUnit.Framework;
using UnityEngine.TestTools;

namespace Test.PlayModeTests.SystemAndModules
{
    /// <summary>
    /// The leader on UseCasePlate, which gives 1 as it is stepped on and 100 as it is stepped off, when the player switches to the
    /// third's party, which waits nowhere and so takes their place, the third hidden away from the plate until then.
    /// </summary>
    [PrebuildSetup("Test.PlayModeTests.Editor.UseCaseBundles")]
    internal sealed class WhenAnotherPartyIsPlayedOnATrigger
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
        public IEnumerator ThenNothingRuns([ValueSource(typeof(UseCaseParties), nameof(UseCaseParties.Fields))] string field)
        {
            yield return UseCaseGame.Enter(field, 5, new UseCaseHiddenFollowers());
            yield return Wait.Seconds(0.25f);

            uint money = UseCaseMovement.Money;

            yield return PlayTheThird();

            Assert.That(UseCaseMovement.Apart(UseCaseParties.Third, UseCaseParties.SpawnPoint(5)), Is.LessThan(0.05f), "how far the third is from the plate");
            Assert.That(UseCaseMovement.Money, Is.EqualTo(money), "money, 1 more were the plate stepped on again and 100 more were it stepped off");
        }

        [UnityTest]
        public IEnumerator ThenWalkingOffLeavesItOnce([ValueSource(typeof(UseCaseParties), nameof(UseCaseParties.Fields))] string field)
        {
            yield return UseCaseGame.Enter(field, 5, new UseCaseHiddenFollowers());
            yield return Wait.Seconds(0.25f);

            uint money = UseCaseMovement.Money;

            yield return PlayTheThird();

            m_Input.Hold(m_Input.Keyboard.sKey);

            yield return Wait.Until(() => UseCaseMovement.Apart(UseCaseParties.Third, UseCaseParties.SpawnPoint(5)) > 1.5f, 5f, "the third walked off");

            Assert.That(UseCaseMovement.Money, Is.EqualTo(money + 100), "money, 100 more as the plate comes up");
        }

        private IEnumerator PlayTheThird()
        {
            UseCaseParties.FormSecond(true);

            yield return UseCaseParties.SwitchTo(m_Input, 1);
            yield return Wait.Seconds(0.5f);
        }
    }
}
