using System.Collections;
using NUnit.Framework;
using UnityEngine.TestTools;

namespace Test.PlayModeTests.Windows
{
    /// <summary>
    /// UseCaseMarkPage: talked to, the player locked and "Listen.", then on a page of its own "Do you hear {Mark Bell}the
    /// bell?", shown without waiting, `WAIT_FOR_DIALOGUE_MARK`, then `ADD_MONEY 1`.
    /// </summary>
    [PrebuildSetup("Test.PlayModeTests.Editor.UseCaseBundles")]
    internal sealed class WhenAMarkIsOnTheNextPage
    {
        private const int SPAWN = 33;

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
        public IEnumerator ThenTheScriptWaitsForThePlayerToTurnToIt()
        {
            yield return UseCaseGame.EnterInEnglish(UseCaseField.WINDOWS, SPAWN);

            uint before = UseCaseGame.ReadUint("Money");

            yield return m_Input.Talk();
            yield return UseCaseDialogue.WaitFor("Listen.");
            yield return Wait.Seconds(1.5f);

            Assert.That(UseCaseGame.ReadUint("Money"), Is.EqualTo(before), "the script went on with the first page typed and the mark on the second");

            yield return UseCaseDialogue.TurnTo(m_Input, "Do you hear the bell?");
            yield return Wait.Until(() => UseCaseGame.ReadUint("Money") == before + 1, 3f, "the script went on as the second page typed past the mark");
            yield return UseCaseDialogue.Dismiss(m_Input);
        }
    }
}
