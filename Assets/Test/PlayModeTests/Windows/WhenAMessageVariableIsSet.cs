using System.Collections;
using System.Text.RegularExpressions;
using NUnit.Framework;
using UnityEngine.TestTools;

namespace Test.PlayModeTests.Windows
{
    /// <summary>
    /// UseCaseMessageVariable: talked to, `SET_MESSAGE_VARIABLE 0 1234`, then a line showing `{Var 0}`.
    /// </summary>
    [PrebuildSetup("Test.PlayModeTests.Editor.UseCaseBundles")]
    internal sealed class WhenAMessageVariableIsSet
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
        public IEnumerator ThenTheWindowShowsItsValue()
        {
            yield return UseCaseGame.Enter(UseCaseField.WINDOWS, 4);

            yield return m_Input.Talk();

            yield return Wait.Until(() => UseCaseDialogue.Shown() != null && Regex.IsMatch(UseCaseDialogue.Text(UseCaseDialogue.Shown()), @"\b1\D?234\b"), 5f, "the window showed 1234, its thousands grouped as the language groups them");
            yield return UseCaseDialogue.Dismiss(m_Input);
        }
    }
}
