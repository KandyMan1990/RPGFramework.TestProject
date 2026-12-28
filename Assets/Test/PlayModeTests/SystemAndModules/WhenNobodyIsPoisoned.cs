using System.Collections;
using NUnit.Framework;
using UnityEngine.TestTools;

namespace Test.PlayModeTests.SystemAndModules
{
    /// <summary>
    /// A new playthrough at UseCaseStatuses, not talked to, everyone well: in the Item menu an Antidote is chosen and used on the
    /// leader.
    /// </summary>
    [PrebuildSetup("Test.PlayModeTests.Editor.UseCaseBundles")]
    internal sealed class WhenNobodyIsPoisoned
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
        public IEnumerator ThenNoneIsTakenAway()
        {
            yield return UseCaseGame.Enter(UseCaseField.PARTY, UseCaseStatuses.SPAWN);
            yield return UseCaseStatuses.ChooseAntidote(m_Input);

            UseCaseMenu.Submit();

            yield return Wait.Seconds(0.5f);

            Assert.That(UseCaseItems.Count(UseCaseStatuses.ANTIDOTE), Is.EqualTo(2), "the Antidote refused, both still there");
        }
    }
}
