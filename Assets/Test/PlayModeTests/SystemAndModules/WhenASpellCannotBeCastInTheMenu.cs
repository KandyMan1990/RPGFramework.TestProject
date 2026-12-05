using System.Collections;
using NUnit.Framework;
using UnityEngine.TestTools;

namespace Test.PlayModeTests.SystemAndModules
{
    /// <summary>
    /// A new playthrough at UseCaseItemUse, not talked to: in the Magic menu, opened on the leader, Ember, a battle's spell
    /// alone, is chosen.
    /// </summary>
    [PrebuildSetup("Test.PlayModeTests.Editor.UseCaseBundles")]
    internal sealed class WhenASpellCannotBeCastInTheMenu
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
        public IEnumerator ThenItIsRefused()
        {
            yield return UseCaseGame.Enter(UseCaseField.SYSTEM, UseCaseItems.SPAWN);
            yield return UseCaseMenu.OpenMagicMenu(m_Input, UseCaseItems.LEADER);
            yield return UseCaseMenu.FocusSpellRow(UseCaseSpells.EMBER_ROW);

            UseCaseMenu.Submit();

            yield return Wait.Seconds(0.5f);

            Assert.That(UseCaseMenu.FocusedSpellRow, Is.EqualTo(UseCaseSpells.EMBER_ROW), "the cursor still on Ember, no member chosen for it");
        }
    }
}
