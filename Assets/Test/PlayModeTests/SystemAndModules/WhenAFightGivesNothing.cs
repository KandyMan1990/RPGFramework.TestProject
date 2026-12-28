using System.Collections;
using NUnit.Framework;
using UnityEngine.InputSystem;
using UnityEngine.TestTools;

namespace Test.PlayModeTests.SystemAndModules
{
    /// <summary>
    /// UseCaseBattleNoSpoils: `START_BATTLE Wolves` with the flag that gives nothing at all.
    /// </summary>
    [PrebuildSetup("Test.PlayModeTests.Editor.UseCaseBundles")]
    internal sealed class WhenAFightGivesNothing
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
        public IEnumerator ThenTheFieldComesStraightBack()
        {
            yield return UseCaseSpoils.StartBattle(m_Input, UseCaseSpoils.NOTHING);

            int         before  = UseCaseItems.Count(UseCaseItems.POTION);
            bool        opened  = false;
            InputAction confirm = UseCaseGame.Action(UseCaseProject.CONFIRM);

            yield return Wait.Until(() =>
            {
                opened |= UseCaseGame.IsMenuOpen;

                return UseCaseField.IsLoaded(UseCaseField.SYSTEM) && confirm.enabled;
            }, 15f, "the battle was won and UseCaseSystem took the player back");

            Assert.That(opened, Is.False, "no victory screens on the way");
            Assert.That(UseCaseItems.Count(UseCaseItems.POTION), Is.EqualTo(before), "nothing given");
        }
    }
}
