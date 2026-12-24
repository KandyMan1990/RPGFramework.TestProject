using System.Collections;
using System.Globalization;
using NUnit.Framework;
using RPGFramework.Core.Memory;
using UnityEngine.TestTools;

namespace Test.PlayModeTests.Windows
{
    /// <summary>
    /// UseCaseMoneyMessage: talked to, `ADD_MONEY 1500`, then a line naming the variable the party's money is kept in,
    /// `You are carrying {Var Money}.`, with no message variable set.
    /// </summary>
    [PrebuildSetup("Test.PlayModeTests.Editor.UseCaseBundles")]
    internal sealed class WhenAMessageShowsTheMoneyCarried
    {
        private const int  SPAWN = 36;
        private const uint GIVEN = 1500;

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
        public IEnumerator ThenItIsWhatThePartyHas()
        {
            yield return UseCaseGame.EnterInEnglish(UseCaseField.WINDOWS, SPAWN);

            uint   carried = UseCaseGame.ReadUint(CoreVariables.MONEY) + GIVEN;
            string grouped = carried.ToString("N0", CultureInfo.InvariantCulture);

            yield return m_Input.Talk();
            yield return UseCaseDialogue.WaitFor($"You are carrying {grouped}.");
            yield return UseCaseDialogue.Dismiss(m_Input);
        }
    }
}
