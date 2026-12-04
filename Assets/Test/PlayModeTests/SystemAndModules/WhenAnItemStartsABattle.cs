using System.Collections;
using NUnit.Framework;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

namespace Test.PlayModeTests.SystemAndModules
{
    /// <summary>
    /// UseCaseItemUse: talked to, the Horn given; in the Item menu the Horn is chosen and used, its effect asking for a
    /// battle; the placeholder battle wins after three seconds.
    /// </summary>
    [PrebuildSetup("Test.PlayModeTests.Editor.UseCaseBundles")]
    internal sealed class WhenAnItemStartsABattle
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
        public IEnumerator ThenTheBattleIsAlone()
        {
            yield return UseTheHorn();

            Assert.That(UseCaseGame.IsMenuOpen || SceneManager.GetSceneByName(UseCaseGame.FIELD_SCENE).isLoaded, Is.False, "the menu and the field gone from under the battle");
        }

        [UnityTest]
        public IEnumerator ThenTheItemIsGone()
        {
            yield return UseTheHorn();

            Assert.That(UseCaseItems.Count(UseCaseItems.HORN), Is.EqualTo(0), "the Horn taken away as it was used");
        }

        [UnityTest]
        public IEnumerator ThenTheFieldComesBack()
        {
            yield return UseTheHorn();

            InputAction confirm = UseCaseGame.Action(UseCaseProject.CONFIRM);

            yield return Wait.Until(() => UseCaseField.IsLoaded(UseCaseField.SYSTEM) && confirm.enabled, 15f, "the battle won and UseCaseSystem took the player back");
        }

        private IEnumerator UseTheHorn()
        {
            yield return UseCaseItems.Enter(m_Input);
            yield return UseCaseMenu.OpenItemMenu(m_Input);
            yield return UseCaseItems.FocusHorn(m_Input);

            UseCaseMenu.Submit();

            yield return Wait.Until(() => UseCaseGame.Scene == UseCaseGame.BATTLE_SCENE, 10f, "the battle started");
        }
    }
}
