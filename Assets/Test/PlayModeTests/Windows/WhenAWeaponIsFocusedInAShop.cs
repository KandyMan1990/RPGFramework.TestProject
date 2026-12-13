using System.Collections;
using NUnit.Framework;
using RPGFramework.Menu.UI;
using UnityEngine.TestTools;

namespace Test.PlayModeTests.Windows
{
    /// <summary>
    /// UseCaseArmoury: the cursor on the IronSword in Buy, which the leader, in a BronzeSword, can wear and the second member
    /// cannot.
    /// </summary>
    [PrebuildSetup("Test.PlayModeTests.Editor.UseCaseBundles")]
    internal sealed class WhenAWeaponIsFocusedInAShop
    {
        private const int SECOND = 1;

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
        public IEnumerator ThenTheLeadersAttackShowsTheChange()
        {
            yield return FocusTheIronSword();

            PartyMemberNumberChange attack = UseCaseShops.ShownChange(UseCaseItems.LEADER, UseCaseEquipment.ATTACK_FIELD);
            string                  shown  = attack.text;
            bool                    raised = attack.ClassListContains(UseCaseEquipment.RAISED);

            yield return UseCaseShops.Leave(m_Input);

            Assert.That(shown, Is.EqualTo(UseCaseEquipment.RAISED_ATTACK.ToString()), "the Attack the IronSword would give the leader shown");
            Assert.That(raised, Is.True, "the Attack shown marked raised");
        }

        [UnityTest]
        public IEnumerator ThenAMemberWhoCannotWearItIsGreyed()
        {
            yield return FocusTheIronSword();

            bool leader = UseCaseShops.CannotHave(UseCaseItems.LEADER);
            bool second = UseCaseShops.CannotHave(SECOND);

            yield return UseCaseShops.Leave(m_Input);

            Assert.That(second, Is.True, "the second member greyed");
            Assert.That(leader, Is.False, "the leader greyed");
        }

        [UnityTest]
        public IEnumerator ThenNothingIsWorn()
        {
            yield return FocusTheIronSword();

            bool bronze = UseCaseEquipment.IsWorn(UseCaseEquipment.WEAPON, UseCaseEquipment.BRONZE_SWORD);
            int  attack = UseCaseEquipment.Attack();

            yield return UseCaseShops.Leave(m_Input);

            Assert.That(bronze, Is.True, "the leader still in the BronzeSword while the IronSword is tried on");
            Assert.That(attack, Is.EqualTo(UseCaseEquipment.ATTACK), "the leader's Attack unchanged while the IronSword is tried on");
        }

        private IEnumerator FocusTheIronSword()
        {
            yield return UseCaseShops.EnterArmoury(m_Input);
            yield return UseCaseShops.FocusRow(UseCaseShops.IRON_SWORD_ROW);
        }
    }
}
