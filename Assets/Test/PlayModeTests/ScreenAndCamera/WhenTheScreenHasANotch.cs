using System.Collections;
using NUnit.Framework;
using UnityEngine.TestTools;

namespace Test.PlayModeTests.ScreenAndCamera
{
    /// <summary>
    /// A phone held sideways, its notch down the left: 2048 by 1080, the notch 128 of it, which leaves just the size the layouts
    /// are made for.
    /// </summary>
    [PrebuildSetup("Test.PlayModeTests.Editor.UseCaseBundles")]
    internal sealed class WhenTheScreenHasANotch
    {
        private UseCaseInput m_Input;
        private UseCaseShape m_Shape;

        [SetUp]
        public void SetUp()
        {
            m_Input = new UseCaseInput();
            m_Shape = new UseCaseShape(2048, 1080, true);
        }

        [TearDown]
        public void TearDown()
        {
            m_Shape.Restore();
            m_Input.TearDown();
        }

        [UnityTest]
        public IEnumerator ThenALineIsClearOfIt()
        {
            yield return m_Shape.CheckALine(m_Input);
        }

        [UnityTest]
        public IEnumerator ThenTheShopIsClearOfIt()
        {
            yield return m_Shape.CheckTheShop(m_Input);
        }

        [UnityTest]
        public IEnumerator ThenAFadeCoversTheWholeScreen()
        {
            yield return m_Shape.CheckAFade(m_Input);
        }
    }
}
