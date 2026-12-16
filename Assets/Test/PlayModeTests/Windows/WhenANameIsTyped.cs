using System.Collections;
using NUnit.Framework;
using UnityEngine.TestTools;

namespace Test.PlayModeTests.Windows
{
    /// <summary>UseCaseNameEntry: name entry opened for the first character, and the text field opened by Type.</summary>
    [PrebuildSetup("Test.PlayModeTests.Editor.UseCaseBundles")]
    internal sealed class WhenANameIsTyped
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
        public IEnumerator ThenItIsTheirName()
        {
            yield return UseCaseNameEntry.OpenOnLeader(m_Input);
            yield return UseCaseNameEntry.OpenField();

            UseCaseNameEntry.Type("Bob");

            yield return UseCaseNameEntry.EndTyping();
            yield return UseCaseNameEntry.Leave(m_Input);

            Assert.That(UseCaseNameEntry.KeptFor(UseCaseParty.First), Is.EqualTo("Bob"), "the name typed kept");
        }

        [UnityTest]
        public IEnumerator ThenTheMenusActionsDoNothing()
        {
            yield return UseCaseNameEntry.OpenOnLeader(m_Input);

            string name = UseCaseNameEntry.Name;

            yield return UseCaseNameEntry.OpenField();

            // Cancel would take a letter off, and Finish take the cursor out of the field.
            yield return m_Input.Tap(m_Input.Keyboard.escapeKey);
            yield return m_Input.Tap(m_Input.Keyboard.pKey);
            yield return Wait.Seconds(0.3f);

            bool   typing = UseCaseNameEntry.IsTyping;
            string shown  = UseCaseNameEntry.Name;

            if (typing)
            {
                yield return UseCaseNameEntry.EndTyping();
            }

            yield return UseCaseNameEntry.Leave(m_Input);

            Assert.That(typing, Is.True, "the cursor kept in the text field");
            Assert.That(shown, Is.EqualTo(name), "the name left as it was");
        }
    }
}
