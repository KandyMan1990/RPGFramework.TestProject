using System.Collections;
using NUnit.Framework;
using RPGFramework.Menu.UI;
using UnityEngine.TestTools;

namespace Test.PlayModeTests.SystemAndModules
{
    /// <summary>
    /// A new playthrough at UseCaseItemUse, not talked to: in the Equip menu, opened on the leader, the weapon slot is
    /// chosen, the cursor landing on the IronSword, which is tried on the leader.
    /// </summary>
    [PrebuildSetup("Test.PlayModeTests.Editor.UseCaseBundles")]
    internal sealed class WhenACandidateIsFocused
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
        public IEnumerator ThenTheRaisedAttackShows()
        {
            yield return TryOnTheIronSword();

            PartyMemberNumberChange attack = UseCaseMenu.ShownChange(UseCaseEquipment.ATTACK_FIELD);
            string                  shown  = attack.text;
            bool                    raised = attack.ClassListContains(UseCaseEquipment.RAISED);

            yield return UseCaseGame.CloseMenu(m_Input);

            Assert.That(shown, Is.EqualTo(UseCaseEquipment.RAISED_ATTACK.ToString()), "the Attack the IronSword would give shown");
            Assert.That(raised, Is.True, "the Attack shown marked raised");
        }

        [UnityTest]
        public IEnumerator ThenNothingHasChanged()
        {
            yield return TryOnTheIronSword();

            bool bronze = UseCaseEquipment.IsWorn(UseCaseEquipment.WEAPON, UseCaseEquipment.BRONZE_SWORD);
            int  attack = UseCaseEquipment.Attack();

            yield return UseCaseGame.CloseMenu(m_Input);

            Assert.That(bronze, Is.True, "the leader still in the BronzeSword while the IronSword is tried on");
            Assert.That(attack, Is.EqualTo(UseCaseEquipment.ATTACK), "the leader's Attack unchanged while the IronSword is tried on");
        }

        private IEnumerator TryOnTheIronSword()
        {
            yield return UseCaseEquipment.Enter(m_Input);
            yield return UseCaseMenu.FocusEquipCandidate(0);
            yield return Wait.Until(() => UseCaseMenu.ShownChange(UseCaseEquipment.ATTACK_FIELD).ClassListContains(UseCaseEquipment.RAISED), 5f, "the IronSword tried on");
        }
    }
}
