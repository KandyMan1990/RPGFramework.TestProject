using System.Collections.Generic;
using RPGFramework.Battle.SharedTypes.Stores;
using RPGFramework.Core.Items;
using RPGFramework.Core.Store;
using RPGFramework.Hashing;

namespace Test.Items
{
    /// <summary>
    /// The code behind the game's own effect the item database declares, by its name's hash: <c>Battle</c>. Core's
    /// <c>Heal</c>, <c>Revive</c> and <c>Camp</c> are Core's own. Bound by the global installer.
    /// </summary>
    public sealed class TestItemEffectDatabase : IItemEffectDatabase
    {
        private const string BATTLE = "Battle";

        private readonly Dictionary<ulong, IItemEffect> m_Effects;

        public TestItemEffectDatabase(ICountdownStore countdown, IBattleArgsStore battleArgs)
        {
            m_Effects = new Dictionary<ulong, IItemEffect>
            {
                { Fnv1a64.Hash(BATTLE), new BattleEffect(battleArgs, countdown) }
            };
        }

        IReadOnlyDictionary<ulong, IItemEffect> IItemEffectDatabase.Effects => m_Effects;
    }
}
