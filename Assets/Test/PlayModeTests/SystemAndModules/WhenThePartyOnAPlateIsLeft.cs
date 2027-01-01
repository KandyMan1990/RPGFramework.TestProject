using System.Collections;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

namespace Test.PlayModeTests.SystemAndModules
{
    /// <summary>
    /// UseCaseSwitchOnPlate and UseCaseSwitchBack: the leader, on a plate that looks through the field's second camera and gives 1
    /// as it is stepped on and 100 as it is stepped off, leaves the play to the third's party, waiting away from it, and is
    /// played again.
    /// </summary>
    [PrebuildSetup("Test.PlayModeTests.Editor.UseCaseBundles")]
    internal sealed class WhenThePartyOnAPlateIsLeft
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
        public IEnumerator ThenThePlateStaysDown([ValueSource(typeof(UseCaseParties), nameof(UseCaseParties.Fields))] string field)
        {
            yield return UseCaseGame.Enter(field, 5);

            uint money = UseCaseMovement.Money;

            yield return m_Input.Talk();
            yield return UseCaseParties.WaitForTheThird();

            m_Input.Hold(m_Input.Keyboard.sKey);

            yield return Wait.Until(() => UseCaseMovement.Apart(UseCaseParties.Third, UseCaseParties.SpawnPoint(6)) > 1f, 5f, "the third walked off");

            Assert.That(UseCaseMovement.Money, Is.EqualTo(money), "money, 100 more once the plate is up");
            Assert.That(UseCaseMovement.Apart(UseCaseParties.First, UseCaseParties.SpawnPoint(5)), Is.LessThan(0.05f), "how far the leader is from the plate");
        }

        [UnityTest]
        public IEnumerator ThenTheFieldIsSeenThroughItsFirstCamera([ValueSource(typeof(UseCaseParties), nameof(UseCaseParties.Fields))] string field)
        {
            yield return UseCaseGame.Enter(field, 5);
            yield return Wait.Until(UseCaseParties.IsSeenFromThePlate, 5f, "the field is seen through the plate's camera");

            yield return m_Input.Talk();
            yield return UseCaseParties.WaitForTheThird();

            yield return Wait.Until(() => !UseCaseParties.IsSeenFromThePlate(), 5f, "the field is seen through its first camera");
        }

        [UnityTest]
        public IEnumerator ThenPlayedAgainTheyAreStillOnIt([ValueSource(typeof(UseCaseParties), nameof(UseCaseParties.Fields))] string field)
        {
            yield return UseCaseGame.Enter(field, 5);

            yield return m_Input.Talk();
            yield return UseCaseParties.WaitForTheThird();
            yield return Wait.Until(() => UseCaseGame.TakesInput(), 5f, "the field took the player's input");

            yield return m_Input.Talk();
            yield return UseCaseParties.WaitForTheFirst();
            yield return Wait.Until(UseCaseParties.IsSeenFromThePlate, 5f, "the field is seen through the plate's camera");

            Assert.That(UseCaseMovement.Apart(UseCaseParties.First, UseCaseParties.SpawnPoint(5)), Is.LessThan(0.05f), "how far the leader is from the plate");

            uint money = UseCaseMovement.Money;

            m_Input.Hold(m_Input.Keyboard.sKey);

            yield return Wait.Until(() => UseCaseMovement.Money == money + 100, 5f, "the plate came up as the leader walked off it");
            yield return Wait.Until(() => UseCaseMovement.Apart(UseCaseParties.First, UseCaseParties.SpawnPoint(5)) > 2.5f, 5f, "the leader walked away");

            Assert.That(UseCaseMovement.Apart(UseCaseParties.Second, UseCaseParties.First), Is.InRange(0.5f, 1.6f), "how far behind the leader the second follows");
        }

        [UnityTest]
        public IEnumerator ThenNobodyElseGoesBackToWhereTheyBegan([ValueSource(typeof(UseCaseParties), nameof(UseCaseParties.Fields))] string field)
        {
            yield return UseCaseGame.Enter(field, 5);

            Transform bystander = UseCaseMovement.Body(UseCaseParties.BYSTANDER);
            Vector3   began     = UseCaseParties.SpawnPoint(5);

            yield return Wait.Until(() => UseCaseMovement.Apart(bystander, began) > 13.9f, 5f, "the bystander walked across");
            yield return Wait.Seconds(0.25f);

            Vector3 stands = bystander.position;

            yield return m_Input.Talk();
            yield return UseCaseParties.WaitForTheThird();

            Assert.That(UseCaseMovement.Apart(UseCaseMovement.Body(UseCaseParties.BYSTANDER), stands), Is.LessThan(0.05f), "how far the bystander is from where they stood");
        }
    }
}
