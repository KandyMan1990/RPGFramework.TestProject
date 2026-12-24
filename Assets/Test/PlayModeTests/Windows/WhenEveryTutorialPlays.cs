using System.Collections;
using NUnit.Framework;
using UnityEngine.TestTools;

namespace Test.PlayModeTests.Windows
{
    /// <summary>
    /// Every tutorial in the Tutorial Database played over a field, so a menu that has changed since one was written fails
    /// here: a tutorial that cannot go where it is told, or whose steps do not end as its menus do, logs an error in the
    /// editor, which fails the test.
    /// </summary>
    [PrebuildSetup("Test.PlayModeTests.Editor.UseCaseBundles")]
    internal sealed class WhenEveryTutorialPlays
    {
        private static string[] Tutorials => UseCaseTutorials.Names();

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
        public IEnumerator ThenItEndsBackInTheField([ValueSource(nameof(Tutorials))] string tutorial)
        {
            yield return UseCaseGame.Enter(UseCaseField.WINDOWS, UseCaseTutorials.SPAWN);

            uint money = UseCaseTutorials.Money;

            yield return UseCaseTutorials.Run(tutorial);
            yield return UseCaseTutorials.WatchToTheEnd(m_Input);

            Assert.That(UseCaseTutorials.Money, Is.EqualTo(money), "the playthrough's money again");
        }
    }
}
