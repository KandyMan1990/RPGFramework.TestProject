using System;
using RPGFramework.Core;
using RPGFramework.Core.Equipment;
using RPGFramework.Core.Levels;
using RPGFramework.Core.Memory;
using RPGFramework.Core.SharedTypes;
using RPGFramework.Hashing;

namespace Test.Items
{
    /// <summary>
    /// What growing means in the test project: a level raises a member's <c>Attack</c> and <c>Defence</c>, which their
    /// equipment works out from it, and ability points are the party's, kept in <c>AbilityPoints</c> and spent on nothing.
    /// Bound by the global installer.
    /// </summary>
    public sealed class TestGrowthProvider : IGrowthProvider
    {
        private const string ABILITY_POINTS = "AbilityPoints";

        private readonly IMemoryService     m_MemoryService;
        private readonly IEquipmentProvider m_Equipment;
        private readonly MemoryBank         m_Bank;
        private readonly ushort             m_Offset;
        private readonly ulong              m_AbilityPointsName;

        public TestGrowthProvider(IMemoryService memoryService, IVariableMap variableMap, IEquipmentProvider equipment)
        {
            variableMap.TryGetVariable(ABILITY_POINTS, out VariableDefinition abilityPoints);

            m_MemoryService     = memoryService;
            m_Equipment         = equipment;
            m_Bank              = abilityPoints.Bank;
            m_Offset            = (ushort)abilityPoints.Offset;
            m_AbilityPointsName = Fnv1a64.Hash(ABILITY_POINTS);
        }

        string[] IGrowthProvider.SheetNames => Array.Empty<string>();

        ulong[] IGrowthProvider.OnLevelGained(int record, int level)
        {
            m_Equipment.Refresh(record);

            return null;
        }

        Growth IGrowthProvider.AddPoints(int record, ulong points, uint amount)
        {
            if (points == m_AbilityPointsName)
            {
                uint held = m_MemoryService.ReadUint(m_Bank, m_Offset);

                m_MemoryService.WriteUint(m_Bank, m_Offset, held + amount);
            }

            return default;
        }

        uint IGrowthProvider.GetToNext(int record, ulong points) => 0;
    }
}
