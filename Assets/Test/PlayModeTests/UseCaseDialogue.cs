using System.Collections;
using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.UIElements;

namespace Test.PlayModeTests
{
    /// <summary>
    /// The dialogue window on the screen, read as a player sees it: Core's windows carry the class `dialogue-window`,
    /// their text in a label named `Text`, their place in their style and their look as a class.
    /// </summary>
    internal static class UseCaseDialogue
    {
        private const string WINDOW       = "dialogue-window";
        private const string STYLE_PREFIX = "dialogue-window--";
        private const string FITTED       = "dialogue-window--fitted";

        // What a selection scope classes its elements, the answers among them.
        private const string SELECTABLE_CLASS = "rpg-selectable";

        /// <summary>The window showing, or null while none is.</summary>
        internal static VisualElement Shown()
        {
            List<VisualElement> roots = UseCaseUI.Roots();

            for (int i = 0; i < roots.Count; i++)
            {
                VisualElement window = roots[i].Query(className: WINDOW).Where(w => w.resolvedStyle.display == DisplayStyle.Flex).First();

                if (window != null)
                {
                    return window;
                }
            }

            return null;
        }

        internal static string Text(VisualElement window)
        {
            return window.Q<Label>("Text").text;
        }

        /// <summary>Whether it shows an arrow that says there is another page, which only a layout with one can.</summary>
        internal static bool IsMarked(VisualElement window)
        {
            VisualElement arrow = window.Q<VisualElement>("NextPage");

            return arrow != null && arrow.resolvedStyle.visibility == Visibility.Visible;
        }

        /// <summary>A window opens holding <paramref name="text" />, its speaker's line first, as its label is given it.</summary>
        internal static IEnumerator WaitFor(string text)
        {
            float  end   = Time.realtimeSinceStartup + 5f;
            string shown = null;

            while (shown != text)
            {
                Assert.That(Time.realtimeSinceStartup, Is.LessThan(end), $"a window showed [{text}] within five seconds; it showed [{shown}]");

                yield return null;

                VisualElement window = Shown();

                shown = window != null ? Text(window) : null;
            }
        }

        /// <summary>
        /// A window other than <paramref name="before" /> starts to type its line. Presses are timed from here, not from the
        /// window showing: one made while it still opens is nobody's, so a stall then would lose it.
        /// </summary>
        internal static IEnumerator WaitForTyping(VisualElement before, string what)
        {
            return Wait.Until(() => Shown() != null && Shown() != before && !string.IsNullOrEmpty(Text(Shown())), 5f, what);
        }

        /// <summary>Confirm pressed until the window holds <paramref name="text" />, the next page or the next line.</summary>
        internal static IEnumerator TurnTo(UseCaseInput input, string text)
        {
            float end = Time.realtimeSinceStartup + 8f;

            while (Shown() == null || Text(Shown()) != text)
            {
                Assert.That(Time.realtimeSinceStartup, Is.LessThan(end), $"the window was turned to [{text}] within eight seconds");

                if (Shown() != null)
                {
                    yield return input.Talk();
                }

                yield return Wait.Seconds(0.25f);
            }
        }

        internal static bool IsAt(VisualElement window, float x, float y)
        {
            return Mathf.Approximately(window.style.left.value.value, x) && Mathf.Approximately(window.style.top.value.value, y);
        }

        internal static bool IsSized(VisualElement window, float width, float height)
        {
            return Mathf.Abs(window.resolvedStyle.width - width) < 1f && Mathf.Abs(window.resolvedStyle.height - height) < 1f;
        }

        /// <summary>Sized to its text, as a window shown at a point is.</summary>
        internal static bool IsFitted(VisualElement window)
        {
            return window.ClassListContains(FITTED);
        }

        internal static bool HasStyle(VisualElement window, string style)
        {
            return window.ClassListContains(STYLE_PREFIX + style);
        }

        /// <summary>
        /// Which answer has the focus, or -1 while none does: a question focuses its starting answer once it and its
        /// answers have typed, a press before then doing nothing unless it finishes the typing, and Cancel moves the focus
        /// to its cancel answer.
        /// </summary>
        internal static int FocusedAnswer(VisualElement window)
        {
            Focusable focused = window.focusController?.focusedElement;
            int       index   = -1;
            int       next    = 0;

            window.Query(className: SELECTABLE_CLASS).ForEach(answer =>
                                                              {
                                                                  if (answer == focused)
                                                                  {
                                                                      index = next;
                                                                  }

                                                                  next++;
                                                              });

            return index;
        }

        /// <summary>Confirm pressed until no window shows: a press while a window types does nothing, or finishes it.</summary>
        internal static IEnumerator Dismiss(UseCaseInput input)
        {
            float end = Time.realtimeSinceStartup + 8f;

            while (Shown() != null)
            {
                Assert.That(Time.realtimeSinceStartup, Is.LessThan(end), "the window was dismissed within eight seconds");

                yield return input.Talk();
                yield return Wait.Seconds(0.25f);
            }
        }
    }
}
