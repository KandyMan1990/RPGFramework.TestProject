using RPGFramework.Core;
using RPGFramework.Core.Databases;
using RPGFramework.Core.Items;
using RPGFramework.Core.Memory;
using RPGFramework.Core.Store;
using Unity.Mathematics;

namespace Test.Items
{
    /// <summary>
    /// Raises a member's maximum HP for good: by the item's first argument, to no more than its second. It says how much it
    /// really rose, less than the first where the second cut it short, for the item's words to show.
    /// </summary>
    internal sealed class RaiseMaxHpEffect : IItemEffect
    {
        private readonly IHitPointStore     m_HitPoints;
        private readonly IMemoryService     m_MemoryService;
        private readonly VariableDefinition m_Roster;
        private readonly int                m_MaxHpOffset;

        internal RaiseMaxHpEffect(IHitPointStore hitPoints, IMemoryService memoryService, IVariableMap variableMap)
        {
            variableMap.TryGetVariable(CoreVariables.ROSTER, out VariableDefinition roster);

            m_HitPoints     = hitPoints;
            m_MemoryService = memoryService;
            m_Roster        = roster;
            m_MaxHpOffset   = roster.GetFieldOffset(CoreVariables.ROSTER_MAX_HP);
        }

        bool IItemEffect.CanUse(ItemDefinition item) => true;

        bool IItemEffect.Changes(ItemDefinition item, int record) => m_HitPoints.GetMaxHitPoints(record) < item.SecondArgument;

        EffectResult IItemEffect.Use(ItemDefinition item, int record)
        {
            long before = m_HitPoints.GetMaxHitPoints(record);
            long after  = math.min(before + item.FirstArgument, item.SecondArgument);

            m_MemoryService.WriteUint(m_Roster.Bank, (ushort)(m_Roster.GetElementOffset(record) + m_MaxHpOffset), (uint)after);

            return new EffectResult(after - before);
        }
    }
}
