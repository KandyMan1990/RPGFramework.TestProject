using RPGFramework.Core;
using RPGFramework.Core.Memory;
using RPGFramework.Core.SharedTypes;

namespace Test.Items
{
    /// <summary>The spells each member holds, by place: each roster record's <c>Spell</c> and how many of it, its <c>Stock</c>.</summary>
    public interface ISpellStockStore
    {
        /// <summary>How many places a member has.</summary>
        int PlaceCount { get; }

        /// <summary>The spell in a place, by its name's hash; 0 for an empty place.</summary>
        ulong GetSpell(int record, int place);

        /// <summary>How many of its spell a place holds.</summary>
        int GetStock(int record, int place);

        /// <summary>Puts so many of a spell in a place, in place of what it held; none of it empties the place.</summary>
        void SetPlace(int record, int place, ulong spell, int stock);
    }

    /// <summary><see cref="ISpellStockStore" /> over the variable map's roster. Bound by the global installer.</summary>
    public sealed class SpellStockStore : ISpellStockStore
    {
        private const string SPELL      = "Spell";
        private const string STOCK      = "Stock";
        private const int    PLACES     = 32;
        private const int    SPELL_SIZE = 8;

        private readonly IMemoryService     m_MemoryService;
        private readonly VariableDefinition m_Roster;
        private readonly int                m_SpellOffset;
        private readonly int                m_StockOffset;

        public SpellStockStore(IMemoryService memoryService, IVariableMap variableMap)
        {
            variableMap.TryGetVariable(CoreVariables.ROSTER, out VariableDefinition roster);

            m_MemoryService = memoryService;
            m_Roster        = roster;
            m_SpellOffset   = roster.GetFieldOffset(SPELL);
            m_StockOffset   = roster.GetFieldOffset(STOCK);
        }

        int ISpellStockStore.PlaceCount => PLACES;

        ulong ISpellStockStore.GetSpell(int record, int place)
        {
            return StockOf(record, place) > 0 ? m_MemoryService.ReadUlong(MemoryBank.Persistent, SpellAddress(record, place)) : 0;
        }

        int ISpellStockStore.GetStock(int record, int place) => StockOf(record, place);

        void ISpellStockStore.SetPlace(int record, int place, ulong spell, int stock)
        {
            m_MemoryService.WriteUlong(MemoryBank.Persistent, SpellAddress(record, place), stock > 0 ? spell : 0);
            m_MemoryService.WriteByte(MemoryBank.Persistent, StockAddress(record, place), (byte)stock);
        }

        private int StockOf(int record, int place) => m_MemoryService.ReadByte(MemoryBank.Persistent, StockAddress(record, place));

        private ushort SpellAddress(int record, int place) => (ushort)(m_Roster.GetElementOffset(record) + m_SpellOffset + place * SPELL_SIZE);

        private ushort StockAddress(int record, int place) => (ushort)(m_Roster.GetElementOffset(record) + m_StockOffset + place);
    }
}
