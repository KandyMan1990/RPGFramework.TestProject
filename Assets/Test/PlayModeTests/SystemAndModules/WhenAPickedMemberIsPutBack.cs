using System.Collections;
using NUnit.Framework;
using UnityEngine.TestTools;

namespace Test.PlayModeTests.SystemAndModules
{
    /// <summary>UseCaseParty's party of three: Order chosen on the party menu, and the second of them picked.</summary>
    [PrebuildSetup("Test.PlayModeTests.Editor.UseCaseBundles")]
    internal sealed class WhenAPickedMemberIsPutBack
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
        public IEnumerator ThenCancelLeavesTheCursorInTheParty()
        {
            yield return Pick();
            yield return UseCaseMenu.TapUntil(m_Input, m_Input.Keyboard.escapeKey, () => !UseCaseOrder.IsPicked(1), "the second put back");

            Assert.That(UseCaseOrder.FocusedPlace, Is.EqualTo(1), "the place with the cursor");
        }

        [UnityTest]
        public IEnumerator ThenCancelAgainReturnsToTheEntry()
        {
            yield return Pick();
            yield return UseCaseMenu.TapUntil(m_Input, m_Input.Keyboard.escapeKey, () => !UseCaseOrder.IsPicked(1), "the second put back");
            yield return UseCaseMenu.TapUntil(m_Input, m_Input.Keyboard.escapeKey, () => UseCaseOrder.IsEntryFocused, "the cursor back on Order");
        }

        [UnityTest]
        public IEnumerator ThenChoosingThemAgainChangesNothing()
        {
            yield return Pick();
            yield return UseCaseOrder.ChangeWith(1, 1);

            Assert.That(UseCaseParty.SlotOf(UseCaseParty.First), Is.EqualTo(0), "the first's place");
            Assert.That(UseCaseParty.SlotOf(UseCaseParty.Second), Is.EqualTo(1), "the second's place");
        }

        private IEnumerator Pick()
        {
            yield return UseCaseGame.Enter(UseCaseField.PARTY, 0);
            yield return UseCaseOrder.Open(m_Input);
            yield return UseCaseOrder.Pick(1);
        }
    }
}
