using System.Collections;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

namespace Test.PlayModeTests.SystemAndModules
{
    /// <summary>
    /// UseCaseAutosave: talked to, `WAIT_SECONDS 2`, in which the player walks right, `AUTOSAVE`, then `ADD_MONEY 1`; the
    /// music stopped, and that autosave loaded. The field's init plays UseCaseSong.
    /// </summary>
    [PrebuildSetup("Test.PlayModeTests.Editor.UseCaseBundles")]
    internal sealed class WhenAnAutosaveIsLoaded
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
        public IEnumerator ThenTheGameIsAsItWasWhenItWasWritten()
        {
            yield return UseCaseGame.Enter(UseCaseField.SYSTEM, 25);

            uint    money = UseCaseGame.ReadUint("Money");
            Vector3 spawn = UseCaseMovement.Body("Player0").position;

            yield return m_Input.Talk();

            // Walked, as this project runs by default.
            m_Input.Hold(m_Input.Keyboard.leftShiftKey);
            m_Input.Hold(m_Input.Keyboard.dKey);

            yield return Wait.Seconds(0.5f);

            m_Input.Release(m_Input.Keyboard.leftShiftKey);
            m_Input.Release(m_Input.Keyboard.dKey);

            yield return Wait.Until(() => UseCaseGame.ReadUint("Money") == money + 1, 5f, "the script autosaved and went on");

            Vector3 stood  = UseCaseMovement.Body("Player0").position;
            float   facing = LeadersFacing;

            Assert.That(UseCaseField.GroundDistance(stood, spawn, UseCaseProject.Up), Is.GreaterThan(0.3f), "the player walked off before the autosave");
            Assert.That(UseCaseMovement.Faces(facing, UseCaseProject.FACING_RIGHT), Is.True, "the autosave holds the player facing right");

            yield return UseCaseAudio.Silence();
            yield return UseCaseGame.Load(UseCaseAutosaves.FIRST);

            Assert.That(UseCaseGame.ReadUint("Money"), Is.EqualTo(money), "the money from before the script's next line");
            Assert.That(UseCaseMovement.Apart(UseCaseMovement.Body("Player0"), stood), Is.LessThan(0.05f), "the player where they stood");

            yield return Wait.Until(() => UseCaseAudio.MusicLevel("UseCaseSongFirst") > 0.5f, 5f, "the field's music playing");

            // The menu writes which way everyone faces now over what the autosave held.
            yield return UseCaseMenu.OpenPartyMenu(m_Input);

            Assert.That(UseCaseMovement.Faces(LeadersFacing, facing), Is.True, "the player facing as they did");

            yield return UseCaseGame.CloseMenu(m_Input);
        }

        private static float LeadersFacing => UseCaseGame.ReadFloat("PartyPoses", 0, "Facing");
    }
}
