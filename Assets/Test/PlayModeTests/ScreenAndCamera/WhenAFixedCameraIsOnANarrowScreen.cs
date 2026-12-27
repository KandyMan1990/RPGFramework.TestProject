using System.Collections;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

namespace Test.PlayModeTests.ScreenAndCamera
{
    /// <summary>A field seen through a fixed camera, framed at 16 by 9, its window then made 4 by 3.</summary>
    [PrebuildSetup("Test.PlayModeTests.Editor.UseCaseBundles")]
    internal sealed class WhenAFixedCameraIsOnANarrowScreen
    {
        private const float DEPTH = 10f;

        private UseCaseInput m_Input;
        private UseCaseShape m_Shape;

        [SetUp]
        public void SetUp()
        {
            m_Input = new UseCaseInput();
            m_Shape = new UseCaseShape(1920, 1080);
        }

        [TearDown]
        public void TearDown()
        {
            m_Shape.Restore();
            m_Input.TearDown();
        }

        [UnityTest]
        public IEnumerator ThenTheWholePictureIsSeen()
        {
            yield return m_Shape.Enter(UseCaseField.WINDOWS, 9);

            Vector3 lowest  = UseCaseScreen.View().ViewportToWorldPoint(new Vector3(0f, 0f, DEPTH));
            Vector3 highest = UseCaseScreen.View().ViewportToWorldPoint(new Vector3(1f, 1f, DEPTH));

            yield return m_Shape.Resize(1024, 768);

            Vector3 lowestSeen  = UseCaseScreen.View().WorldToViewportPoint(lowest);
            Vector3 highestSeen = UseCaseScreen.View().WorldToViewportPoint(highest);

            Assert.That(lowestSeen.x,  Is.EqualTo(0f).Within(0.002f), "the picture's left at the screen's");
            Assert.That(highestSeen.x, Is.EqualTo(1f).Within(0.002f), "the picture's right at the screen's");
            Assert.That(lowestSeen.y,  Is.EqualTo(0.125f).Within(0.002f), "more seen below the picture");
            Assert.That(highestSeen.y, Is.EqualTo(0.875f).Within(0.002f), "more seen above the picture");
        }

        [UnityTest]
        public IEnumerator ThenAWindowIsOverWhatItWasPlacedBy()
        {
            yield return m_Shape.Enter(UseCaseField.WINDOWS, 9);

            Vector3 player = UseCaseMovement.Body("Player0").position;
            Vector2 before = m_Shape.PlaceOf(player);

            yield return m_Shape.Resize(1024, 768);

            Vector2 after = m_Shape.PlaceOf(player);

            Assert.That((after - before).magnitude, Is.LessThan(2f), $"the player at {after} of the frame, at {before} on a screen of 16 by 9");
        }
    }
}
