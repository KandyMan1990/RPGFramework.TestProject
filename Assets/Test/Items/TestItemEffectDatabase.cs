using System.Collections.Generic;
using RPGFramework.Battle.SharedTypes.Stores;
using RPGFramework.Core;
using RPGFramework.Core.Items;
using RPGFramework.Core.Memory;
using RPGFramework.Core.Store;
using RPGFramework.Hashing;

namespace Test.Items
{
    /// <summary>
    /// The code behind each effect the item database declares, by its name's hash: <c>Heal</c>, <c>Camp</c> and
    /// <c>Battle</c>. Bound by the global installer.
    /// </summary>
    public sealed class TestItemEffectDatabase : IItemEffectDatabase
    {
        private const string HEAL   = "Heal";
        private const string CAMP   = "Camp";
        private const string BATTLE = "Battle";

        private readonly Dictionary<ulong, IItemEffect> m_Effects;

        public TestItemEffectDatabase(IMemoryService    memory,
                                      IVariableMap      map,
                                      ISaveEnabledStore saveEnabled,
                                      ICountdownStore   countdown,
                                      IBattleArgsStore  battleArgs)
        {
            RosterHp hp = new RosterHp(memory, map);

            m_Effects = new Dictionary<ulong, IItemEffect>
            {
                { Fnv1a64.Hash(HEAL), new HealEffect(hp) },
                { Fnv1a64.Hash(CAMP), new CampEffect(hp, saveEnabled) },
                { Fnv1a64.Hash(BATTLE), new BattleEffect(battleArgs, countdown) }
            };
        }

        IReadOnlyDictionary<ulong, IItemEffect> IItemEffectDatabase.Effects => m_Effects;
    }
}
