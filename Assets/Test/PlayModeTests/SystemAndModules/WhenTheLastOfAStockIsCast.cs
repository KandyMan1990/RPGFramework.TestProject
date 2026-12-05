using System.Collections;
using NUnit.Framework;
using UnityEngine.TestTools;

namespace Test.PlayModeTests.SystemAndModules
{
    /// <summary>
    /// UseCaseItemUse: talked to, the leader's HP brought to 1; in the Magic menu, opened on the party's third member, the
    /// last of their Mends is cast on the leader.
    /// </summary>
    [PrebuildSetup("Test.PlayModeTests.Editor.UseCaseBundles")]
    internal sealed class WhenTheLastOfAStockIsCast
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
        public IEnumerator ThenThePlaceEmpties()
        {
            yield return UseCaseItems.Enter(m_Input);
            yield return UseCaseMenu.OpenMagicMenu(m_Input, UseCaseSpells.LAST_MEND);
            yield return UseCaseMenu.SubmitUntil(() => UseCaseMenu.FocusedMember == 0, "Mend chosen, the cursor on the leader");

            UseCaseMenu.Submit();

            yield return Wait.Until(() => UseCaseItems.Hp(UseCaseItems.LEADER) != 1, 5f, "Mend cast");

            Assert.That(UseCaseSpells.SpellIn(UseCaseSpells.LAST_MEND, UseCaseSpells.MEND_ROW), Is.EqualTo(0UL), "the place the last Mend was in emptied");
        }
    }
}
