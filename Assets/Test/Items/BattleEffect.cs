using RPGFramework.Battle.SharedTypes;
using RPGFramework.Battle.SharedTypes.Stores;
using RPGFramework.Core.Databases;
using RPGFramework.Core.Items;
using RPGFramework.Core.Store;
using RPGFramework.Menu.SharedTypes.Constants;

namespace Test.Items
{
    /// <summary>
    /// Starts a battle from the menu: the encounter and the arena the item's arguments name, on no one, refused while a
    /// countdown is shown.
    /// </summary>
    internal sealed class BattleEffect : IItemEffect
    {
        private readonly IBattleArgsStore m_BattleArgs;
        private readonly ICountdownStore  m_Countdown;

        internal BattleEffect(IBattleArgsStore battleArgs, ICountdownStore countdown)
        {
            m_BattleArgs = battleArgs;
            m_Countdown  = countdown;
        }

        bool IItemEffect.CanUse(ItemDefinition item) => !m_Countdown.IsShown;

        bool IItemEffect.Changes(ItemDefinition item, int record) => false;

        EffectResult IItemEffect.Use(ItemDefinition item, int record)
        {
            ulong      encounter = unchecked((ulong)item.FirstArgument);
            ulong      arena     = unchecked((ulong)item.SecondArgument);
            BattleArgs args      = new BattleArgs(encounter, arena, BattleFlags.DEFAULT, 0);

            m_BattleArgs.Set(args);

            return EffectResult.FromOutcome(MenuOutcomes.START_BATTLE);
        }
    }
}
