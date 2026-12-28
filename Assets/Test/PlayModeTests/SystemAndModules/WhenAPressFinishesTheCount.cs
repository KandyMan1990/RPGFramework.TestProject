using System.Collections;
using NUnit.Framework;
using UnityEngine.TestTools;

namespace Test.PlayModeTests.SystemAndModules
{
    /// <summary>
    /// UseCaseBattleSpoils: the count started by one press and finished by another.
    /// </summary>
    [PrebuildSetup("Test.PlayModeTests.Editor.UseCaseBundles")]
    internal sealed class WhenAPressFinishesTheCount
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
        public IEnumerator ThenAllOfItIsGivenAtOnce()
        {
            yield return UseCaseSpoils.Win(m_Input, UseCaseSpoils.SPOILS);

            uint money = UseCaseSpoils.Money;

            yield return UseCaseSpoils.StartCount();

            uint counted = UseCaseSpoils.Experience(UseCaseItems.LEADER);

            UseCaseMenu.Submit();

            uint finished      = UseCaseSpoils.Experience(UseCaseItems.LEADER);
            uint finishedMoney = UseCaseSpoils.Money;

            yield return UseCaseSpoils.Leave();

            Assert.That(counted, Is.LessThan(UseCaseSpoils.AFTER), "the count still running as it was pressed");
            Assert.That(finished, Is.EqualTo(UseCaseSpoils.AFTER), "the rest of the experience given by the press");
            Assert.That(finishedMoney, Is.EqualTo(money + UseCaseSpoils.MONEY), "and the rest of the money");
        }
    }
}
