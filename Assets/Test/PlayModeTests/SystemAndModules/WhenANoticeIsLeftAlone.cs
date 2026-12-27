using System.Collections;
using NUnit.Framework;
using UnityEngine.TestTools;

namespace Test.PlayModeTests.SystemAndModules
{
    /// <summary>
    /// UseCaseItemUse: talked to; in the Item menu, its notices given a second, an Ironwort is used on the leader and nothing
    /// is pressed.
    /// </summary>
    [PrebuildSetup("Test.PlayModeTests.Editor.UseCaseBundles")]
    internal sealed class WhenANoticeIsLeftAlone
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
        public IEnumerator ThenItClosesByItself()
        {
            yield return UseCaseItems.ChooseIronwort(m_Input);

            UseCaseMenu.SetNoticeSeconds(1f);

            yield return UseCaseItems.UseIronwort();
            yield return Wait.Until(() => UseCaseMenu.ShownNotice == null, 3f, "the notice closed by itself");

            Assert.That(UseCaseMenu.FocusedMember, Is.EqualTo(0), "the cursor back on the leader");
        }
    }
}
