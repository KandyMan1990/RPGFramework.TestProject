using System.Collections;
using NUnit.Framework;
using RPGFramework.Field;
using UnityEngine;
using UnityEngine.TestTools;

namespace Test.PlayModeTests.SystemAndModules
{
    /// <summary>
    /// UseCasePlate, which gives 1 as it is stepped on, or UseCaseWayOut, a gateway, moved to where the second stands beside the
    /// leader, who is then named as the leader behind the menu: an area they now stand in, or a way out they have not walked into.
    /// </summary>
    [PrebuildSetup("Test.PlayModeTests.Editor.UseCaseBundles")]
    internal sealed class WhenTheNewLeaderStandsInATrigger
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
        public IEnumerator ThenItIsEntered([ValueSource(typeof(UseCaseParties), nameof(UseCaseParties.Fields))] string field)
        {
            yield return StandIn(UseCaseParties.PLATE, field);

            uint money = UseCaseMovement.Money;

            yield return UseCaseParties.LeadWith(m_Input, UseCaseParty.Second);

            Assert.That(UseCaseMovement.Money, Is.EqualTo(money + 1), "money, 1 more as the plate is stepped on");
        }

        [UnityTest]
        public IEnumerator ThenTheyStayInTheField([ValueSource(typeof(UseCaseParties), nameof(UseCaseParties.Fields))] string field)
        {
            yield return StandIn(UseCaseParties.WAY_OUT, field);

            FieldEntities entered = UseCaseField.Loaded();

            yield return UseCaseParties.LeadWith(m_Input, UseCaseParty.Second);

            Assert.That(UseCaseField.Loaded(), Is.SameAs(entered));
            Assert.That(UseCaseGame.TakesInput(), Is.True, "the field takes the player's input");
        }

        [UnityTest]
        public IEnumerator ThenWalkingBackIntoItTakesThemOut([ValueSource(typeof(UseCaseParties), nameof(UseCaseParties.Fields))] string field)
        {
            yield return StandIn(UseCaseParties.WAY_OUT, field);

            FieldEntities entered = UseCaseField.Loaded();
            Transform     wayOut  = UseCaseMovement.Body(UseCaseParties.WAY_OUT);

            yield return UseCaseParties.LeadWith(m_Input, UseCaseParty.Second);

            m_Input.Hold(m_Input.Keyboard.sKey);

            yield return Wait.Until(() => UseCaseMovement.Apart(UseCaseParties.Second, wayOut) > 1f, 5f, "the new leader walked off the way out");

            m_Input.Release(m_Input.Keyboard.sKey);

            yield return Wait.Seconds(0.25f);

            m_Input.Hold(m_Input.Keyboard.wKey);

            yield return Wait.Until(() => entered == null, 10f, "the new leader walked into the way out and left the field");
            yield return Wait.Until(() => UseCaseField.Loaded() != null && UseCaseGame.TakesInput(), 10f, "the field took the player's input");
        }

        private static IEnumerator StandIn(string trigger, string field)
        {
            yield return UseCaseGame.Enter(field, 3, new AroundTheLeaderFollowerDriver(1.5f, 12f));

            UseCaseMovement.Body(trigger).position = UseCaseParties.Second.position;

            yield return Wait.Seconds(0.25f);

            Assert.That(UseCaseMovement.Apart(UseCaseParties.First, UseCaseParties.Second), Is.GreaterThan(0.6f), "how far the leader is from the second");
        }
    }
}
