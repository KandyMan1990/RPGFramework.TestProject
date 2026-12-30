using System.Collections.Generic;
using RPGFramework.Field;
using RPGFramework.Hashing;
using UnityEngine;
using UnityEngine.UIElements;

namespace Test.PlayModeTests
{
    /// <summary>The field the module has loaded, and what is in it, found as a player sees it: by what it is called.</summary>
    internal static class UseCaseField
    {
        // What Core's pause window is classed, as a theme restyles it.
        private const string PAUSE = "rpg-pause";

        // Field's variable whose default is the field a new game begins in, and what Unity's InstantiateAsync adds to a
        // name: Instantiate adds it without the space.
        private const string CURRENT_FIELD = "CurrentField";
        private const string CLONE         = " (Clone)";

        internal const string SYSTEM  = "UseCaseSystem";
        internal const string WINDOWS = "UseCaseWindows";
        internal const string GAME_OPCODES = "UseCaseGameOpCodes";
        internal const string AUDIO   = "UseCaseAudio";
        internal const string SCREEN  = "UseCaseScreen";
        internal const string MOVEMENT = "UseCaseMovement";
        internal const string ANIMATION = "UseCaseAnimation";
        internal const string PARTY = "UseCaseParty";

        // The two walked on ground of their own.
        internal const string SURFACE       = "UseCaseMovementSurface";
        internal const string PARTY_SURFACE = "UseCasePartySurface";

        /// <summary>The field loaded, or null while none is, or the next is loading before the last has gone.</summary>
        internal static FieldEntities Loaded()
        {
            FieldEntities[] fields = Object.FindObjectsByType<FieldEntities>();

            return fields.Length == 1 ? fields[0] : null;
        }

        /// <summary>Whether the field loaded is the one named, as the module instantiates it from its bundle.</summary>
        internal static bool IsLoaded(string field)
        {
            FieldEntities loaded = Loaded();

            return loaded != null && loaded.name.StartsWith(field);
        }

        /// <summary>Whether the field loaded is the one the Variable Map says a new game begins in, whichever that is.</summary>
        internal static bool IsStartingFieldLoaded()
        {
            FieldEntities loaded = Loaded();

            return loaded != null && Fnv1a64.Hash(loaded.name.Replace(CLONE, string.Empty)) == UseCaseGame.DefaultOf(CURRENT_FIELD);
        }

        internal static Vector3 PositionOf(FieldEntities field, string name)
        {
            return field.transform.Find(name).position;
        }

        /// <summary>How far apart two places are across the ground, whatever their heights.</summary>
        internal static float GroundDistance(Vector3 a, Vector3 b, Vector3 up)
        {
            return Vector3.ProjectOnPlane(a - b, up).magnitude;
        }

        /// <summary>Whether a transition has covered the screen: Core's overlay shows its backdrop, its first element, once it has.</summary>
        internal static bool IsCovered()
        {
            GameObject    overlay = GameObject.Find("Transitions");
            VisualElement root    = overlay != null ? UseCaseUI.Root(overlay.GetComponent<PanelRenderer>()) : null;

            return root != null && root[0][0].resolvedStyle.display == DisplayStyle.Flex;
        }

        /// <summary>
        /// Whether the field is paused, as a player sees it: time stands still and Core's pause window, classed
        /// `rpg-pause`, shows.
        /// </summary>
        internal static bool IsPaused()
        {
            if (Time.timeScale > 0f)
            {
                return false;
            }

            List<VisualElement> roots = UseCaseUI.Roots();

            for (int i = 0; i < roots.Count; i++)
            {
                if (roots[i].Query(className: PAUSE).Where(p => p.resolvedStyle.display == DisplayStyle.Flex).First() != null)
                {
                    return true;
                }
            }

            return false;
        }
    }
}
