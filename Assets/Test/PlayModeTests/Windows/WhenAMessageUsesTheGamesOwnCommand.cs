using System.Collections;
using NUnit.Framework;
using UnityEngine.TestTools;

namespace Test.PlayModeTests.Windows
{
    /// <summary>
    /// UseCaseGameCommand: talked to, `The weather is {Weather}.`, the project's own command, bound by its global installer.
    /// </summary>
    [PrebuildSetup("Test.PlayModeTests.Editor.UseCaseBundles")]
    internal sealed class WhenAMessageUsesTheGamesOwnCommand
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
        public IEnumerator ThenItShowsTheGamesWords()
        {
            yield return UseCaseGame.EnterInEnglish(UseCaseField.WINDOWS, 29);
            yield return m_Input.Talk();
            yield return UseCaseDialogue.WaitFor("The weather is sunny.");
            yield return UseCaseDialogue.Dismiss(m_Input);
        }
    }
}
