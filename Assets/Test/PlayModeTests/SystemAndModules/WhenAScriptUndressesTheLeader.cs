using System.Collections;
using NUnit.Framework;
using UnityEngine.TestTools;

namespace Test.PlayModeTests.SystemAndModules
{
    /// <summary>
    /// UseCaseUndress: talked to, `REMOVE_ALL_EQUIPMENT` for the leader, who wears a BronzeSword, which the player may only
    /// change for another, and a LeatherVest.
    /// </summary>
    [PrebuildSetup("Test.PlayModeTests.Editor.UseCaseBundles")]
    internal sealed class WhenAScriptUndressesTheLeader
    {
        private const int SPAWN = 8;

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
        public IEnumerator ThenTheyWearNothing()
        {
            yield return Talk();

            for (int slot = 0; slot <= UseCaseEquipment.ACCESSORY; slot++)
            {
                Assert.That(UseCaseEquipment.Worn(slot), Is.Zero, $"slot {slot} empty");
            }
        }

        [UnityTest]
        public IEnumerator ThenThePartyCarriesWhatTheyWore()
        {
            yield return Talk();

            Assert.That(UseCaseEquipment.Carried(UseCaseEquipment.BRONZE_SWORD), Is.EqualTo(1));
            Assert.That(UseCaseEquipment.Carried(UseCaseEquipment.LEATHER_VEST), Is.EqualTo(1));
        }

        [UnityTest]
        public IEnumerator ThenTheirAttackIsTheirOwn()
        {
            yield return Talk();

            Assert.That(UseCaseEquipment.Attack(), Is.EqualTo(UseCaseEquipment.BARE_ATTACK));
        }

        private IEnumerator Talk()
        {
            yield return UseCaseGame.Enter(UseCaseField.PARTY, SPAWN);

            Assert.That(UseCaseEquipment.Attack(), Is.EqualTo(UseCaseEquipment.ATTACK), "a new game's leader has the BronzeSword's Attack");

            yield return m_Input.Talk();
            yield return Wait.Until(() => UseCaseEquipment.Worn(UseCaseEquipment.WEAPON) == 0, 5f, "the leader undressed");
        }
    }
}
