using System.Collections;
using NUnit.Framework;
using UnityEngine.TestTools;

namespace Test.PlayModeTests.SystemAndModules
{
    /// <summary>
    /// UseCaseSword: talked to, `ADD_EQUIPMENT IronSword 1` with a line for it, `GET_EQUIPMENT_COUNT` for the BronzeSwords,
    /// those worn too, and `ADD_EQUIPMENT BronzeSword -1`, the leader wearing the only one.
    /// </summary>
    [PrebuildSetup("Test.PlayModeTests.Editor.UseCaseBundles")]
    internal sealed class WhenAScriptGivesASword
    {
        private const int SPAWN = 7;

        // The line for the sword, in English.
        private const string RECEIVED = "Received Iron Sword × 1";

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
        public IEnumerator ThenThePartyCarriesIt()
        {
            yield return Talk();

            Assert.That(UseCaseEquipment.Carried(UseCaseEquipment.IRON_SWORD), Is.EqualTo(2), "the sword given beside the one a new game carries");
        }

        [UnityTest]
        public IEnumerator ThenALineSaysSo()
        {
            yield return Talk();
            yield return Wait.Until(() => UseCaseNotices.Shown != null, 5f, "a line shown");

            Assert.That(UseCaseNotices.Shown, Is.EqualTo(RECEIVED));
        }

        [UnityTest]
        public IEnumerator ThenTheOneWornIsCounted()
        {
            yield return Talk();

            Assert.That(UseCaseGame.ReadUshort(UseCaseProject.ITEM_COUNT), Is.EqualTo(1), "the BronzeSword the leader wore counted, none being carried");
        }

        [UnityTest]
        public IEnumerator ThenTheOneTakenAwayComesOffTheLeader()
        {
            yield return Talk();

            Assert.That(UseCaseEquipment.Worn(UseCaseEquipment.WEAPON), Is.Zero, "the leader's weapon gone");
            Assert.That(UseCaseEquipment.Carried(UseCaseEquipment.BRONZE_SWORD), Is.Zero, "and not carried either");
        }

        [UnityTest]
        public IEnumerator ThenTheLeaderNoLongerHasItsAttack()
        {
            yield return Talk();

            Assert.That(UseCaseEquipment.Attack(), Is.EqualTo(UseCaseEquipment.BARE_ATTACK));
        }

        private IEnumerator Talk()
        {
            yield return UseCaseGame.EnterInEnglish(UseCaseField.PARTY, SPAWN);

            Assert.That(UseCaseEquipment.IsWorn(UseCaseEquipment.WEAPON, UseCaseEquipment.BRONZE_SWORD), Is.True, "a new game's leader wears the BronzeSword");

            yield return m_Input.Talk();
            yield return Wait.Until(() => !UseCaseEquipment.IsWorn(UseCaseEquipment.WEAPON, UseCaseEquipment.BRONZE_SWORD), 5f, "the BronzeSword taken away");
        }
    }
}
