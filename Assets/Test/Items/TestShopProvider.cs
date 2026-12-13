using RPGFramework.Core;
using RPGFramework.Core.Databases;
using RPGFramework.Core.Memory;
using RPGFramework.Core.Shops;

namespace Test.Items
{
    /// <summary>
    /// Every shop sells at half its price while the variable map's <c>ShopDiscount</c> is on, and gives what it always does
    /// for what the party sells. Bound by the global installer.
    /// </summary>
    public sealed class TestShopProvider : IShopProvider
    {
        private const string SHOP_DISCOUNT = "ShopDiscount";

        private readonly IMemoryService     m_MemoryService;
        private readonly VariableDefinition m_Discount;

        public TestShopProvider(IMemoryService memoryService, IVariableMap variableMap)
        {
            variableMap.TryGetVariable(SHOP_DISCOUNT, out VariableDefinition discount);

            m_MemoryService = memoryService;
            m_Discount      = discount;
        }

        uint IShopProvider.GetPrice(ulong shop, IGoodsDefinition goods, uint price)
        {
            bool discounted = m_MemoryService.ReadBool(m_Discount.Bank, (ushort)m_Discount.Offset);

            return discounted ? price / 2 : price;
        }

        uint IShopProvider.GetSellPrice(ulong shop, IGoodsDefinition goods, uint price) => price;
    }
}
