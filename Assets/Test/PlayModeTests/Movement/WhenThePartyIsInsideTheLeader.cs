using System.Collections;
using NUnit.Framework;
using RPGFramework.Core.Store;
using UnityEngine;
using UnityEngine.TestTools;

namespace Test.PlayModeTests.Movement
{
    /// <summary>
    /// UseCaseParty with the party hidden inside the leader, by a follower driver the game binds globally, and then, nobody
    /// named as the leader, reordered behind the menu, the second member leading: on the menu closing, they step out where the leader stood.
    /// </summary>
    [PrebuildSetup("Test.PlayModeTests.Editor.UseCaseBundles")]
    internal sealed class WhenThePartyIsInsideTheLeader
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
        public IEnumerator ThenANewLeaderStepsOutWhereTheOldOneStood()
        {
            yield return UseCaseGame.Enter(UseCaseField.PARTY, 0, new UseCaseHiddenFollowers());

            Transform player = UseCaseMovement.Body("Player0");
            Transform first  = UseCaseMovement.Body("UseCaseFollower1");
            Transform second = UseCaseMovement.Body("UseCaseFollower2");
            Vector3   stood  = player.position;

            Assert.That(UseCaseMovement.IsShown(first) || UseCaseMovement.IsShown(second), Is.False, "the members hidden inside the leader");

            IPartyStore party = UseCaseGame.Resolve<IPartyStore>();

            party.SetLeader(0UL);
            party.SetParty(new[] { UseCaseParty.Second, UseCaseParty.First });

            yield return m_Input.Tap(m_Input.Keyboard.qKey);
            yield return Wait.Until(() => UseCaseGame.IsMenuOpen, 5f, "the menu opened over the field");
            yield return UseCaseGame.CloseMenu(m_Input);
            yield return Wait.Until(() => UseCaseMovement.IsShown(first), 5f, "the new leader stepped out");

            Assert.That(UseCaseMovement.Apart(first, stood), Is.LessThan(0.05f), "where the old leader stood");
            Assert.That(UseCaseMovement.IsShown(player), Is.False, "the old leader gone inside");
            Assert.That(UseCaseMovement.IsShown(second), Is.False, "the member who left the party still hidden");
        }
    }
}
