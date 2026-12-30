using System.IO;
using System.Text.RegularExpressions;
using UnityEngine;
using UnityEngine.TestTools;

namespace Test.PlayModeTests
{
    /// <summary>
    /// An empty folder standing in the project's data folder where a file goes, so the disk refuses the file, on any system
    /// and with nothing of the player's touched.
    /// </summary>
    internal sealed class UseCaseFolderInTheWay
    {
        // Core writes a file beside itself under this, then moves it into place.
        private const string TEMPORARY = ".tmp";

        private static readonly Regex m_Refused = new Regex("UnauthorizedAccessException|IOException");

        private readonly string m_Path;

        private UseCaseFolderInTheWay(string path)
        {
            m_Path = path;

            Directory.CreateDirectory(m_Path);
        }

        /// <summary>In the way of writing <paramref name="file" />, which is left as it is.</summary>
        internal static UseCaseFolderInTheWay OfWriting(string file)
        {
            return new UseCaseFolderInTheWay(Path.Combine(Application.persistentDataPath, file + TEMPORARY));
        }

        /// <summary>In the place of <paramref name="file" />, a save of the test's own, which goes, so it cannot be deleted.</summary>
        internal static UseCaseFolderInTheWay OfDeleting(string file)
        {
            string path = Path.Combine(Application.persistentDataPath, file);

            File.Delete(path);

            return new UseCaseFolderInTheWay(path);
        }

        /// <summary>Expects the log of a write refused: the write itself, and its temporary file, a folder, not deleted.</summary>
        internal static void ExpectAWriteRefused()
        {
            LogAssert.Expect(LogType.Exception, m_Refused);
            LogAssert.Expect(LogType.Exception, m_Refused);
        }

        internal static void ExpectADeleteRefused()
        {
            LogAssert.Expect(LogType.Exception, m_Refused);
        }

        internal void Clear()
        {
            if (Directory.Exists(m_Path))
            {
                Directory.Delete(m_Path);
            }
        }
    }
}
