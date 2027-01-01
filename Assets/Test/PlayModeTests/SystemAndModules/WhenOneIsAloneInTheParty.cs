using System.Collections;
using NUnit.Framework;
using RPGFramework.Core.Store;
using UnityEngine.TestTools;

namespace Test.PlayModeTests.SystemAndModules
{
    /// <summary>UseCaseParty with only the first character left in the party, and the party menu opened.</summary>
    [PrebuildSetup("Test.PlayModeTests.Editor.UseCaseBundles")]
    internal sealed class WhenOneIsAloneInTheParty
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
        public IEnumerator ThenOrderIsGreyed()
        {
            yield return UseCaseGame.Enter(UseCaseField.PARTY, 0);

            UseCaseGame.Resolve<IPartyStore>().SetParty(new[] { UseCaseParty.First });

            yield return UseCaseMenu.OpenPartyMenu(m_Input);

            Assert.That(UseCaseOrder.IsEntryGreyed, Is.True);
        }
    }
}
