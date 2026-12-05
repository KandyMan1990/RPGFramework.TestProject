using System.Text;
using RPGFramework.Core.Spells;

namespace Test.PlayModeTests
{
    /// <summary>
    /// The spells of UseCaseItemUse's members, as the Magic menu's tests use them: a stock by place. A new game gives the
    /// leader 10 Mends, 5 Soothes and 3 Embers in places 0, 1 and 5, the second member, whom the use case knocks out, 2
    /// Mends, and the third the last of one. Mend heals 60; Ember is a battle's alone.
    /// </summary>
    internal static class UseCaseSpells
    {
        internal const int MEND_ROW  = 0;
        internal const int EMBER_ROW = 5;

        // The party's second member, and its third, who holds the last of a Mend.
        internal const int SECOND    = 1;
        internal const int LAST_MEND = 2;

        // The leader on 1 HP after Mend's 60.
        internal const uint HEALED = 61;

        // What the leader has to cast Mend with, before a cast and after one: the stock in its place.
        internal const int MEND_LEFT       = 10;
        internal const int MEND_LEFT_AFTER = 9;

        private static ISpellProvider Provider => UseCaseGame.Resolve<ISpellProvider>();

        /// <summary>What the leader has to cast Mend with.</summary>
        internal static int MendLeft() => Provider.GetNumber(UseCaseItems.LEADER, MEND_ROW);

        /// <summary>The spell in a place of a roster record's list; 0 for an empty place.</summary>
        internal static ulong SpellIn(int record, int place) => Provider.GetSpell(record, place);

        /// <summary>The number each place of a roster record's list shows, an empty place's empty, joined by commas.</summary>
        internal static string NumbersOf(int record)
        {
            ISpellProvider provider = Provider;
            StringBuilder  numbers  = new StringBuilder();

            for (int place = 0; place < provider.GetPlaceCount(record); place++)
            {
                if (place > 0)
                {
                    numbers.Append(',');
                }

                if (provider.GetSpell(record, place) != 0)
                {
                    numbers.Append(provider.GetNumber(record, place));
                }
            }

            return numbers.ToString();
        }
    }
}
