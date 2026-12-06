using System;
using RPGFramework.Core;
using RPGFramework.Core.Equipment;
using RPGFramework.Core.Memory;
using RPGFramework.Core.Store;
using RPGFramework.Hashing;

namespace Test.Items
{
    /// <summary>
    /// What the test project's equipment gives: a member's <c>Attack</c> and <c>Defence</c> are their level and what each piece
    /// they wear adds, from a table by the piece's hash, and the two together rate them for Core's optimiser. Who may wear a
    /// piece is the equipment database's alone. A game wanting what a piece gives as data keeps it in a database of its
    /// own, by the piece's hash. Bound by the global installer.
    /// </summary>
    public sealed class TestEquipmentProvider : IEquipmentProvider
    {
        private const string LEVEL   = "Level";
        private const string ATTACK  = "Attack";
        private const string DEFENCE = "Defence";

        private readonly IMemoryService     m_MemoryService;
        private readonly IEquipmentStore    m_Equipment;
        private readonly VariableDefinition m_Roster;
        private readonly int                m_LevelOffset;
        private readonly int                m_AttackOffset;
        private readonly int                m_DefenceOffset;
        private readonly ulong[]            m_Pieces;
        private readonly int[]              m_Attack;
        private readonly int[]              m_Defence;

        public TestEquipmentProvider(IMemoryService memoryService, IVariableMap variableMap, IEquipmentStore equipment)
        {
            variableMap.TryGetVariable(CoreVariables.ROSTER, out VariableDefinition roster);

            m_MemoryService = memoryService;
            m_Equipment     = equipment;
            m_Roster        = roster;
            m_LevelOffset   = roster.GetFieldOffset(LEVEL);
            m_AttackOffset  = roster.GetFieldOffset(ATTACK);
            m_DefenceOffset = roster.GetFieldOffset(DEFENCE);

            m_Pieces = new[]
                       {
                           Fnv1a64.Hash("BronzeSword"), Fnv1a64.Hash("IronSword"), Fnv1a64.Hash("OakRod"),
                           Fnv1a64.Hash("LeatherVest"), Fnv1a64.Hash("ChainMail"), Fnv1a64.Hash("Charm")
                       };

            m_Attack  = new[] { 4, 9, 3, 0, 0, 2 };
            m_Defence = new[] { 0, 0, 0, 3, 7, 2 };
        }

        bool IEquipmentProvider.CanEquip(int record, int slot, ulong piece) => true;

        void IEquipmentProvider.Refresh(int record)
        {
            int level   = m_MemoryService.ReadByte(m_Roster.Bank, Address(record, m_LevelOffset));
            int attack  = level;
            int defence = level;

            for (int slot = 0; slot < m_Equipment.SlotCount; slot++)
            {
                int piece = Array.IndexOf(m_Pieces, m_Equipment.GetEquipped(record, slot));

                if (piece >= 0)
                {
                    attack  += m_Attack[piece];
                    defence += m_Defence[piece];
                }
            }

            m_MemoryService.WriteUshort(m_Roster.Bank, Address(record, m_AttackOffset), (ushort)attack);
            m_MemoryService.WriteUshort(m_Roster.Bank, Address(record, m_DefenceOffset), (ushort)defence);
        }

        long IEquipmentProvider.Rate(int record)
        {
            return m_MemoryService.ReadUshort(m_Roster.Bank, Address(record, m_AttackOffset)) +
                   m_MemoryService.ReadUshort(m_Roster.Bank, Address(record, m_DefenceOffset));
        }

        private ushort Address(int record, int fieldOffset) => (ushort)(m_Roster.GetElementOffset(record) + fieldOffset);
    }
}
