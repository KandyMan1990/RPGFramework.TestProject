using System.Collections;
using NUnit.Framework;
using UnityEngine.TestTools;

namespace Test.PlayModeTests.SystemAndModules
{
    /// <summary>
    /// A new playthrough at UseCaseItemUse, not talked to: in the Equip menu, opened on the leader, Delete is pressed on
    /// the weapon slot, which may not be empty.
    /// </summary>
    [PrebuildSetup("Test.PlayModeTests.Editor.UseCaseBundles")]
    internal sealed class WhenTheWeaponIsRemoved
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
        public IEnumerator ThenItIsRefused()
        {
            yield return UseCaseEquipment.Enter(m_Input);
            yield return Wait.Seconds(1f);
            yield return m_Input.Tap(m_Input.Keyboard.qKey);
            yield return Wait.Seconds(0.5f);

            bool bronze = UseCaseEquipment.IsWorn(UseCaseEquipment.WEAPON, UseCaseEquipment.BRONZE_SWORD);

            yield return UseCaseGame.CloseMenu(m_Input);

            Assert.That(bronze, Is.True, "the leader still in the BronzeSword");
        }
    }
}
