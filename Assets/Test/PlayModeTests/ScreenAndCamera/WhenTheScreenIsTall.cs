using System.Collections;
using NUnit.Framework;
using UnityEngine.TestTools;

namespace Test.PlayModeTests.ScreenAndCamera
{
    /// <summary>An old monitor's screen, 4 by 3: the game drawn at 1024 by 768.</summary>
    [PrebuildSetup("Test.PlayModeTests.Editor.UseCaseBundles")]
    internal sealed class WhenTheScreenIsTall
    {
        private UseCaseInput m_Input;
        private UseCaseShape m_Shape;

        [SetUp]
        public void SetUp()
        {
            m_Input = new UseCaseInput();
            m_Shape = new UseCaseShape(1024, 768);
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
