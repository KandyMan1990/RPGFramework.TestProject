using System.Collections;
using NUnit.Framework;
using UnityEngine.TestTools;

namespace Test.PlayModeTests.SystemAndModules
{
    /// <summary>
    /// A new playthrough at UseCaseItemUse, not talked to: in the Equip menu, opened on the leader, the Charm is put on
    /// and Delete pressed on the accessory slot, which may be empty.
    /// </summary>
    [PrebuildSetup("Test.PlayModeTests.Editor.UseCaseBundles")]
    internal sealed class WhenTheAccessoryIsRemoved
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
        public IEnumerator ThenItIsBackInTheInventory()
        {
            yield return UseCaseEquipment.Enter(m_Input);
            yield return UseCaseEquipment.PutOn(UseCaseEquipment.ACCESSORY, UseCaseEquipment.CHARM);
            yield return UseCaseMenu.TapUntil(m_Input, m_Input.Keyboard.qKey, () => UseCaseEquipment.Worn(UseCaseEquipment.ACCESSORY) == 0, "Delete took the Charm off");
            yield return UseCaseGame.CloseMenu(m_Input);

            Assert.That(UseCaseEquipment.Carried(UseCaseEquipment.CHARM), Is.EqualTo(1), "the Charm carried again");
        }
    }
}
