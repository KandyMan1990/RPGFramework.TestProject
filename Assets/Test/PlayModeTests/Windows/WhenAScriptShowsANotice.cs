using System.Collections;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

namespace Test.PlayModeTests.Windows
{
    /// <summary>
    /// UseCaseNotice, from spawn point 39 of UseCaseWindows: talked to, `ADD_ITEM Potion 3` and `SHOW_NOTICE` naming the
    /// potion and how many, then a journal page and a line for it.
    /// </summary>
    [PrebuildSetup("Test.PlayModeTests.Editor.UseCaseBundles")]
    internal sealed class WhenAScriptShowsANotice
    {
        private const int SPAWN = 39;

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
        public IEnumerator ThenItSaysWhatWasReceived()
        {
            yield return Talk();

            Assert.That(UseCaseNotices.Shown, Is.EqualTo(UseCaseNotices.RECEIVED));
        }

        [UnityTest]
        public IEnumerator ThenThePlayerWalksOnUnderIt()
        {
            yield return Talk();

            Transform player = UseCaseMovement.Body("Player0");
            Vector3   stood  = player.position;

            m_Input.Hold(m_Input.Keyboard.dKey);

            yield return Wait.Until(() => UseCaseMovement.Apart(player, stood) > 0.5f, 2f, "the player walked");

            m_Input.Release(m_Input.Keyboard.dKey);

            Assert.That(UseCaseNotices.Shown, Is.EqualTo(UseCaseNotices.RECEIVED), "the line still there as the player walked");
        }

        private IEnumerator Talk()
        {
            yield return UseCaseGame.EnterInEnglish(UseCaseField.WINDOWS, SPAWN);
            yield return m_Input.Talk();
            yield return Wait.Until(() => UseCaseNotices.Shown != null, 5f, "a line shown");
        }
    }
}
