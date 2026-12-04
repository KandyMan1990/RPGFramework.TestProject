using RPGFramework.Core.Databases;
using RPGFramework.Core.Items;
using Unity.Mathematics;

namespace Test.Items
{
    /// <summary>Raises a member's HP by the item's first argument, its amount, up to their maximum.</summary>
    internal sealed class HealEffect : IItemEffect
    {
        private readonly RosterHp m_Hp;

        internal HealEffect(RosterHp hp)
        {
            m_Hp = hp;
        }

        bool IItemEffect.CanUse(ItemDefinition item) => true;

        bool IItemEffect.Changes(ItemDefinition item, int record) => m_Hp.IsBelowMax(record);

        byte IItemEffect.Use(ItemDefinition item, int record)
        {
            long healed = math.min(m_Hp.Hp(record) + item.FirstArgument, m_Hp.MaxHp(record));

            m_Hp.SetHp(record, (ushort)healed);

            return 0;
        }
    }
}
