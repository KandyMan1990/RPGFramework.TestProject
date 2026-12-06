using System.Collections;
using NUnit.Framework;
using UnityEngine.TestTools;

namespace Test.PlayModeTests.SystemAndModules
{
    /// <summary>
    /// A new playthrough at UseCaseItemUse, not talked to: the Equip menu opened on the leader lists for the weapon slot
    /// what the leader may wear of what is carried, the IronSword and the OakRod, which the second member's character alone
    /// may wear.
    /// </summary>
    [PrebuildSetup("Test.PlayModeTests.Editor.UseCaseBundles")]
    internal sealed class WhenAMemberCannotWearAPiece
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
        public IEnumerator ThenItIsNotListed()
        {
            yield return UseCaseEquipment.Enter(m_Input);

            int listed = UseCaseMenu.ListedPieces;

            yield return UseCaseGame.CloseMenu(m_Input);

            Assert.That(listed, Is.EqualTo(1), "the IronSword alone listed for the leader's weapon, not the OakRod");
        }
    }
}
