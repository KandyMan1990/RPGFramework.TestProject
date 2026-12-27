using System.Collections;
using NUnit.Framework;
using UnityEngine.TestTools;

namespace Test.PlayModeTests.SystemAndModules
{
    /// <summary>
    /// UseCaseItemUse: talked to; in the Item menu a third Ironwort is used on the leader, whose maximum HP the first two took
    /// to the most one raises it to.
    /// </summary>
    [PrebuildSetup("Test.PlayModeTests.Editor.UseCaseBundles")]
    internal sealed class WhenAStatIsAtItsMost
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
        public IEnumerator ThenTheMenuSaysSoAndNoneIsSpent()
        {
            yield return UseCaseItems.ChooseIronwort(m_Input);
            yield return UseCaseItems.UseIronwort();
            yield return UseCaseItems.ReadNotice();
            yield return UseCaseItems.UseIronwort();
            yield return UseCaseItems.ReadNotice();
            yield return UseCaseItems.UseIronwort();

            string leader = UseCaseMenu.FirstMemberName(UseCaseMenu.ITEM_LAYOUT);

            Assert.That(UseCaseMenu.ShownNotice, Is.EqualTo($"{leader} is already at the maximum."), "why nothing came of it");
            Assert.That(UseCaseItems.Count(UseCaseItems.IRONWORT), Is.EqualTo(1), "the last Ironwort kept");

            yield return UseCaseItems.ReadNotice();
        }
    }
}
