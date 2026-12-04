using System.Collections;
using NUnit.Framework;
using UnityEngine.TestTools;
using UnityEngine.UIElements;

namespace Test.PlayModeTests.SystemAndModules
{
    /// <summary>
    /// UseCaseItemUse: talked to, the second member knocked out; in the Item menu Salts are chosen, the cursor starting on
    /// the member they would change, and used on them.
    /// </summary>
    [PrebuildSetup("Test.PlayModeTests.Editor.UseCaseBundles")]
    internal sealed class WhenSaltsAreUsedOnAKnockedOutMember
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
        public IEnumerator ThenTheyHaveAnEighthOfTheirMaximum()
        {
            yield return UseSaltsOnTheKnockedOut();

            Assert.That(UseCaseItems.Hp(UseCaseItems.KNOCKED_OUT), Is.EqualTo(UseCaseItems.REVIVED), "the member up with an eighth of 100");
        }

        [UnityTest]
        public IEnumerator ThenOneIsTaken()
        {
            yield return UseSaltsOnTheKnockedOut();

            Assert.That(UseCaseItems.Count(UseCaseItems.SALTS), Is.Zero, "the one Salts taken away");
        }

        private IEnumerator UseSaltsOnTheKnockedOut()
        {
            yield return UseCaseItems.Enter(m_Input);
            yield return UseCaseMenu.OpenItemMenu(m_Input);
            yield return UseCaseMenu.MoveUntil(NavigationMoveEvent.Direction.Down, () => UseCaseMenu.FocusedItemRow == UseCaseItems.SaltsRow, "the cursor reached Salts");
            yield return UseCaseMenu.SubmitUntil(() => UseCaseMenu.FocusedMember == UseCaseItems.KNOCKED_OUT, "Salts chosen, the cursor on the knocked-out member");

            UseCaseMenu.Submit();

            yield return Wait.Until(() => UseCaseItems.Hp(UseCaseItems.KNOCKED_OUT) != 0, 5f, "Salts used");
        }
    }
}
