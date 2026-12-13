using System.Collections;
using NUnit.Framework;
using RPGFramework.Core.Store;
using UnityEngine.TestTools;

namespace Test.PlayModeTests.Windows
{
    /// <summary>
    /// The party given 1,234 to what a new game starts with, and the party menu opened over the field.
    /// </summary>
    [PrebuildSetup("Test.PlayModeTests.Editor.UseCaseBundles")]
    internal sealed class WhenThePartyMenuIsOpened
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
        public IEnumerator ThenItShowsTheMoney()
        {
            yield return UseCaseShops.Enter();

            UseCaseGame.Resolve<IMoneyStore>().AddMoney(1234);

            yield return UseCaseMenu.OpenPartyMenu(m_Input);

            Assert.That(UseCaseMenu.ShownMoney, Is.EqualTo(UseCaseShops.Money), "the party's money shown");

            yield return UseCaseGame.CloseMenu(m_Input);
        }
    }
}
