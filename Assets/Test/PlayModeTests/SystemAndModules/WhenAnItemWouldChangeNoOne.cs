using System.Collections;
using NUnit.Framework;
using UnityEngine.TestTools;

namespace Test.PlayModeTests.SystemAndModules
{
    /// <summary>
    /// A new playthrough at UseCaseItemUse, not talked to, every member's HP at its maximum: in the Item menu a Potion is
    /// chosen and used on the leader.
    /// </summary>
    [PrebuildSetup("Test.PlayModeTests.Editor.UseCaseBundles")]
    internal sealed class WhenAnItemWouldChangeNoOne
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
        public IEnumerator ThenNoneIsTakenAway()
        {
            yield return UseCaseGame.Enter(UseCaseField.SYSTEM, UseCaseItems.SPAWN);
            yield return UseCaseMenu.OpenItemMenu(m_Input);
            yield return UseCaseMenu.SubmitUntil(() => UseCaseMenu.FocusedMember == 0, "the Potion chosen, the cursor on the leader");

            UseCaseMenu.Submit();

            yield return Wait.Seconds(0.5f);

            Assert.That(UseCaseItems.Count(UseCaseItems.POTION), Is.EqualTo(3), "the new game's three Potions all left");
        }
    }
}
