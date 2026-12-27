using System.Collections;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

namespace Test.PlayModeTests.Windows
{
    /// <summary>
    /// UseCaseNotice's two lines, asked for at once: three potions received, then a page added to the journal, each on
    /// screen for the game's `NoticeSeconds`, 3.
    /// </summary>
    [PrebuildSetup("Test.PlayModeTests.Editor.UseCaseBundles")]
    internal sealed class WhenTwoNoticesAreAskedFor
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
        public IEnumerator ThenTheSecondFollowsTheFirst()
        {
            yield return UseCaseGame.EnterInEnglish(UseCaseField.WINDOWS, SPAWN);
            yield return m_Input.Talk();
            yield return Wait.Until(() => UseCaseNotices.Shown == UseCaseNotices.RECEIVED, 5f, "the first shown");

            float shown = Time.realtimeSinceStartup;

            yield return Wait.Until(() => UseCaseNotices.Shown != UseCaseNotices.RECEIVED, 5f, "the first gone");

            Assert.That(Time.realtimeSinceStartup - shown, Is.InRange(2.5f, 3.5f), "the seconds the first was shown");
            Assert.That(UseCaseNotices.Shown, Does.StartWith(UseCaseNotices.JOURNAL), "the second in its place");

            yield return Wait.Until(() => UseCaseNotices.Shown == null, 5f, "the second gone, and nothing after it");
        }
    }
}
