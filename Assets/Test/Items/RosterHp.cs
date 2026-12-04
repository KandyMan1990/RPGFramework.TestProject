using RPGFramework.Core;
using RPGFramework.Core.Memory;

namespace Test.Items
{
    /// <summary>
    /// A roster member's HP and its maximum: the test project's own <c>Hp</c> and <c>MaxHp</c> fields of each record, found once in
    /// the map, as the variable map looks a variable up by its name alone.
    /// </summary>
    internal sealed class RosterHp
    {
        private const string HP     = "Hp";
        private const string MAX_HP = "MaxHp";

        private readonly IMemoryService     m_Memory;
        private readonly VariableDefinition m_Roster;
        private readonly int                m_HpOffset;
        private readonly int                m_MaxHpOffset;

        internal RosterHp(IMemoryService memory, IVariableMap map)
        {
            map.TryGetVariable(CoreVariables.ROSTER, out VariableDefinition roster);

            m_Memory      = memory;
            m_Roster      = roster;
            m_HpOffset    = roster.GetFieldOffset(HP);
            m_MaxHpOffset = roster.GetFieldOffset(MAX_HP);
        }

        internal ushort Hp(int record) => m_Memory.ReadUshort(m_Roster.Bank, FieldAt(record, m_HpOffset));

        internal ushort MaxHp(int record) => m_Memory.ReadUshort(m_Roster.Bank, FieldAt(record, m_MaxHpOffset));

        internal bool IsBelowMax(int record) => Hp(record) < MaxHp(record);

        internal void SetHp(int record, ushort hp)
        {
            m_Memory.WriteUshort(m_Roster.Bank, FieldAt(record, m_HpOffset), hp);
        }

        private ushort FieldAt(int record, int fieldOffset) => (ushort)(m_Roster.GetElementOffset(record) + fieldOffset);
    }
}
