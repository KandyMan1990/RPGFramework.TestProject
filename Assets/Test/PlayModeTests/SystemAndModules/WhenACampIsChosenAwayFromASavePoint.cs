using System.Collections;
using NUnit.Framework;
using RPGFramework.Localisation;
using UnityEngine.TestTools;
using UnityEngine.UIElements;

namespace Test.PlayModeTests.SystemAndModules
{
    /// <summary>
    /// UseCaseItemUse: talked to, two members' HP brought to 1, saving not allowed, as in a new game; in the Item menu the
    /// Tent, its third row, is chosen.
    /// </summary>
    [PrebuildSetup("Test.PlayModeTests.Editor.UseCaseBundles")]
    internal sealed class WhenACampIsChosenAwayFromASavePoint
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
        public IEnumerator ThenTheMenuSaysWhy()
        {
            yield return ChooseTheTent();

            Assert.That(UseCaseMenu.ShownNotice, Is.EqualTo("A tent can only be pitched at a save point."), "why the Tent is refused");
        }

        [UnityTest]
        public IEnumerator ThenItIsRefused()
        {
            yield return ChooseTheTent();

            UseCaseMenu.Submit();

            yield return Wait.Seconds(0.5f);

            Assert.That(UseCaseMenu.FocusedItemRow, Is.EqualTo(UseCaseItems.TENT_ROW), "the cursor back on the Tent, no member chosen for it");
        }

        private IEnumerator ChooseTheTent()
        {
            yield return UseCaseItems.Enter(m_Input);
            yield return Wait.For(UseCaseGame.Resolve<ILocalisationService>().SetCurrentLanguage("en-GB"));
            yield return UseCaseMenu.OpenItemMenu(m_Input);
            yield return UseCaseMenu.MoveUntil(NavigationMoveEvent.Direction.Down, () => UseCaseMenu.FocusedItemRow == UseCaseItems.TENT_ROW, "the cursor reached the Tent");

            UseCaseMenu.Submit();

            yield return Wait.Until(() => UseCaseMenu.ShownNotice != null, 5f, "the menu said why the Tent is refused");
        }
    }
}
