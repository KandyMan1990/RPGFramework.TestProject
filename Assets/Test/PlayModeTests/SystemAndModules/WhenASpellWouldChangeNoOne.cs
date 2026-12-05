using System.Collections;
using NUnit.Framework;
using UnityEngine.TestTools;

namespace Test.PlayModeTests.SystemAndModules
{
    /// <summary>
    /// A new playthrough at UseCaseItemUse, not talked to, every member's HP at its maximum: in the Magic menu, opened on
    /// the leader, Mend is chosen and cast on the leader.
    /// </summary>
    [PrebuildSetup("Test.PlayModeTests.Editor.UseCaseBundles")]
    internal sealed class WhenASpellWouldChangeNoOne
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
        public IEnumerator ThenNothingIsSpent()
        {
            yield return UseCaseGame.Enter(UseCaseField.SYSTEM, UseCaseItems.SPAWN);
            yield return UseCaseMenu.OpenMagicMenu(m_Input, UseCaseItems.LEADER);
            yield return UseCaseMenu.SubmitUntil(() => UseCaseMenu.FocusedMember == 0, "Mend chosen, the cursor on the leader");

            UseCaseMenu.Submit();

            yield return Wait.Seconds(0.5f);

            Assert.That(UseCaseSpells.MendLeft(), Is.EqualTo(UseCaseSpells.MEND_LEFT), "nothing paid for a Mend that healed no one");
        }
    }
}
