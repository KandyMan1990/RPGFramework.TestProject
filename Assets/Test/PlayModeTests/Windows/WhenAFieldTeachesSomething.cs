using System.Collections;
using NUnit.Framework;
using RPGFramework.Localisation;
using UnityEngine.InputSystem;
using UnityEngine.TestTools;

namespace Test.PlayModeTests.Windows
{
    /// <summary>
    /// UseCaseCodexPage, from spawn point 37 of UseCaseWindows: talked to, `GET_CODEX_STATE Shops` and, while that is 0,
    /// `OPEN_MENU Codex Shops`. The tutorial is shown by itself the first time only, and is in the codex from then on.
    /// </summary>
    [PrebuildSetup("Test.PlayModeTests.Editor.UseCaseBundles")]
    internal sealed class WhenAFieldTeachesSomething
    {
        private const int    SPAWN     = 37;
        private const string TUTORIALS = "Tutorials";
        private const string SHOPS     = "Tutorials/Shops";
        private const byte   KNOWN     = 1;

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
        public IEnumerator ThenThePageIsShownAlone()
        {
            yield return BeTaught();

            Assert.That(UseCaseMenu.IsReadAlone, "the tutorial shown without the codex's categories and list");

            yield return UseCaseGame.CloseMenu(m_Input);
        }

        [UnityTest]
        public IEnumerator ThenCancelReturnsToTheField()
        {
            yield return BeTaught();

            // Pressed until it leaves the page, as a menu takes no key until its screen has faded in, and no more after: were
            // the codex's list behind the page, the menu would stay open on it.
            yield return UseCaseMenu.TapUntil(m_Input, m_Input.Keyboard.escapeKey, () => !UseCaseMenu.IsReadAlone, "Cancel left the page");
            yield return Wait.Until(() => !UseCaseGame.IsMenuOpen, 5f, "leaving the page left the menu");
        }

        [UnityTest]
        public IEnumerator ThenConfirmAtItsEndReturnsToTheField()
        {
            yield return BeTaught();
            yield return UseCaseMenu.SubmitUntil(() => !UseCaseGame.IsMenuOpen, "Confirm read the page to its end and left the menu");
        }

        [UnityTest]
        public IEnumerator ThenItIsNotShownAgain()
        {
            yield return BeTaught();

            Assert.That(UseCaseGame.ReadByte(UseCaseProject.CODEX_STATE), Is.EqualTo(0), "the script found the tutorial not yet known");

            InputAction confirm = UseCaseGame.Action(UseCaseProject.CONFIRM);

            yield return UseCaseGame.CloseMenu(m_Input);
            yield return Wait.Until(() => confirm.enabled, 5f, "the field took the player's input again");
            yield return m_Input.Talk();
            yield return Wait.Until(() => UseCaseGame.ReadByte(UseCaseProject.CODEX_STATE) == KNOWN, 5f, "the script found the tutorial known");
            yield return Wait.Seconds(0.5f);

            Assert.That(UseCaseGame.IsMenuOpen, Is.False, "the tutorial shown a second time");
        }

        [UnityTest]
        public IEnumerator ThenItIsInTheCodex()
        {
            yield return BeTaught();
            yield return UseCaseGame.CloseMenu(m_Input);
            yield return UseCaseMenu.OpenCodex(m_Input, TUTORIALS);
            yield return UseCaseMenu.ReadEntry();

            Assert.That(UseCaseMenu.ReadTitle, Is.EqualTo(Text(SHOPS)), "the only tutorial listed the one taught");

            yield return UseCaseGame.CloseMenu(m_Input);
        }

        private IEnumerator BeTaught()
        {
            yield return UseCaseGame.Enter(UseCaseField.WINDOWS, SPAWN);
            yield return m_Input.Talk();
            yield return Wait.Until(() => UseCaseGame.IsMenuOpen && UseCaseMenu.ReadTitle == Text(SHOPS), 5f, "the tutorial opened");
        }

        private static string Text(string key) => UseCaseGame.Resolve<ILocalisationService>().Get(key);
    }
}
