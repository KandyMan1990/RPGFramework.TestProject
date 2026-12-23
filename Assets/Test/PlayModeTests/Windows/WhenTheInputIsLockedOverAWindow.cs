using System.Collections;
using NUnit.Framework;
using UnityEngine.TestTools;

namespace Test.PlayModeTests.Windows
{
    /// <summary>
    /// UseCaseLockOverWindow: talked to, a line shown without waiting, then `LOCK_INPUT true`, `WAIT_FOR_DIALOGUE_WINDOW`,
    /// `LOCK_INPUT false` and `ADD_MONEY 1`.
    /// </summary>
    [PrebuildSetup("Test.PlayModeTests.Editor.UseCaseBundles")]
    internal sealed class WhenTheInputIsLockedOverAWindow
    {
        private const int SPAWN = 35;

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
        public IEnumerator ThenAPressStillClosesTheWindow()
        {
            yield return UseCaseGame.Enter(UseCaseField.WINDOWS, SPAWN);

            uint before = UseCaseGame.ReadUint("Money");

            yield return m_Input.Talk();
            yield return UseCaseDialogue.WaitForTyping(null, "the line started to type");
            yield return UseCaseDialogue.Dismiss(m_Input);
            yield return Wait.Until(() => UseCaseGame.ReadUint("Money") == before + 1, 3f, "the script went on once a press closed the window");
        }
    }
}
