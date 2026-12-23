using System.Collections.Generic;
using RPGFramework.Core.Dialogue;

namespace Test
{
    /// <summary>The project's own dialogue commands, bound by its global installer.</summary>
    internal sealed class TestDialogueCommandDatabase : IDialogueCommandDatabase
    {
        private readonly Dictionary<string, IDialogueCommand> m_Commands;

        public TestDialogueCommandDatabase()
        {
            m_Commands = new Dictionary<string, IDialogueCommand> { { "Weather", new WeatherCommand() } };
        }

        IReadOnlyDictionary<string, IDialogueCommand> IDialogueCommandDatabase.Commands => m_Commands;
    }
}
