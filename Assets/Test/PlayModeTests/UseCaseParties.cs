using System;
using System.Collections;
using RPGFramework.Core.Store;
using RPGFramework.Hashing;
using RPGFramework.Menu.UI;
using UnityEngine;
using UnityEngine.UIElements;

namespace Test.PlayModeTests
{
    /// <summary>
    /// The several parties' fields, whose party is three from its start — the leader, the second and the third — and which
    /// of the parties each is in, -1 for none.
    /// </summary>
    internal static class UseCaseParties
    {
        internal const string FIELD = "UseCaseParties";
        internal const string TILES = "UseCasePartiesTiles";

        /// <summary>Where the second party is played in another field.</summary>
        internal const string ELSEWHERE = "UseCasePartiesElsewhere";

        internal const string PLATE     = "UseCasePlate";
        internal const string WAY_OUT   = "UseCaseWayOut";
        internal const string BYSTANDER = "UseCaseBystander";

        /// <summary>How many parties UseCasePartiesChosen has the player choose.</summary>
        internal const int CHOSEN = 3;

        /// <summary>The fields a party waits in, one for each way the project's characters move.</summary>
        internal static string[] Fields => new[] { FIELD };

        internal static Transform First  => UseCaseMovement.Body("Player0");
        internal static Transform Second => UseCaseMovement.Body("Member2");
        internal static Transform Third  => UseCaseMovement.Body("Member3");

        internal static ulong ThirdCharacter => Fnv1a64.Hash(UseCaseProject.THIRD_CHARACTER);

        /// <summary>Who the script last found in a slot of the party being played.</summary>
        internal static ulong Found => UseCaseGame.ReadUlong("TestWhoLeads");

        internal static int Active => Store.ActiveParty;

        internal static bool IsSwitchEnabled => UseCaseGame.ReadBool("PartySwitchEnabled");

        internal static int PartyOf(ulong character) => Store.GetPartyOf(Store.FindRecord(character));

        /// <summary>How many of the roster have joined, whichever party they are in.</summary>
        internal static int JoinedCount
        {
            get
            {
                int joined = 0;

                for (int record = 0; record < Store.RosterSize; record++)
                {
                    if (Store.HasJoined(record))
                    {
                        joined++;
                    }
                }

                return joined;
            }
        }

        /// <summary>How many of those who have joined the open menu of this name lists.</summary>
        internal static int JoinedShownIn(string layout) => ShownIn(layout, member => member.Joined);

        /// <summary>How many the open menu of this name lists in the reserve.</summary>
        internal static int ReserveShownIn(string layout) => ShownIn(layout, member => member.Reserve);

        /// <summary>Whether the field is seen through its second camera, which the plate looks through.</summary>
        internal static bool IsSeenFromThePlate()
        {
            Vector3 camera = UseCaseScreen.Find(UseCaseField.Loaded().transform, "Fixed Camera").transform.position;

            return (UseCaseScreen.View().transform.position - camera).magnitude < 0.01f;
        }

        internal static Vector3 SpawnPoint(int id) => UseCaseField.Loaded().transform.Find($"SpawnPoint{id}").position;

        /// <summary>The second party's leader has taken over, by the script that asked reading who leads.</summary>
        internal static IEnumerator WaitForTheThird()
        {
            return Wait.Until(() => Found == ThirdCharacter && Active == 1, 10f, "the third leads the party being played");
        }

        internal static IEnumerator WaitForTheFirst()
        {
            return Wait.Until(() => Found == UseCaseParty.First && Active == 0, 10f, "the leader leads the party being played again");
        }

        /// <summary>Party select may move the leader, whom a project may keep in their place from a new game.</summary>
        internal static void UnlockTheLeader() => Store.SetLocked(UseCaseParty.First, false);

        /// <summary>The third in a party of their own, which has no place, and the player allowed to switch to it or not.</summary>
        internal static void FormSecond(bool canSwitch)
        {
            Store.SetParty(1, new[] { ThirdCharacter });
            UseCaseGame.WriteBool("PartySwitchEnabled", canSwitch);
        }

        /// <summary>
        /// Somebody named as the leader behind the party menu, the field having shown them by the time it closes and run whatever
        /// the change starts.
        /// </summary>
        internal static IEnumerator LeadWith(UseCaseInput input, ulong character)
        {
            yield return UseCaseMenu.OpenPartyMenu(input);

            Store.SetLeader(character);

            yield return UseCaseGame.CloseMenu(input);
            yield return Wait.Until(UseCaseGame.TakesInput, 5f, "the field took the player's input back");
            yield return Wait.Seconds(0.5f);
        }

        /// <summary>X pressed until this party is played, as a press while the field still fades in is refused.</summary>
        internal static IEnumerator SwitchTo(UseCaseInput input, int party)
        {
            yield return UseCaseMenu.TapUntil(input, input.Keyboard.xKey, () => Active == party, $"party {party} is played");
            yield return WaitForParty(party);
        }

        internal static IEnumerator WaitForParty(int party)
        {
            return Wait.Until(() => Active == party && UseCaseGame.TakesInput(), 10f, $"party {party} is played");
        }

        private static int ShownIn(string layout, Predicate<PartyMember> counted)
        {
            return UseCaseMenu.FindAll<PartyMember>(layout).FindAll(member => counted(member) && member.style.visibility.value == Visibility.Visible).Count;
        }

        private static IPartyStore Store => UseCaseGame.Resolve<IPartyStore>();
    }
}
