using System.Collections;
using NUnit.Framework;
using RPGFramework.Localisation;
using UnityEngine.TestTools;
using UnityEngine.UIElements;

namespace Test.PlayModeTests.Windows
{
    /// <summary>
    /// The Codex's Tutorials: the Basics, known from the start of the test, a text and a link to each of the other two,
    /// Moving known too and Shops as each test has it. Read, its links lead to their entries and Cancel back.
    /// </summary>
    [PrebuildSetup("Test.PlayModeTests.Editor.UseCaseBundles")]
    internal sealed class WhenATutorialLeadsToAnother
    {
        private const int    SPAWN     = 19;
        private const string TUTORIALS = "Tutorials";
        private const string ARRAY     = "CodexTutorials";
        private const byte   KNOWN     = 1;

        private const int BASICS_ELEMENT = 0;
        private const int MOVING_ELEMENT = 1;
        private const int SHOPS_ELEMENT  = 2;

        private const string BASICS = "Tutorials/Basics";
        private const string MOVING = "Tutorials/Moving";
        private const string SHOPS  = "Tutorials/Shops";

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
        public IEnumerator ThenItsFirstLinkIsChosen()
        {
            yield return ReadBasics(true);

            Assert.That(UseCaseMenu.ChosenLink, Is.EqualTo(Text(MOVING)), "the page opened with its first link chosen");

            yield return UseCaseGame.CloseMenu(m_Input);
        }

        [UnityTest]
        public IEnumerator ThenTheLinksEntryIsRead()
        {
            yield return ReadBasics(true);
            yield return UseCaseMenu.SubmitUntil(() => UseCaseMenu.ReadTitle != Text(BASICS), "the link followed");

            Assert.That(UseCaseMenu.ReadTitle, Is.EqualTo(Text(MOVING)), "the entry the link leads to read");

            yield return UseCaseGame.CloseMenu(m_Input);
        }

        [UnityTest]
        public IEnumerator ThenCancelGoesBackToTheLinkFollowed()
        {
            yield return FollowTheSecondLink();
            yield return m_Input.Tap(m_Input.Keyboard.escapeKey);
            yield return Wait.Until(() => UseCaseMenu.ReadTitle == Text(BASICS) && UseCaseMenu.ChosenLink != null, 2f, "the Basics read again, a link chosen");

            Assert.That(UseCaseMenu.ChosenLink, Is.EqualTo(Text(SHOPS)), "the link followed chosen again");

            yield return UseCaseGame.CloseMenu(m_Input);
        }

        [UnityTest]
        public IEnumerator ThenCancelAgainGoesToTheBasicsRow()
        {
            yield return FollowTheSecondLink();
            yield return m_Input.Tap(m_Input.Keyboard.escapeKey);
            yield return Wait.Until(() => UseCaseMenu.ReadTitle == Text(BASICS), 2f, "the Basics read again");
            yield return m_Input.Tap(m_Input.Keyboard.escapeKey);
            yield return Wait.Until(() => UseCaseMenu.FocusedEntryRow >= 0, 2f, "the cursor back on the list");

            Assert.That(UseCaseMenu.FocusedEntryRow, Is.EqualTo(BASICS_ELEMENT), "the row the player began to read from");

            yield return UseCaseGame.CloseMenu(m_Input);
        }

        [UnityTest]
        public IEnumerator ThenAnEntryNotKnownHasNoLink()
        {
            yield return ReadBasics(false);

            Assert.That(UseCaseMenu.ShownParagraphs, Is.EqualTo(2), "the Basics' text and the link to Moving, none to Shops");

            yield return UseCaseGame.CloseMenu(m_Input);
        }

        private IEnumerator FollowTheSecondLink()
        {
            yield return ReadBasics(true);
            yield return UseCaseMenu.MoveUntil(NavigationMoveEvent.Direction.Down, () => UseCaseMenu.ChosenLink == Text(SHOPS), "the cursor reached the second link");
            yield return UseCaseMenu.SubmitUntil(() => UseCaseMenu.ReadTitle == Text(SHOPS), "the link followed");
        }

        private IEnumerator ReadBasics(bool shopsKnown)
        {
            yield return UseCaseGame.Enter(UseCaseField.WINDOWS, SPAWN);

            UseCaseGame.WriteByte(ARRAY, BASICS_ELEMENT, KNOWN);
            UseCaseGame.WriteByte(ARRAY, MOVING_ELEMENT, KNOWN);
            UseCaseGame.WriteByte(ARRAY, SHOPS_ELEMENT,  shopsKnown ? KNOWN : (byte)0);

            yield return UseCaseMenu.OpenCodex(m_Input, TUTORIALS);
            yield return UseCaseMenu.ReadEntry();
            yield return Wait.Until(() => UseCaseMenu.ChosenLink != null, 2f, "a link chosen");
        }

        private static string Text(string key) => UseCaseGame.Resolve<ILocalisationService>().Get(key);
    }
}
