using System.Collections;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;
using UnityEngine.UIElements;

namespace Test.PlayModeTests.ScreenAndCamera
{
    /// <summary>
    /// UseCaseCamera on a screen of 21 by 9: talked to, `SET_CAMERA 1 0 0`, a cut from the follow camera, which shows more to
    /// the sides, to the fixed one, whose Keep Shape is on.
    /// </summary>
    [PrebuildSetup("Test.PlayModeTests.Editor.UseCaseBundles")]
    internal sealed class WhenACameraKeepsItsShape
    {
        private const int   SPAWN = 7;
        private const float SHAPE = 16f / 9f;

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
        public IEnumerator ThenItsPictureIsTheShapeItWasFramedIn()
        {
            yield return LookThroughIt();

            Assert.That(UseCaseScreen.View().aspect, Is.EqualTo(SHAPE).Within(0.002f), "the picture's shape");
        }

        [UnityTest]
        public IEnumerator ThenABarIsAtEachSide()
        {
            yield return LookThroughIt();

            Rect left  = Bar(0);
            Rect right = Bar(1);

            Assert.That(left,  Is.EqualTo(new Rect(0f,    0f, 320f, 1080f)), "the bar at the left");
            Assert.That(right, Is.EqualTo(new Rect(2240f, 0f, 320f, 1080f)), "the bar at the right");
        }

        [UnityTest]
        public IEnumerator ThenTheBarsAreGoneThroughAnotherCamera()
        {
            yield return LookThroughIt();
            yield return m_Shape.Enter(UseCaseField.SCREEN, SPAWN);

            Assert.That(UseCaseScreen.View().rect, Is.EqualTo(new Rect(0f, 0f, 1f, 1f)), "the follow camera's picture over the whole screen");
            Assert.That(Bar(0).height, Is.Zero, "the first bar");
            Assert.That(Bar(1).height, Is.Zero, "the second bar");
        }

        private IEnumerator LookThroughIt()
        {
            yield return m_Shape.Enter(UseCaseField.SCREEN, SPAWN);

            Vector3 fixedCamera = UseCaseScreen.Find(UseCaseField.Loaded().transform, "Fixed Camera").transform.position;

            yield return m_Input.Talk();
            yield return Wait.Until(() => (UseCaseScreen.View().transform.position - fixedCamera).magnitude < 0.01f, 2f, "the view through the fixed camera");
            yield return null;
        }

        private static Rect Bar(int index)
        {
            VisualElement bars = UseCaseUI.Find("PictureBars");

            return bars[index].worldBound;
        }
    }
}
