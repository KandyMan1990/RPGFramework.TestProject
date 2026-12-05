using RPGFramework.Core;
using RPGFramework.Core.Memory;
using RPGFramework.Core.SharedTypes;
using RPGFramework.Core.Spells;
using RPGFramework.Core.Store;

namespace Test.Items
{
    /// <summary>
    /// A stock of spells by place, each roster record's <c>Spell</c> and <c>Stock</c>: 32 places, a place's spell listed
    /// while its stock lasts, the stock its number. A member in the party and standing can cast one, which takes one from
    /// the stock, the place emptying at 0. Bound by the global installer.
    /// </summary>
    public sealed class TestSpellProvider : ISpellProvider
    {
        private const string SPELL      = "Spell";
        private const string STOCK      = "Stock";
        private const int    PLACES     = 32;
        private const int    SPELL_SIZE = 8;

        private readonly IMemoryService     m_MemoryService;
        private readonly IPartyStore        m_Party;
        private readonly IHitPointStore     m_HitPoints;
        private readonly VariableDefinition m_Roster;
        private readonly int                m_SpellOffset;
        private readonly int                m_StockOffset;

        public TestSpellProvider(IMemoryService memoryService, IVariableMap variableMap, IPartyStore party, IHitPointStore hitPoints)
        {
            variableMap.TryGetVariable(CoreVariables.ROSTER, out VariableDefinition roster);

            m_MemoryService = memoryService;
            m_Party         = party;
            m_HitPoints     = hitPoints;
            m_Roster        = roster;
            m_SpellOffset   = roster.GetFieldOffset(SPELL);
            m_StockOffset   = roster.GetFieldOffset(STOCK);
        }

        int ISpellProvider.GetPlaceCount(int record) => PLACES;

        ulong ISpellProvider.GetSpell(int record, int place) => StockOf(record, place) > 0 ? SpellOf(record, place) : 0;

        int ISpellProvider.GetNumber(int record, int place) => StockOf(record, place);

        bool ISpellProvider.CanCast(int record, int place)
        {
            return StockOf(record, place) > 0 && m_Party.FindSlot(m_Party.GetCharacter(record)) >= 0 && m_HitPoints.GetHitPoints(record) > 0;
        }

        void ISpellProvider.Spend(int record, int place)
        {
            int stock = StockOf(record, place) - 1;

            m_MemoryService.WriteByte(MemoryBank.Persistent, StockAddress(record, place), (byte)stock);

            if (stock == 0)
            {
                m_MemoryService.WriteUlong(MemoryBank.Persistent, SpellAddress(record, place), 0);
            }
        }

        private ulong SpellOf(int record, int place) => m_MemoryService.ReadUlong(MemoryBank.Persistent, SpellAddress(record, place));

        private int StockOf(int record, int place) => m_MemoryService.ReadByte(MemoryBank.Persistent, StockAddress(record, place));

        private ushort SpellAddress(int record, int place) => (ushort)(m_Roster.GetElementOffset(record) + m_SpellOffset + place * SPELL_SIZE);

        private ushort StockAddress(int record, int place) => (ushort)(m_Roster.GetElementOffset(record) + m_StockOffset + place);
    }
}
