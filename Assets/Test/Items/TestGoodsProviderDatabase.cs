using RPGFramework.Core.Databases;
using RPGFramework.Core.Shops;

namespace Test.Items
{
    /// <summary>What the test project's shops sell beyond items and equipment: its spells. Bound by the global installer.</summary>
    public sealed class TestGoodsProviderDatabase : IGoodsProviderDatabase
    {
        private readonly IGoodsProvider[] m_Providers;

        public TestGoodsProviderDatabase(ISpellDatabaseLoader spells, ISpellStockStore stock)
        {
            m_Providers = new IGoodsProvider[] { new TestSpellGoods(spells, stock) };
        }

        IGoodsProvider[] IGoodsProviderDatabase.Providers => m_Providers;
    }
}
