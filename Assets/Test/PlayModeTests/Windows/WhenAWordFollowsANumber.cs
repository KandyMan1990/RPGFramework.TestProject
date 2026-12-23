using System.Collections;
using NUnit.Framework;
using UnityEngine.TestTools;

namespace Test.PlayModeTests.Windows
{
    /// <summary>
    /// UseCasePlural: talked to, `You have {Var 0} {Plural 0 potion|potions}.` with message variable 0 at 1, then at 5.
    /// </summary>
    [PrebuildSetup("Test.PlayModeTests.Editor.UseCaseBundles")]
    internal sealed class WhenAWordFollowsANumber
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
        public IEnumerator ThenItTakesTheNumbersForm()
        {
            yield return UseCaseGame.EnterInEnglish(UseCaseField.WINDOWS, 27);
            yield return m_Input.Talk();
            yield return UseCaseDialogue.WaitFor("You have 1 potion.");
            yield return UseCaseDialogue.TurnTo(m_Input, "You have 5 potions.");
            yield return UseCaseDialogue.Dismiss(m_Input);
        }
    }
}
