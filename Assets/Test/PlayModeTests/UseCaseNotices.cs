using System.Collections.Generic;
using RPGFramework.Core.UI;
using UnityEngine.UIElements;

namespace Test.PlayModeTests
{
    /// <summary>The line over the field that waits for no one, as a player sees it.</summary>
    internal static class UseCaseNotices
    {
        // UseCaseNotice's two lines in English, the second to its page's title.
        internal const string RECEIVED = "Received Potion × 3";
        internal const string JOURNAL  = "Added to the journal: ";

        /// <summary>What the line on screen says; null while none is.</summary>
        internal static string Shown
        {
            get
            {
                List<VisualElement> roots = UseCaseUI.Roots();

                for (int i = 0; i < roots.Count; i++)
                {
                    NoticeLine line = roots[i].Q<NoticeLine>();

                    if (line != null && UseCaseUI.IsDisplayed(line))
                    {
                        return line.Q<MarkupLabel>().text;
                    }
                }

                return null;
            }
        }
    }
}
