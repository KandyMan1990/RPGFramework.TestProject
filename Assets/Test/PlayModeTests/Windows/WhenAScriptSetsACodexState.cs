using System.Collections;
using NUnit.Framework;
using UnityEngine.TestTools;

namespace Test.PlayModeTests.Windows
{
    /// <summary>
    /// UseCaseCodex, from spawn point 19 of UseCaseWindows: talked to, `SET_CODEX_STATE` puts an entry of the project's
    /// codex in state 1, and `GET_CODEX_STATE` reads it into a variable of the project's.
    /// </summary>
    [PrebuildSetup("Test.PlayModeTests.Editor.UseCaseBundles")]
    internal sealed class WhenAScriptSetsACodexState
    {
        private const int  SPAWN = 19;
        private const byte SET   = 1;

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
        public IEnumerator ThenTheEntrysStateIsSet()
        {
            yield return UseCaseGame.Enter(UseCaseField.WINDOWS, SPAWN);

            Assert.That(State, Is.EqualTo(0), "a new game knows nothing of the entry");

            yield return m_Input.Talk();

            yield return Wait.Until(() => State == SET, 5f, "the entry's state set");
        }

        [UnityTest]
        public IEnumerator ThenTheScriptReadsItBack()
        {
            yield return UseCaseGame.Enter(UseCaseField.WINDOWS, SPAWN);
            yield return m_Input.Talk();

            yield return Wait.Until(() => UseCaseGame.ReadByte(UseCaseProject.CODEX_STATE) == SET, 5f, "the state read back");
        }

        private static byte State => UseCaseGame.ReadByte(UseCaseProject.CODEX_ARRAY, UseCaseProject.CODEX_ELEMENT);
    }
}
