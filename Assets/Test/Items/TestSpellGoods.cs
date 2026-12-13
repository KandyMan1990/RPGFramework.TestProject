using System;
using System.Threading.Tasks;
using RPGFramework.Core.Databases;
using RPGFramework.Core.Shops;
using UnityEngine;

namespace Test.Items
{
    /// <summary>
    /// Spells sold by number, each for a member chosen first: a member takes up to 100 of one, in the place holding it or
    /// the first empty one, and none with neither. No shop takes one back.
    /// </summary>
    internal sealed class TestSpellGoods : IGoodsProvider
    {
        private const int STOCK_MAXIMUM = 100;

        private readonly ISpellDatabaseLoader m_Loader;
        private readonly ISpellStockStore     m_Stock;

        private ISpellDatabase m_Spells;

        internal TestSpellGoods(ISpellDatabaseLoader loader, ISpellStockStore stock)
        {
            m_Loader = loader;
            m_Stock  = stock;
            m_Spells = null;
        }

        ulong IGoodsProvider.Source => GoodsSources.Spells;

        GoodsPurchase IGoodsProvider.Purchase => GoodsPurchase.MemberThenHowMany;

        string[] IGoodsProvider.SheetNames => m_Spells.SheetNames;

        async Task IGoodsProvider.LoadAsync()
        {
            m_Spells = await m_Loader.LoadAsync();
        }

        void IGoodsProvider.Unload()
        {
            m_Spells = null;
        }

        bool IGoodsProvider.TryGetDefinition(ulong goods, out IGoodsDefinition definition)
        {
            bool found = m_Spells.TryGetDefinition(goods, out SpellDefinition spell);

            definition = spell;

            return found;
        }

        Sprite IGoodsProvider.GetKindIcon(ulong kind) => null;

        int IGoodsProvider.GetCount(ulong goods) => 0;

        int IGoodsProvider.GetRoom(ulong goods, int record)
        {
            int place = FindPlace(record, goods);

            return place >= 0 ? STOCK_MAXIMUM - m_Stock.GetStock(record, place) : 0;
        }

        void IGoodsProvider.Add(ulong goods, int record, int count)
        {
            int place = FindPlace(record, goods);

            m_Stock.SetPlace(record, place, goods, m_Stock.GetStock(record, place) + count);
        }

        ulong[] IGoodsProvider.GetCarried() => Array.Empty<ulong>();

        // The place holding the spell, or else the first empty one; -1 with neither.
        private int FindPlace(int record, ulong spell)
        {
            int empty = -1;

            for (int i = 0; i < m_Stock.PlaceCount; i++)
            {
                ulong held = m_Stock.GetSpell(record, i);

                if (held == spell)
                {
                    return i;
                }

                if (held == 0 && empty < 0)
                {
                    empty = i;
                }
            }

            return empty;
        }
    }
}
