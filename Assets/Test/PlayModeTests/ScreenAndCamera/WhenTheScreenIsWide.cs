using System.Collections;
using NUnit.Framework;
using UnityEngine.TestTools;

namespace Test.PlayModeTests.ScreenAndCamera
{
    /// <summary>An ultrawide screen, 21 by 9: the game drawn at 2560 by 1080.</summary>
    [PrebuildSetup("Test.PlayModeTests.Editor.UseCaseBundles")]
    internal sealed class WhenTheScreenIsWide
    {
        private UseCaseInput m_Input;
        private UseCaseShape m_Shape;

        [SetUp]
        public void SetUp()
        {
            m_Input = new UseCaseInput();
            m_Shape = new UseCaseShape(2560, 1080);
        }

        [TearDown]
        public void TearDown()
        {
            m_Shape.Restore();
            m_Input.TearDown();
        }

        [UnityTest]
        public IEnumerator ThenALineIsWhereItWasPlaced()
        {
            yield return m_Shape.CheckALine(m_Input);
        }

        [UnityTest]
        public IEnumerator ThenTheCountdownIsWhereItWasPlaced()
        {
            yield return m_Shape.CheckTheCountdown(m_Input);
        }

        [UnityTest]
        public IEnumerator ThenTheWordPauseIsInTheMiddle()
        {
            yield return m_Shape.CheckThePause(m_Input);
        }

        [UnityTest]
        public IEnumerator ThenAFadeCoversTheWholeScreen()
        {
            yield return m_Shape.CheckAFade(m_Input);
        }

        [UnityTest]
        public IEnumerator ThenTheShopsLastRowAndPageAreOnIt()
        {
            yield return m_Shape.CheckTheShop(m_Input);
        }
    }
}
