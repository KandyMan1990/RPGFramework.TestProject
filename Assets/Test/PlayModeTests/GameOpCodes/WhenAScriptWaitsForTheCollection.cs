using System.Collections;
using NUnit.Framework;
using UnityEngine.TestTools;

namespace Test.PlayModeTests.GameOpCodes
{
    /// <summary>
    /// UseCaseCollectionWait, by itself as the field loads: the game's `COUNT_IN_COLLECTION` asked each frame until it answers
    /// three, `YIELD` between, while UseCaseCollect adds one and then two more with the game's `ADD_TO_COLLECTION`; then
    /// `ADD_TO_COLLECTION 1 1`.
    /// </summary>
    [PrebuildSetup("Test.PlayModeTests.Editor.UseCaseBundles")]
    internal sealed class WhenAScriptWaitsForTheCollection
    {
        private const string COUNT      = "TestCollectionCount";
        private const string COLLECTION = "TestCollection";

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
        public IEnumerator ThenItGoesOnOnceThereAreThree()
        {
            yield return UseCaseGame.Enter(UseCaseField.GAME_OPCODES, 0);

            Assert.That(UseCaseGame.ReadInt(COUNT), Is.LessThan(3), "still collecting as the player takes over");
            Assert.That(UseCaseGame.ReadByte(COLLECTION, 1), Is.EqualTo(0), "the script is still waiting");

            yield return Wait.Until(() => UseCaseGame.ReadByte(COLLECTION, 1) == 1, 5f, "the script went on");

            Assert.That(UseCaseGame.ReadInt(COUNT), Is.EqualTo(3), "the answer it went on at");
        }
    }
}
