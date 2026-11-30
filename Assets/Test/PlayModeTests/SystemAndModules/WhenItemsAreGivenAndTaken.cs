using System.Collections;
using NUnit.Framework;
using RPGFramework.Core.Store;
using RPGFramework.Hashing;
using UnityEngine.TestTools;

namespace Test.PlayModeTests.SystemAndModules
{
    /// <summary>
    /// UseCaseItems: talked to, `ADD_ITEM GateKey 2`, `GET_ITEM_COUNT` into a variable of the project's, and
    /// `ADD_ITEM GateKey -1`.
    /// </summary>
    [PrebuildSetup("Test.PlayModeTests.Editor.UseCaseBundles")]
    internal sealed class WhenItemsAreGivenAndTaken
    {
        private const string ITEM = "GateKey";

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
        public IEnumerator ThenTwoWereCountedAndOneIsLeft()
        {
            yield return UseCaseGame.Enter(UseCaseField.SYSTEM, 21);

            IInventoryStore inventory = UseCaseGame.Resolve<IInventoryStore>();
            ulong           item      = Fnv1a64.Hash(ITEM);

            Assert.That(inventory.GetItemCount(item), Is.EqualTo(0), "a new game holds none");

            yield return m_Input.Talk();

            yield return Wait.Until(() => UseCaseGame.ReadUshort(UseCaseProject.ITEM_COUNT) == 2, 5f, "two counted");
            yield return Wait.Until(() => inventory.GetItemCount(item) == 1, 5f, "one left after one was taken away");
        }
    }
}
