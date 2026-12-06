using System.Collections;
using NUnit.Framework;
using UnityEngine.TestTools;

namespace Test.PlayModeTests.SystemAndModules
{
    /// <summary>
    /// A new playthrough at UseCaseItemUse, not talked to: in the Equip menu, opened on the leader, the IronSword, the one
    /// piece listed for the weapon slot, is put on in place of the BronzeSword.
    /// </summary>
    [PrebuildSetup("Test.PlayModeTests.Editor.UseCaseBundles")]
    internal sealed class WhenAWeaponIsEquipped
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
        public IEnumerator ThenTheMemberWearsIt()
        {
            yield return PutOnTheIronSword();

            Assert.That(UseCaseEquipment.IsWorn(UseCaseEquipment.WEAPON, UseCaseEquipment.IRON_SWORD), Is.True, "the leader wears the IronSword");
        }

        [UnityTest]
        public IEnumerator ThenTheOldOneIsBackInTheInventory()
        {
            yield return PutOnTheIronSword();

            Assert.That(UseCaseEquipment.Carried(UseCaseEquipment.BRONZE_SWORD), Is.EqualTo(1), "the BronzeSword carried again");
        }

        [UnityTest]
        public IEnumerator ThenTheirAttackRises()
        {
            yield return PutOnTheIronSword();

            Assert.That(UseCaseEquipment.Attack(), Is.EqualTo(UseCaseEquipment.RAISED_ATTACK), "the leader's Attack their level and the IronSword's 9");
        }

        private IEnumerator PutOnTheIronSword()
        {
            yield return UseCaseEquipment.Enter(m_Input);
            yield return UseCaseEquipment.PutOn(UseCaseEquipment.WEAPON, UseCaseEquipment.IRON_SWORD);
            yield return UseCaseGame.CloseMenu(m_Input);
        }
    }
}
