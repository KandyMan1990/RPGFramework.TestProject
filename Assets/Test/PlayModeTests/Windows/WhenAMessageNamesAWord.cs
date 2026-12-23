using System.Collections;
using NUnit.Framework;
using UnityEngine.TestTools;

namespace Test.PlayModeTests.Windows
{
    /// <summary>
    /// UseCaseWord: talked to, `You found a {KeyItem}{Text Items/Potion}{/KeyItem}.`, a word of a sheet the field lists.
    /// </summary>
    [PrebuildSetup("Test.PlayModeTests.Editor.UseCaseBundles")]
    internal sealed class WhenAMessageNamesAWord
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
        public IEnumerator ThenItIsTheWordsOwnText()
        {
            yield return UseCaseGame.EnterInEnglish(UseCaseField.WINDOWS, 25);
            yield return m_Input.Talk();
            yield return UseCaseDialogue.WaitFor("You found a Potion.");
            yield return UseCaseDialogue.Dismiss(m_Input);
        }
    }
}
