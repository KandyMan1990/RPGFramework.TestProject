using System.Collections;
using NUnit.Framework;
using UnityEngine.TestTools;

namespace Test.PlayModeTests.Windows
{
    /// <summary>
    /// UseCasePageMarker: talked to, `One.{NewPage}Two.{NewPage Unmarked}Three.`, a page marked, one not, and the last.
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
        public IEnumerator ThenOnlyAMarkedPageShowsTheMarker()
        {
            yield return UseCaseGame.EnterInEnglish(UseCaseField.WINDOWS, 31);
            yield return m_Input.Talk();
            yield return UseCaseDialogue.WaitFor("One.");
            yield return Wait.Until(() => UseCaseDialogue.IsMarked(UseCaseDialogue.Shown()), 3f, "the first page showed the marker once it was typed");

            yield return UseCaseDialogue.TurnTo(m_Input, "Two.");
            yield return Wait.Seconds(1f);
            Assert.IsFalse(UseCaseDialogue.IsMarked(UseCaseDialogue.Shown()), "the second page showed the marker");

            yield return UseCaseDialogue.TurnTo(m_Input, "Three.");
            yield return Wait.Seconds(1f);
            Assert.IsFalse(UseCaseDialogue.IsMarked(UseCaseDialogue.Shown()), "the last page showed the marker");

            yield return UseCaseDialogue.Dismiss(m_Input);
        }
    }
}
