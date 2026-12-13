using RPGFramework.Core.Spells;
using RPGFramework.Core.Store;

namespace Test.Items
{
    /// <summary>
    /// A stock of spells by place, as <see cref="ISpellStockStore" /> holds them: a place's spell listed while its stock
    /// lasts, the stock its number. A member in the party and standing can cast one, which takes one from the stock, the
    /// place emptying at 0. Bound by the global installer.
    /// </summary>
    public sealed class TestSpellProvider : ISpellProvider
    {
        private readonly ISpellStockStore m_Stock;
        private readonly IPartyStore      m_Party;
        private readonly IHitPointStore   m_HitPoints;

        public TestSpellProvider(ISpellStockStore stock, IPartyStore party, IHitPointStore hitPoints)
        {
            m_Stock     = stock;
            m_Party     = party;
            m_HitPoints = hitPoints;
        }

        int ISpellProvider.GetPlaceCount(int record) => m_Stock.PlaceCount;

        ulong ISpellProvider.GetSpell(int record, int place) => m_Stock.GetSpell(record, place);

        int ISpellProvider.GetNumber(int record, int place) => m_Stock.GetStock(record, place);

        bool ISpellProvider.CanCast(int record, int place)
        {
            return m_Stock.GetStock(record, place) > 0 && m_Party.FindSlot(m_Party.GetCharacter(record)) >= 0 && m_HitPoints.GetHitPoints(record) > 0;
        }

        void ISpellProvider.Spend(int record, int place)
        {
            ulong spell = m_Stock.GetSpell(record, place);
            int   stock = m_Stock.GetStock(record, place);

            m_Stock.SetPlace(record, place, spell, stock - 1);
        }
    }
}
