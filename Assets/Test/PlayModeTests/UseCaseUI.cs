using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

namespace Test.PlayModeTests
{
    /// <summary>The UI on the screen: the root of every Panel Renderer whose UI is built.</summary>
    internal static class UseCaseUI
    {
        internal static List<VisualElement> Roots()
        {
            PanelRenderer[]     panels = Object.FindObjectsByType<PanelRenderer>();
            List<VisualElement> roots  = new List<VisualElement>(panels.Length);

            for (int i = 0; i < panels.Length; i++)
            {
                VisualElement root = Root(panels[i]);

                if (root != null)
                {
                    roots.Add(root);
                }
            }

            return roots;
        }

        /// <summary>The first element of a name on any screen, or null.</summary>
        internal static VisualElement Find(string name)
        {
            List<VisualElement> roots = Roots();

            for (int i = 0; i < roots.Count; i++)
            {
                VisualElement element = roots[i].Q(name);

                if (element != null)
                {
                    return element;
                }
            }

            return null;
        }

        /// <summary>The Panel Settings of the screen holding an element of a name, or null.</summary>
        internal static PanelSettings SettingsOf(string name)
        {
            PanelRenderer[] panels = Object.FindObjectsByType<PanelRenderer>();

            for (int i = 0; i < panels.Length; i++)
            {
                if (Root(panels[i])?.Q(name) != null)
                {
                    return panels[i].panelSettings;
                }
            }

            return null;
        }

        /// <summary>The root of one, or null while its UI is not built: Unity gives it at once where it is.</summary>
        internal static VisualElement Root(PanelRenderer panel)
        {
            VisualElement root = null;

            void Take(PanelRenderer _, VisualElement built, int __) => root = built;

            panel.RegisterUIReloadCallback(Take);
            panel.UnregisterUIReloadCallback(Take);

            return root;
        }

        /// <summary>Whether an element is on the screen, as one inside a hidden one is not.</summary>
        internal static bool IsDisplayed(VisualElement element)
        {
            for (VisualElement shown = element; shown != null; shown = shown.parent)
            {
                if (shown.resolvedStyle.display == DisplayStyle.None)
                {
                    return false;
                }
            }

            return true;
        }
    }
}
