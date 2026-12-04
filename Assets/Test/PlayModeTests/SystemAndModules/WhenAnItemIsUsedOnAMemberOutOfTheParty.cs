using System.Collections;
using NUnit.Framework;
using UnityEngine.TestTools;
using UnityEngine.UIElements;

namespace Test.PlayModeTests.SystemAndModules
{
    /// <summary>
    /// UseCaseItemUse: talked to, the unjoined character joined, out of the party, its HP brought to 1; in the Item menu a
    /// Potion is chosen, the cursor moved down the members to that character, and used.
    /// </summary>
    [PrebuildSetup("Test.PlayModeTests.Editor.UseCaseBundles")]
    internal sealed class WhenAnItemIsUsedOnAMemberOutOfTheParty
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
        public IEnumerator ThenTheMemberIsHealed()
        {
            yield return UseCaseItems.Enter(m_Input);
            yield return UseCaseMenu.OpenItemMenu(m_Input);
            yield return UseCaseMenu.SubmitUntil(() => UseCaseMenu.FocusedMember >= 0, "the Potion chosen");
            yield return UseCaseMenu.MoveUntil(NavigationMoveEvent.Direction.Down, () => UseCaseMenu.FocusedMember == UseCaseProject.RESERVE_PLACE, "the cursor reached the member out of the party");

            UseCaseMenu.Submit();

            yield return Wait.Until(() => UseCaseItems.Hp(UseCaseProject.RESERVE_RECORD) == UseCaseItems.HEALED, 5f, "the member out of the party healed by the Potion's 50");
        }
    }
}
