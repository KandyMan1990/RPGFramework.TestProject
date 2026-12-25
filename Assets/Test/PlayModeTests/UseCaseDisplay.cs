using System.Collections;
using RPGFramework.Core.Display;
using RPGFramework.Core.Settings;
using RPGFramework.Core.Store;
using RPGFramework.Menu.SharedTypes.Constants;
using RPGFramework.Menu.UI;
using UnityEngine;
using UnityEngine.UIElements;

namespace Test.PlayModeTests
{
    /// <summary>
    /// How the game is shown, stepped on the Config menu's rows. In the editor the window is only pretended, so its size and
    /// full screen are read from the framework, but the frame rate and the quality level are Unity's own.
    /// </summary>
    internal sealed class UseCaseDisplay
    {
        internal const string FULL_SCREEN = "FullScreenBtn";
        internal const string RESOLUTION  = "ResolutionBtn";
        internal const string FRAME_RATE  = "FrameRateBtn";
        internal const string GRAPHICS    = "GraphicsBtn";

        private const string VALUE_CLASS = "rpg-menu-value";

        private IDisplayService m_Display;
        private ISettingsStore  m_Settings;
        private ushort          m_FrameRate;
        private string          m_Level;

        internal IDisplayService Service => m_Display;

        internal ISettingsStore Settings => m_Settings;

        /// <summary>What the row with the cursor shows as its value.</summary>
        internal static string ShownValue => UseCaseMenu.Focused()?.Q<Label>(className: VALUE_CLASS)?.text;

        /// <summary>The window's size as the rows show one.</summary>
        internal string SizeAsShown => $"{m_Display.Size.x} × {m_Display.Size.y}";

        /// <summary>The windows the layout offers, as it writes them.</summary>
        internal static string[] LayoutWindows => (UseCaseMenu.Focused() as ResolutionEntry)?.Sizes;

        /// <summary>The field entered, the display as the player has it kept for <see cref="PutBack" />.</summary>
        internal IEnumerator Enter()
        {
            yield return UseCaseGame.Enter(UseCaseField.WINDOWS, 8);

            m_Display   = UseCaseGame.Resolve<IDisplayService>();
            m_Settings  = UseCaseGame.Resolve<ISettingsStore>();
            m_FrameRate = m_Settings.FrameRate;
            m_Level     = m_Display.Level;
        }

        /// <summary>Config opened over the field, the cursor moved down to a row.</summary>
        internal static IEnumerator OpenConfigOn(string row)
        {
            yield return UseCaseGame.OpenMenu(MenuIds.Config, 0);
            yield return UseCaseMenu.MoveUntil(NavigationMoveEvent.Direction.Down, () => UseCaseMenu.FocusedName == row, $"the cursor reached {row}");
        }

        /// <summary>The frame rate set as the player's, in the settings and on the display.</summary>
        internal void SetFrameRate(ushort rate)
        {
            m_Settings.SetFrameRate(rate);
            m_Display.SetFrameRate(rate);
        }

        /// <summary>The player's own display again, and settings file.</summary>
        internal void PutBack()
        {
            if (m_Display == null)
            {
                return;
            }

            m_Display.SetLevel(m_Level);
            SetFrameRate(m_FrameRate);
            m_Display.SetFullScreen(NativeSize());

            UseCaseGame.Resolve<ISettingsService>().Commit();
        }

        private static Vector2Int NativeSize()
        {
            DisplayInfo display = Screen.mainWindowDisplayInfo;

            return new Vector2Int(display.width, display.height);
        }
    }
}
