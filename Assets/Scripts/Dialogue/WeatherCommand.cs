using RPGFramework.Core.Dialogue;

namespace Test
{
    /// <summary><c>{Weather}</c>: always the same in this project, enough for a use case to read.</summary>
    [DialogueCommand("Weather", WEATHER)]
    internal sealed class WeatherCommand : IDialogueCommand
    {
        private const string WEATHER = "sunny";

        string IDialogueCommand.GetText(string argument) => WEATHER;
    }
}
