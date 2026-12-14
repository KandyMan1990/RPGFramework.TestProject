using System.Collections;
using NUnit.Framework;
using RPGFramework.Core.Memory;
using UnityEngine.TestTools;

namespace Test.PlayModeTests.SystemAndModules
{
    /// <summary>
    /// UseCasePartySelectAllowed: talked to, `PARTY_SELECT_ACCESSIBILITY true`, in a field that starts at the map's
    /// default, party select blocked.
    /// </summary>
    [PrebuildSetup("Test.PlayModeTests.Editor.UseCaseBundles")]
    internal sealed class WhenPartySelectIsAllowed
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
        public IEnumerator ThenThePartyMenuOffersIt()
        {
            yield return UseCaseGame.Enter(UseCaseField.SYSTEM, UseCasePartySelect.ALLOWED_SPAWN);

            Assert.That(UseCaseGame.ReadBool(CoreVariables.PARTY_SELECT_ENABLED), Is.False, "party select was allowed before the use case");

            yield return m_Input.Talk();
            yield return Wait.Until(() => UseCaseGame.ReadBool(CoreVariables.PARTY_SELECT_ENABLED), 5f, "party select allowed");
            yield return UseCaseMenu.OpenPartyMenu(m_Input);

            Assert.That(UseCasePartySelect.IsEntryGreyed, Is.False, "the party menu offers party select");

            yield return UseCaseGame.CloseMenu(m_Input);
        }
    }
}
