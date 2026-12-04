using RPGFramework.Core.Databases;
using RPGFramework.Core.Items;
using RPGFramework.Core.Store;

namespace Test.Items
{
    /// <summary>Restores every member's HP to their maximum, only where saving is allowed, as at a save point.</summary>
    internal sealed class CampEffect : IItemEffect
    {
        private readonly RosterHp          m_Hp;
        private readonly ISaveEnabledStore m_SaveEnabled;

        internal CampEffect(RosterHp hp, ISaveEnabledStore saveEnabled)
        {
            m_Hp          = hp;
            m_SaveEnabled = saveEnabled;
        }

        bool IItemEffect.CanUse(ItemDefinition item) => m_SaveEnabled.IsSaveEnabled;

        bool IItemEffect.Changes(ItemDefinition item, int record) => m_Hp.IsBelowMax(record);

        byte IItemEffect.Use(ItemDefinition item, int record)
        {
            m_Hp.SetHp(record, m_Hp.MaxHp(record));

            return 0;
        }
    }
}
