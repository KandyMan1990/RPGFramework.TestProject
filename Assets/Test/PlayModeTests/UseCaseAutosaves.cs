using System;
using System.Collections.Generic;
using System.IO;
using RPGFramework.Core.SaveData;
using RPGFramework.Menu.UI;
using UnityEngine;
using UnityEngine.UIElements;

namespace Test.PlayModeTests
{
    /// <summary>
    /// The autosaves a use case writes. Those already in the project's data folder are moved to a folder of their own while
    /// it runs and put back after, as an autosave writes over the oldest.
    /// </summary>
    internal sealed class UseCaseAutosaves
    {
        /// <summary>The first autosave a use case writes.</summary>
        internal const string FIRST = "autosave000.sav";

        private const string FILES = "autosave*.sav";

        // The save slot menus' list.
        private const string SLOTS = "SlotsScrollView";

        private readonly string m_Folder;
        private readonly string m_Aside;

        internal UseCaseAutosaves()
        {
            m_Folder = Application.persistentDataPath;
            m_Aside  = Path.Combine(m_Folder, "Autosaves put aside by the tests");

            // A run that was stopped left them there, and any beside the saves are its own.
            if (Directory.Exists(m_Aside))
            {
                PutBack();
            }

            Directory.CreateDirectory(m_Aside);
            Move(m_Folder, m_Aside);
        }

        /// <summary>What the use case wrote deleted, and those put aside back as they were.</summary>
        internal void PutBack()
        {
            string[] written = Directory.GetFiles(m_Folder, FILES);

            for (int i = 0; i < written.Length; i++)
            {
                File.Delete(written[i]);
            }

            Move(m_Aside, m_Folder);
            Directory.Delete(m_Aside);
        }

        internal static bool IsWritten(string file)
        {
            return Array.IndexOf(UseCaseGame.Resolve<ISaveDataService>().GetListOfSaveFiles(), file) >= 0;
        }

        /// <summary>How many slots the open Save or Load menu lists.</summary>
        internal static int ListedSlots => Labels().Count;

        /// <summary>How many of the slots listed say they are an autosave.</summary>
        internal static int ListedAutosaves
        {
            get
            {
                List<SaveSlotAutosave> labels = Labels();
                int                    count  = 0;

                for (int i = 0; i < labels.Count; i++)
                {
                    if (UseCaseUI.IsDisplayed(labels[i]))
                    {
                        count++;
                    }
                }

                return count;
            }
        }

        private static List<SaveSlotAutosave> Labels()
        {
            return UseCaseMenu.FindList(SLOTS).Query<SaveSlotAutosave>().ToList();
        }

        private static void Move(string from, string to)
        {
            string[] files = Directory.GetFiles(from, FILES);

            for (int i = 0; i < files.Length; i++)
            {
                string name = Path.GetFileName(files[i]);

                File.Move(files[i], Path.Combine(to, name));
            }
        }
    }
}
