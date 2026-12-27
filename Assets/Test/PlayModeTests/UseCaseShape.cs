using System.Collections;
using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.UIElements;

namespace Test.PlayModeTests
{
    /// <summary>
    /// The game's UI and the field's view drawn to a texture of another shape, as on a wider or a taller screen, and where
    /// their parts then are, in the UI's own units. Every screen of the game shares Core's Panel Settings but the transitions'.
    /// </summary>
    internal sealed class UseCaseShape
    {
        private const int   COUNTDOWN_SPAWN = 12;
        private const int   POINT_SPAWN     = 9;
        private const int   FADE_SPAWN      = 2;
        private const float NEAR            = 1f;

        private const float NOTCH = 128f;

        private readonly bool m_HasNotch;

        private int m_Width;
        private int m_Height;

        private PanelSettings m_Settings;
        private RenderTexture m_Texture;

        internal UseCaseShape(int width, int height) : this(width, height, false)
        {
        }

        /// <summary>One with a notch down its left, 128 units of it, or none.</summary>
        internal UseCaseShape(int width, int height, bool hasNotch)
        {
            m_HasNotch = hasNotch;
            m_Width    = width;
            m_Height   = height;
        }

        internal void Restore()
        {
            if (m_Settings == null)
            {
                return;
            }

            m_Settings.targetTexture = null;

            if (UseCaseGame.Scene == UseCaseGame.FIELD_SCENE)
            {
                UseCaseScreen.View().targetTexture = null;
            }

            Object.DestroyImmediate(m_Texture);
            m_Settings = null;
        }

        /// <summary>UseCaseDialogueAtPoint talked to: its line at 300, 400 of a frame in the middle of the safe part of the screen.</summary>
        internal IEnumerator CheckALine(UseCaseInput input)
        {
            yield return Enter(UseCaseField.WINDOWS, POINT_SPAWN);

            VisualElement window = null;

            yield return input.Talk();
            yield return Wait.Until(() => (window = UseCaseDialogue.Shown()) != null && UseCaseDialogue.IsFitted(window), 5f, "the window opened, sized to its text");

            AssertInFrame(window, 300f, 400f);

            yield return UseCaseDialogue.Dismiss(input);
        }

        /// <summary>UseCaseCountdownRead talked to: the countdown where the script placed it in the frame.</summary>
        internal IEnumerator CheckTheCountdown(UseCaseInput input)
        {
            yield return Enter(UseCaseField.SYSTEM, COUNTDOWN_SPAWN);

            yield return input.Talk();
            yield return Wait.Until(() => UseCaseGame.ReadBool("CountdownShown"), 2f, "the countdown shown");
            yield return null;
            yield return null;

            VisualElement countdown = UseCaseUI.Find("Countdown");

            AssertInFrame(countdown, countdown.style.left.value.value, countdown.style.top.value.value);

            yield return Wait.Until(() => !UseCaseGame.ReadBool("CountdownShown"), 5f, "the countdown hidden");
        }

        /// <summary>The field paused: the word Pause in the middle of the screen.</summary>
        internal IEnumerator CheckThePause(UseCaseInput input)
        {
            yield return Enter(UseCaseField.SYSTEM, COUNTDOWN_SPAWN);

            yield return input.Tap(input.Keyboard.pKey);
            yield return Wait.Until(UseCaseField.IsPaused, 2f, "P paused the field");
            yield return null;
            yield return null;

            Vector2 word   = UseCaseUI.Find("Root").Q(className: "rpg-pause").worldBound.center;
            Vector2 middle = Screen().center;

            Assert.That((word - middle).magnitude, Is.LessThan(NEAR), "the word Pause in the middle of the screen");

            yield return input.Tap(input.Keyboard.pKey);
            yield return Wait.Until(() => !UseCaseField.IsPaused(), 2f, "P resumed the field");
        }

        /// <summary>UseCaseScreenFaded talked to: its fade over the whole screen, not the frame alone.</summary>
        internal IEnumerator CheckAFade(UseCaseInput input)
        {
            yield return Enter(UseCaseField.SCREEN, FADE_SPAWN);

            yield return input.Talk();
            yield return Wait.Until(() => !UseCaseScreen.IsClear(), 3f, "the fade began");
            yield return null;

            Rect fade   = UseCaseUI.Find("ScreenFade")[0].worldBound;
            Rect screen = Screen();

            Assert.That((fade.min - screen.min).magnitude, Is.LessThan(NEAR), "the fade from the screen's corner");
            Assert.That((fade.max - screen.max).magnitude, Is.LessThan(NEAR), "the fade to the screen's corner");
        }

        /// <summary>UseCaseShop's wares open: the menu, its last row and its page on the safe part of the screen.</summary>
        internal IEnumerator CheckTheShop(UseCaseInput input)
        {
            yield return UseCaseShops.Enter();

            Draw();

            yield return UseCaseShops.Open(input);

            AddNotch();

            yield return UseCaseShops.ChooseBuy();

            Rect          screen = Safe();
            ScrollView    wares  = UseCaseMenu.FindList("Wares");
            VisualElement page   = UseCaseUI.Find("Pages");
            VisualElement last   = wares.contentContainer[wares.contentContainer.childCount - 1];

            Assert.That(IsInside(wares.worldBound, screen), $"the wares at {wares.worldBound} on a screen {screen}");
            Assert.That(IsInside(last.worldBound,  screen), $"the last row at {last.worldBound} on a screen {screen}");
            Assert.That(IsInside(page.worldBound,  screen), $"the page at {page.worldBound} on a screen {screen}");

            yield return UseCaseShops.Leave(input);
        }

        internal IEnumerator Enter(string field, int spawn)
        {
            // A field entered again comes with a camera of its own, drawing to the window until it is given the texture.
            Restore();

            yield return UseCaseGame.Enter(field, spawn);

            Draw();

            yield return null;
            yield return null;
        }

        /// <summary>The screen changed to another size, as a window's edge is dragged.</summary>
        internal IEnumerator Resize(int width, int height)
        {
            m_Width  = width;
            m_Height = height;

            Draw();

            yield return null;
            yield return null;
            yield return null;
        }

        /// <summary>Where a place in the field is drawn, in the UI's units from the corner of the frame windows are placed in.</summary>
        internal Vector2 PlaceOf(Vector3 world)
        {
            Vector3 pixel = UseCaseScreen.View().WorldToScreenPoint(world);
            float   units = Screen().width / m_Width;

            return new Vector2(pixel.x, m_Height - pixel.y) * units - UseCaseUI.Find("Root").worldBound.position;
        }

        private void Draw()
        {
            RenderTexture last = m_Texture;

            m_Settings = UseCaseUI.SettingsOf("Root");
            m_Texture  = new RenderTexture(m_Width, m_Height, 24);

            m_Texture.Create();

            UseCaseScreen.View().targetTexture = m_Texture;
            m_Settings.targetTexture           = m_Texture;

            AddNotch();

            if (last != null)
            {
                Object.DestroyImmediate(last);
            }
        }

        private Rect Screen()
        {
            return UseCaseUI.Find("Root").panel.visualTree.worldBound;
        }

        private Rect Safe()
        {
            Rect screen = Screen();

            if (m_HasNotch)
            {
                screen.xMin += NOTCH;
            }

            return screen;
        }

        // Pads each module's screen as Core does by a phone's safe area; a menu opened since has a root of its own.
        private void AddNotch()
        {
            if (!m_HasNotch)
            {
                return;
            }

            List<VisualElement> roots = UseCaseUI.Roots();

            for (int i = 0; i < roots.Count; i++)
            {
                roots[i].style.paddingLeft = NOTCH;
            }
        }

        private void AssertInFrame(VisualElement element, float x, float y)
        {
            Rect    frame  = UseCaseUI.Find("Root").worldBound;
            Vector2 margin = new Vector2(element.resolvedStyle.marginLeft, element.resolvedStyle.marginTop);
            Vector2 place  = element.worldBound.position - margin - frame.position;

            Assert.That((frame.center - Safe().center).magnitude, Is.LessThan(NEAR), "the frame in the middle of the safe part of the screen");
            Assert.That((place - new Vector2(x, y)).magnitude, Is.LessThan(NEAR), $"{element.name} at {place} of the frame, placed at {x}, {y}");
        }

        private static bool IsInside(Rect inner, Rect outer)
        {
            return inner.xMin >= outer.xMin - NEAR && inner.yMin >= outer.yMin - NEAR && inner.xMax <= outer.xMax + NEAR && inner.yMax <= outer.yMax + NEAR;
        }
    }
}
