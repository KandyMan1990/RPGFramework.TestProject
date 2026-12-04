using System.Collections;
using NUnit.Framework;
using UnityEngine.TestTools;
using UnityEngine.UIElements;

namespace Test.PlayModeTests.SystemAndModules
{
    /// <summary>
    /// UseCaseItemUse: talked to, the leader's HP brought to 1, standing; in the Item menu Salts are chosen, the cursor
    /// moved from the knocked-out member to the leader, and chosen there.
    /// </summary>
    [PrebuildSetup("Test.PlayModeTests.Editor.UseCaseBundles")]
    internal sealed class WhenSaltsAreChosenOnAStandingMember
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
        public IEnumerator ThenNothingIsTaken()
        {
            yield return UseCaseItems.Enter(m_Input);
            yield return UseCaseMenu.OpenItemMenu(m_Input);
            yield return UseCaseMenu.MoveUntil(NavigationMoveEvent.Direction.Down, () => UseCaseMenu.FocusedItemRow == UseCaseItems.SaltsRow, "the cursor reached Salts");
            yield return UseCaseMenu.SubmitUntil(() => UseCaseMenu.FocusedMember >= 0, "Salts chosen");
            yield return UseCaseMenu.MoveUntil(NavigationMoveEvent.Direction.Up, () => UseCaseMenu.FocusedMember == UseCaseItems.LEADER, "the cursor reached the leader");

            UseCaseMenu.Submit();

            yield return Wait.Seconds(0.5f);

            Assert.That(UseCaseItems.Count(UseCaseItems.SALTS), Is.EqualTo(1), "the Salts left");
        }
    }
}
