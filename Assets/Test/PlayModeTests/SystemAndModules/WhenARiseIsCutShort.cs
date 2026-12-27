using System.Collections;
using NUnit.Framework;
using UnityEngine.TestTools;

namespace Test.PlayModeTests.SystemAndModules
{
    /// <summary>
    /// UseCaseItemUse: talked to; in the Item menu a second Ironwort is used on the leader, whose maximum HP the first took to
    /// 115, five short of the most one raises it to.
    /// </summary>
    [PrebuildSetup("Test.PlayModeTests.Editor.UseCaseBundles")]
    internal sealed class WhenARiseIsCutShort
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
        public IEnumerator ThenTheMenuSaysWhatItReallyRoseBy()
        {
            yield return UseCaseItems.ChooseIronwort(m_Input);
            yield return UseCaseItems.UseIronwort();
            yield return UseCaseItems.ReadNotice();
            yield return UseCaseItems.UseIronwort();

            string leader = UseCaseMenu.FirstMemberName(UseCaseMenu.ITEM_LAYOUT);

            Assert.That(UseCaseMenu.ShownNotice, Is.EqualTo($"{leader}'s maximum HP rose by 5."), "the 5 it rose by, not the Ironwort's 15");
            Assert.That(UseCaseItems.MaxHp(UseCaseItems.LEADER), Is.EqualTo(120), "the leader's maximum HP, the most an Ironwort raises it to");

            yield return UseCaseItems.ReadNotice();
        }
    }
}
