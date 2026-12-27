using System.Collections;
using NUnit.Framework;
using UnityEngine.AI;
using UnityEngine.TestTools;

namespace Test.PlayModeTests.Movement
{
    /// <summary>
    /// UseCaseMovementSurface left for UseCaseMovement, which has no ground of its own.
    /// </summary>
    [PrebuildSetup("Test.PlayModeTests.Editor.UseCaseBundles")]
    internal sealed class WhenAFieldWithASurfaceIsLeft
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
        public IEnumerator ThenTheNextFieldHasNone()
        {
            yield return UseCaseGame.Enter(UseCaseField.SURFACE, 0);

            Assert.That(NavMesh.CalculateTriangulation().vertices.Length, Is.GreaterThan(0), "the ground of the field with one");

            yield return UseCaseGame.Enter(UseCaseField.MOVEMENT, 0);
            yield return Wait.Until(() => UseCaseField.IsLoaded(UseCaseField.MOVEMENT), 5f, "the next field was the only one left");

            Assert.That(NavMesh.CalculateTriangulation().vertices.Length, Is.EqualTo(0), "what was left of it in the next");
        }
    }
}
