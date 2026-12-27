using System.Collections;
using NUnit.Framework;
using UnityEngine.TestTools;

namespace Test.PlayModeTests.Windows
{
    /// <summary>
    /// The menu opened a second into UseCaseNotice's first line, which the game shows for 3, and kept open for longer than
    /// the line had left.
    /// </summary>
    [PrebuildSetup("Test.PlayModeTests.Editor.UseCaseBundles")]
    internal sealed class WhenAMenuIsOpenedOverANotice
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
        public IEnumerator ThenItIsHiddenAndComesBackWithTheTimeItHadLeft()
        {
            yield return UseCaseGame.EnterInEnglish(UseCaseField.WINDOWS, SPAWN);
            yield return m_Input.Talk();
            yield return Wait.Until(() => UseCaseNotices.Shown == UseCaseNotices.RECEIVED, 5f, "the line shown");
            yield return Wait.Seconds(1f);
            yield return m_Input.Tap(m_Input.Keyboard.qKey);
            yield return Wait.Until(() => UseCaseGame.IsMenuOpen, 5f, "the menu opened");

            Assert.That(UseCaseNotices.Shown, Is.Null, "the field's line shown under the menu");

            yield return Wait.Seconds(3f);
            yield return UseCaseGame.CloseMenu(m_Input);
            yield return Wait.Until(() => UseCaseNotices.Shown != null, 5f, "a line back once the menu closed");

            Assert.That(UseCaseNotices.Shown, Is.EqualTo(UseCaseNotices.RECEIVED), "the line there was, its time held");

            yield return Wait.Until(() => UseCaseNotices.Shown != UseCaseNotices.RECEIVED, 3f, "the rest of its time run out");
        }
    }
}
