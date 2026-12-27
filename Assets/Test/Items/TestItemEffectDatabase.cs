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
    /// The code behind the game's own effects the item database declares, by their names' hashes: <c>Battle</c> and
    /// <c>RaiseMaxHp</c>. Core's <c>Heal</c>, <c>Revive</c> and <c>Camp</c> are Core's own. Bound by the global installer.
    /// </summary>
    public sealed class TestItemEffectDatabase : IItemEffectDatabase
    {
        private const string BATTLE       = "Battle";
        private const string RAISE_MAX_HP = "RaiseMaxHp";

        private readonly Dictionary<ulong, IItemEffect> m_Effects;

        public TestItemEffectDatabase(ICountdownStore  countdown,
                                      IBattleArgsStore battleArgs,
                                      IHitPointStore   hitPoints,
                                      IMemoryService   memoryService,
                                      IVariableMap     variableMap)
        {
            m_Effects = new Dictionary<ulong, IItemEffect>
            {
                { Fnv1a64.Hash(BATTLE), new BattleEffect(battleArgs, countdown) },
                { Fnv1a64.Hash(RAISE_MAX_HP), new RaiseMaxHpEffect(hitPoints, memoryService, variableMap) }
            };
        }

        IReadOnlyDictionary<ulong, IItemEffect> IItemEffectDatabase.Effects => m_Effects;
    }
}
