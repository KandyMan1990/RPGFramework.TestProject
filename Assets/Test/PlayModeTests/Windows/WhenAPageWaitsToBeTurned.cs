using System.Collections;
using NUnit.Framework;
using UnityEngine.TestTools;

namespace Test.PlayModeTests.Windows
{
    /// <summary>
    /// UseCasePageMarker: talked to, `One.{NewPage}Two.{NewPage Unmarked}Three.`, in Core's own window, whose layout has no
    /// arrow, so neither the page that could show one nor the others do.
    /// </summary>
    [PrebuildSetup("Test.PlayModeTests.Editor.UseCaseBundles")]
    internal sealed class WhenAPageWaitsToBeTurned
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
        public IEnumerator ThenNoPageShowsAnArrow()
        {
            yield return UseCaseGame.EnterInEnglish(UseCaseField.WINDOWS, 31);
            yield return m_Input.Talk();
            yield return UseCaseDialogue.WaitFor("One.");
            yield return Wait.Seconds(1f);
            Assert.IsFalse(UseCaseDialogue.IsMarked(UseCaseDialogue.Shown()), "the first page showed an arrow");

            yield return UseCaseDialogue.TurnTo(m_Input, "Two.");
            yield return Wait.Seconds(1f);
            Assert.IsFalse(UseCaseDialogue.IsMarked(UseCaseDialogue.Shown()), "the second page showed an arrow");

            yield return UseCaseDialogue.TurnTo(m_Input, "Three.");
            yield return Wait.Seconds(1f);
            Assert.IsFalse(UseCaseDialogue.IsMarked(UseCaseDialogue.Shown()), "the last page showed an arrow");

            yield return UseCaseDialogue.Dismiss(m_Input);
        }
    }
}
