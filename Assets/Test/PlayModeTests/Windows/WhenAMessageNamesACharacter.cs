using System.Collections;
using NUnit.Framework;
using RPGFramework.Core.Store;
using RPGFramework.Hashing;
using UnityEngine.TestTools;

namespace Test.PlayModeTests.Windows
{
    /// <summary>
    /// UseCaseCharacterName: talked to, `[{Character Knight}]My name is {Character Knight}.`, Knight speaking.
    /// </summary>
    [PrebuildSetup("Test.PlayModeTests.Editor.UseCaseBundles")]
    internal sealed class WhenAMessageNamesACharacter
    {
        private const int SPAWN = 23;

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
        public IEnumerator ThenTheyAreCalledTheirOwnName()
        {
            yield return UseCaseGame.EnterInEnglish(UseCaseField.WINDOWS, SPAWN);
            yield return m_Input.Talk();
            yield return UseCaseDialogue.WaitFor("Knight\nMy name is Knight.");
            yield return UseCaseDialogue.Dismiss(m_Input);
        }

        [UnityTest]
        public IEnumerator ThenTheyAreCalledWhatThePlayerChose()
        {
            yield return UseCaseGame.EnterInEnglish(UseCaseField.WINDOWS, SPAWN);

            UseCaseGame.Resolve<IChosenNameStore>().SetName(Fnv1a64.Hash("Knight"), "Percy");

            yield return m_Input.Talk();
            yield return UseCaseDialogue.WaitFor("Percy\nMy name is Percy.");
            yield return UseCaseDialogue.Dismiss(m_Input);
        }
    }
}
