using System.Collections;
using NUnit.Framework;
using UnityEngine.TestTools;

namespace Test.PlayModeTests.SystemAndModules
{
    /// <summary>
    /// UseCaseDress: talked to, a second IronSword given and the leader undressed, then `OPTIMISE_EQUIPMENT` for them and
    /// `GET_EQUIPMENT_COUNT` for the IronSwords carried.
    /// </summary>
    [PrebuildSetup("Test.PlayModeTests.Editor.UseCaseBundles")]
    internal sealed class WhenAScriptDressesTheLeader
    {
        private const int SPAWN = 9;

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
        public IEnumerator ThenTheyWearTheBestThereIs()
        {
            yield return Talk();

            Assert.That(UseCaseEquipment.IsWorn(UseCaseEquipment.WEAPON,    UseCaseEquipment.IRON_SWORD), Is.True, "the IronSword on, and not the BronzeSword they wore");
            Assert.That(UseCaseEquipment.IsWorn(UseCaseEquipment.ARMOUR,    UseCaseEquipment.CHAIN_MAIL), Is.True, "the ChainMail on, and not the LeatherVest");
            Assert.That(UseCaseEquipment.IsWorn(UseCaseEquipment.ACCESSORY, UseCaseEquipment.CHARM),      Is.True, "the Charm on, where there was nothing");
        }

        [UnityTest]
        public IEnumerator ThenTheyHaveWhatItGives()
        {
            yield return Talk();

            Assert.That(UseCaseEquipment.Attack(), Is.EqualTo(UseCaseEquipment.BEST_ATTACK));
        }

        [UnityTest]
        public IEnumerator ThenTheScriptGoesOnOnceTheyAreDressed()
        {
            yield return Talk();

            Assert.That(UseCaseGame.ReadUshort(UseCaseProject.ITEM_COUNT), Is.EqualTo(1), "one of the two IronSwords carried once the other was put on");
        }

        private IEnumerator Talk()
        {
            yield return UseCaseGame.Enter(UseCaseField.PARTY, SPAWN);
            yield return m_Input.Talk();
            yield return Wait.Until(() => UseCaseGame.ReadUshort(UseCaseProject.ITEM_COUNT) != 0, 5f, "the IronSwords counted");
        }
    }
}
