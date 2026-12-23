using System.Collections;
using NUnit.Framework;
using RPGFramework.Core.Store;
using RPGFramework.Hashing;
using UnityEngine.TestTools;

namespace Test.PlayModeTests.Windows
{
    /// <summary>
    /// UseCaseMemberNames: talked to, `[{Colour yellow}{Member 0}{/Colour}]{Member 1}, are you ready?`, the leader speaking.
    /// </summary>
    [PrebuildSetup("Test.PlayModeTests.Editor.UseCaseBundles")]
    internal sealed class WhenAMessageNamesThePartysMembers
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
        public IEnumerator ThenTheyAreWhoeverIsInThosePlaces()
        {
            yield return UseCaseGame.EnterInEnglish(UseCaseField.WINDOWS, 24);

            // Whoever the project's new game begins with.
            UseCaseGame.Resolve<IPartyStore>().AddToParty(Fnv1a64.Hash(UseCaseProject.SECOND_CHARACTER));

            yield return m_Input.Talk();
            yield return UseCaseDialogue.WaitFor($"{UseCaseGame.NameOf(UseCaseProject.FIRST_CHARACTER)}\n{UseCaseGame.NameOf(UseCaseProject.SECOND_CHARACTER)}, are you ready?");
            yield return UseCaseDialogue.Dismiss(m_Input);
        }
    }
}
