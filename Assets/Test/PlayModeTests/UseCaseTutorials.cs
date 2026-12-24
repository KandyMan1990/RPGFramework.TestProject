using System.Collections;
using System.Collections.Generic;
using NUnit.Framework;
using RPGFramework.Core.Memory;
using RPGFramework.Hashing;
using RPGFramework.Menu.SharedTypes.Constants;
using UnityEngine;
using UnityEngine.InputSystem;
#if UNITY_EDITOR
using RPGFramework.Menu.SharedTypes;
#endif

namespace Test.PlayModeTests
{
    /// <summary>
    /// The tutorials that play the menus as their tests watch them: their words read with Confirm, everything else left to
    /// them. Each plays on a scenario of its own, richer than a new game begins, so what it shows can be told from it.
    /// </summary>
    internal static class UseCaseTutorials
    {
        internal const string EQUIPPING = "Equipping";

        // The spawn point UseCaseTutorial is talked to from, which says a line and runs Equipping.
        internal const int SPAWN = 38;

        // The money of the scenario Equipping plays on.
        internal const uint MONEY = 5000;

        // The array the Tutorials' states are in, and Equipping's element.
        internal const string ARRAY   = "CodexTutorials";
        internal const int    ELEMENT = 3;

        /// <summary>Every tutorial in the project's Tutorial Database; in a player, which has no names, Equipping alone.</summary>
        internal static string[] Names()
        {
#if UNITY_EDITOR
            List<string>                         names = new List<string>();
            UnityEditor.TypeCache.TypeCollection types = UnityEditor.TypeCache.GetTypesDerivedFrom<ITutorialNames>();

            for (int i = 0; i < types.Count; i++)
            {
                ITutorialNames tutorials = (ITutorialNames)System.Activator.CreateInstance(types[i]);

                names.AddRange(tutorials.Names);
            }

            return names.ToArray();
#else
            return new[] { EQUIPPING };
#endif
        }

        /// <summary>UseCaseTutorial entered and talked to, its line read, once the tutorial says its first words.</summary>
        internal static IEnumerator BeTaught(UseCaseInput input)
        {
            yield return UseCaseGame.Enter(UseCaseField.WINDOWS, SPAWN);
            yield return input.Talk();
            yield return UseCaseDialogue.WaitForTyping(null, "the teacher spoke");
            yield return UseCaseDialogue.Dismiss(input);
            yield return WaitForWords();
        }

        /// <summary>A tutorial run from the field entered, once it says its first words.</summary>
        internal static IEnumerator Run(string tutorial)
        {
            yield return UseCaseGame.OpenMenu(MenuIds.Tutorial, Fnv1a64.Hash(tutorial));
            yield return WaitForWords();
        }

        /// <summary>The tutorial says something, its window taking presses.</summary>
        internal static IEnumerator WaitForWords()
        {
            return Wait.Until(() => UseCaseGame.IsMenuOpen && UseCaseDialogue.Shown() != null && !string.IsNullOrEmpty(UseCaseDialogue.Text(UseCaseDialogue.Shown())),
                              8f,
                              "the tutorial said something");
        }

        /// <summary>Whatever the tutorial says read with Confirm until it has gone, and the field takes the player's input again.</summary>
        internal static IEnumerator WatchToTheEnd(UseCaseInput input)
        {
            float end = Time.realtimeSinceStartup + 60f;

            while (UseCaseGame.IsMenuOpen)
            {
                Assert.That(Time.realtimeSinceStartup, Is.LessThan(end), "the tutorial was over within a minute");

                if (UseCaseDialogue.Shown() != null)
                {
                    yield return input.Talk();
                }

                yield return Wait.Seconds(0.25f);
            }

            yield return WaitForTheField();
        }

        /// <summary>Cancel pressed until the tutorial run from the field has gone, and the field takes the player's input again.</summary>
        internal static IEnumerator Cancel(UseCaseInput input)
        {
            yield return UseCaseMenu.TapUntil(input, input.Keyboard.escapeKey, () => !UseCaseGame.IsMenuOpen, "Cancel ended the tutorial");
            yield return WaitForTheField();
        }

        /// <summary>The money the playthrough holds.</summary>
        internal static uint Money => UseCaseGame.ReadUint(CoreVariables.MONEY);

        private static IEnumerator WaitForTheField()
        {
            InputAction confirm = UseCaseGame.Action(UseCaseProject.CONFIRM);

            return Wait.Until(() => confirm.enabled, 5f, "the field took the player's input again");
        }
    }
}
