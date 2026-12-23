using System.Collections;
using NUnit.Framework;
using UnityEngine.TestTools;

namespace Test.PlayModeTests.Windows
{
    /// <summary>
    /// UseCaseIcon: talked to, `Look for {Icon Gamepad/buttonSouth} on the wall.`, drawn whatever the player is holding.
    /// </summary>
    [PrebuildSetup("Test.PlayModeTests.Editor.UseCaseBundles")]
    internal sealed class WhenAMessageShowsAnIcon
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
        public IEnumerator ThenItIsDrawnInTheLine()
        {
            yield return UseCaseGame.EnterInEnglish(UseCaseField.WINDOWS, 28);
            yield return m_Input.Talk();
            yield return UseCaseDialogue.WaitFor("<noparse>Look for </noparse><sprite name=\"Gamepad/buttonSouth\"><noparse> on the wall.</noparse>");
            yield return UseCaseDialogue.Dismiss(m_Input);
        }
    }
}
