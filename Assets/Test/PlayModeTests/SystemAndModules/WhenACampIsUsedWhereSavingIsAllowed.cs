using System.Collections;
using NUnit.Framework;
using RPGFramework.Core.Memory;
using UnityEngine.TestTools;
using UnityEngine.UIElements;

namespace Test.PlayModeTests.SystemAndModules
{
    /// <summary>
    /// UseCaseItemUse: talked to, two members' HP brought to 1, then saving allowed, as a save point allows it; in the
    /// Item menu the Tent is chosen and used on the whole party.
    /// </summary>
    [PrebuildSetup("Test.PlayModeTests.Editor.UseCaseBundles")]
    internal sealed class WhenACampIsUsedWhereSavingIsAllowed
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
        public IEnumerator ThenEveryMemberIsRestored()
        {
            yield return UseCaseItems.Enter(m_Input);

            UseCaseGame.WriteBool(CoreVariables.SAVE_ENABLED, true);

            yield return UseCaseMenu.OpenItemMenu(m_Input);
            yield return UseCaseMenu.MoveUntil(NavigationMoveEvent.Direction.Down, () => UseCaseMenu.FocusedItemRow == UseCaseItems.TENT_ROW, "the cursor reached the Tent");
            yield return UseCaseMenu.SubmitUntil(() => UseCaseMenu.FocusedMember >= 0, "the Tent chosen, the whole party its target");

            UseCaseMenu.Submit();

            yield return Wait.Until(() => UseCaseItems.Hp(UseCaseItems.LEADER) == UseCaseItems.FULL, 5f, "the Tent used, the leader restored");

            Assert.That(UseCaseItems.Hp(UseCaseProject.RESERVE_RECORD), Is.EqualTo(UseCaseItems.FULL), "the member out of the party restored with the leader");
        }
    }
}
