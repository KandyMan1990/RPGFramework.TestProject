using System.Collections;
using NUnit.Framework;
using RPGFramework.Localisation;
using UnityEngine.TestTools;

namespace Test.PlayModeTests.Windows
{
    /// <summary>
    /// A Potion's description, `Restores {Amount} HP to one member.`, whose effect the Item Database gives 50, read in the
    /// Item menu and in the general store.
    /// </summary>
    [PrebuildSetup("Test.PlayModeTests.Editor.UseCaseBundles")]
    internal sealed class WhenAnItemsDescriptionIsRead
    {
        private const string DESCRIPTION = "Restores 50 HP to one member.";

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
        public IEnumerator ThenTheItemMenuShowsWhatItRestores()
        {
            yield return UseCaseItems.Enter(m_Input);
            yield return InEnglish();
            yield return UseCaseMenu.OpenItemMenu(m_Input);

            Assert.That(UseCaseMenu.ShownHelp, Is.EqualTo(DESCRIPTION), "the Potion's description, the cursor on its row");

            yield return UseCaseGame.CloseMenu(m_Input);
        }

        [UnityTest]
        public IEnumerator ThenTheShopShowsItToo()
        {
            yield return UseCaseShops.Enter();
            yield return InEnglish();
            yield return UseCaseShops.Open(m_Input);
            yield return UseCaseShops.ChooseBuy();

            Assert.That(UseCaseMenu.ShownHelp, Is.EqualTo(DESCRIPTION), "the Potion's description, the cursor on its ware");

            yield return UseCaseShops.Leave(m_Input);
        }

        private static IEnumerator InEnglish()
        {
            return Wait.For(UseCaseGame.Resolve<ILocalisationService>().SetCurrentLanguage("en-GB"));
        }
    }
}
