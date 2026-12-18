using System.Collections;
using NUnit.Framework;
using UnityEngine.TestTools;

namespace Test.PlayModeTests.SystemAndModules
{
    /// <summary>
    /// UseCaseBattleLost: talked to, a battle of Slimes, which Cancel loses, the battle mode letting the defeat pass. The
    /// bestiary's Slime is met as the battle begins, and losing beats nothing.
    /// </summary>
    [PrebuildSetup("Test.PlayModeTests.Editor.UseCaseBundles")]
    internal sealed class WhenAnEnemyIsMet
    {
        private const byte MET = 1;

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
        public IEnumerator ThenItsEntryIsMet()
        {
            yield return UseCaseGame.Enter(UseCaseField.SYSTEM, 5);

            Assert.That(State, Is.EqualTo(0), "a new game has met no Slime");

            yield return m_Input.Talk();

            yield return Wait.Until(() => UseCaseGame.Scene == UseCaseGame.BATTLE_SCENE, 10f, "the battle started");
            yield return Wait.Until(() => State == MET, 5f, "the Slime met as the battle began");
            yield return UseCaseGame.LoseBattle(m_Input);
            yield return Wait.Until(() => UseCaseGame.Scene == UseCaseGame.FIELD_SCENE && UseCaseField.Loaded() != null, 15f, "the battle was lost and the field came back");

            Assert.That(State, Is.EqualTo(MET), "a defeat beats nothing");
        }

        private static byte State => UseCaseGame.ReadByte(UseCaseProject.BESTIARY_ARRAY, UseCaseProject.SLIME_ELEMENT);
    }
}
