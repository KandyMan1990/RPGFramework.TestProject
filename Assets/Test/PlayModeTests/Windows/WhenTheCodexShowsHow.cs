using System.Collections;
using NUnit.Framework;
using RPGFramework.Localisation;
using UnityEngine.TestTools;

namespace Test.PlayModeTests.Windows
{
    /// <summary>
    /// The Codex's page on equipping, known from the start of the test, which the tutorial Equipping belongs to: a text, then
    /// a line that plays it. The page on shops, which UseCaseCodexPage shows by itself, has Buying.
    /// </summary>
    [PrebuildSetup("Test.PlayModeTests.Editor.UseCaseBundles")]
    internal sealed class WhenTheCodexShowsHow
    {
        private const string TUTORIALS   = "Tutorials";
        private const string EQUIPPING   = "Tutorials/Equipping";
        private const string SHOW_ME_HOW = "CodexMenu/ShowMeHow";
        private const byte   KNOWN       = 1;

        // UseCaseCodexPage, and the page it shows.
        private const int    SHOPS_SPAWN = 37;
        private const string SHOPS       = "Tutorials/Shops";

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
        public IEnumerator ThenThePageEndsWithTheLine()
        {
            yield return ReadEquipping();

            Assert.That(UseCaseMenu.ChosenLink, Is.EqualTo(Text(SHOW_ME_HOW)), "the line chosen, as the page's only link");

            yield return UseCaseGame.CloseMenu(m_Input);
        }

        [UnityTest]
        public IEnumerator ThenThePageIsReadAgainAfterwards()
        {
            yield return ReadEquipping();
            yield return PlayAndCancel(EQUIPPING);

            Assert.That(UseCaseMenu.ChosenLink, Is.EqualTo(Text(SHOW_ME_HOW)), "the line still chosen");

            yield return UseCaseGame.CloseMenu(m_Input);
        }

        [UnityTest]
        public IEnumerator ThenCancelThenLeavesThePage()
        {
            yield return ReadEquipping();
            yield return PlayAndCancel(EQUIPPING);
            yield return m_Input.Tap(m_Input.Keyboard.escapeKey);
            yield return Wait.Until(() => UseCaseMenu.FocusedEntryRow >= 0, 2f, "the cursor back on the list");

            yield return UseCaseGame.CloseMenu(m_Input);
        }

        [UnityTest]
        public IEnumerator ThenAPageShownAloneIsReadAgainToo()
        {
            yield return UseCaseGame.Enter(UseCaseField.WINDOWS, SHOPS_SPAWN);
            yield return m_Input.Talk();
            yield return Wait.Until(() => UseCaseGame.IsMenuOpen && UseCaseMenu.ReadTitle == Text(SHOPS) && UseCaseMenu.ChosenLink == Text(SHOW_ME_HOW), 5f, "the shops' page opened, its line chosen");
            // A menu takes no key until its screen has faded in, and a second Confirm would reach the menu the tutorial plays.
            yield return Wait.Seconds(1f);
            yield return PlayAndCancel(SHOPS);

            Assert.That(UseCaseMenu.IsReadAlone, "the page read without the codex's categories and list, as it was left");

            yield return UseCaseGame.CloseMenu(m_Input);
        }

        private IEnumerator ReadEquipping()
        {
            yield return UseCaseGame.Enter(UseCaseField.WINDOWS, UseCaseTutorials.SPAWN);

            UseCaseGame.WriteByte(UseCaseTutorials.ARRAY, UseCaseTutorials.ELEMENT, KNOWN);

            yield return UseCaseMenu.OpenCodex(m_Input, TUTORIALS);
            yield return UseCaseMenu.ReadEntry();
            yield return Wait.Until(() => UseCaseMenu.ReadTitle == Text(EQUIPPING) && UseCaseMenu.ChosenLink != null, 2f, "the page on equipping read, a line chosen");
        }

        // Submit once: another would reach the menu the tutorial plays, as the test sends it to whatever has the cursor.
        private IEnumerator PlayAndCancel(string page)
        {
            UseCaseMenu.Submit();

            yield return UseCaseTutorials.WaitForWords();
            yield return m_Input.Tap(m_Input.Keyboard.escapeKey);
            yield return Wait.Until(() => UseCaseMenu.ReadTitle == Text(page) && UseCaseMenu.ChosenLink != null, 8f, "the page read again, a line chosen");
            // Its screen fades in before the menu takes a key.
            yield return Wait.Seconds(1f);
        }

        private static string Text(string key) => UseCaseGame.Resolve<ILocalisationService>().Get(key);
    }
}
