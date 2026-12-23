using System.Collections;
using NUnit.Framework;
using UnityEngine.TestTools;

namespace Test.PlayModeTests.Windows
{
    /// <summary>
    /// UseCaseNumber: talked to, `SET_MESSAGE_VARIABLE 0 1234`, then `{Var 0}, {Var 0 plain}, {Var 0 hex}`.
    /// </summary>
    [PrebuildSetup("Test.PlayModeTests.Editor.UseCaseBundles")]
    internal sealed class WhenAMessageShowsANumber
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
        public IEnumerator ThenItIsWrittenEachWay()
        {
            yield return UseCaseGame.EnterInEnglish(UseCaseField.WINDOWS, 26);
            yield return m_Input.Talk();
            yield return UseCaseDialogue.WaitFor("1,234, 1234, 4D2");
            yield return UseCaseDialogue.Dismiss(m_Input);
        }
    }
}
