using System.Collections;
using NUnit.Framework;
using RPGFramework.Core.SaveData;
using UnityEngine.TestTools;

namespace Test.PlayModeTests.SystemAndModules
{
    /// <summary>
    /// UseCaseAutosave: talked to, `WAIT_SECONDS 2`, `AUTOSAVE`, then `ADD_MONEY 1`.
    /// </summary>
    [PrebuildSetup("Test.PlayModeTests.Editor.UseCaseBundles")]
    internal sealed class WhenAScriptAutosaves
    {
        private UseCaseInput     m_Input;
        private UseCaseAutosaves m_Autosaves;

        [SetUp]
        public void SetUp()
        {
            m_Input     = new UseCaseInput();
            m_Autosaves = new UseCaseAutosaves();
        }

        [TearDown]
        public void TearDown()
        {
            m_Autosaves.PutBack();
            m_Input.TearDown();
        }

        [UnityTest]
        public IEnumerator ThenOneIsWrittenAndTheScriptGoesOn()
        {
            yield return UseCaseGame.Enter(UseCaseField.SYSTEM, 25);

            uint before = UseCaseGame.ReadUint("Money");

            yield return m_Input.Talk();

            Assert.That(UseCaseAutosaves.IsWritten(UseCaseAutosaves.FIRST), Is.False, "nothing autosaved before the script did");

            yield return Wait.Until(() => UseCaseGame.ReadUint("Money") == before + 1, 5f, "the script went on");

            Assert.That(UseCaseAutosaves.IsWritten(UseCaseAutosaves.FIRST), Is.True, "the autosave written");
        }

        [UnityTest]
        public IEnumerator ThenThePlayersOwnSaveIsNot()
        {
            yield return UseCaseGame.Enter(UseCaseField.SYSTEM, 25);

            ISaveDataService saves  = UseCaseGame.Resolve<ISaveDataService>();
            int              before = saves.GetListOfSaveFiles().Length;

            yield return m_Input.Talk();
            yield return Wait.Until(() => UseCaseAutosaves.IsWritten(UseCaseAutosaves.FIRST), 5f, "the autosave written");

            Assert.That(saves.GetCurrentSaveFileName(), Is.Null, "the player, who never saved, still has no current save");
            Assert.That(saves.GetListOfSaveFiles().Length, Is.EqualTo(before + 1), "nothing written but the autosave");
        }
    }
}
