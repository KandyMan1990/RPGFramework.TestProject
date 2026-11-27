using RPGFramework.Field;

namespace Test.PlayModeTests
{
    /// <summary>
    /// A game's own follower driver keeping the party hidden inside the leader, placing no one, as the field module's
    /// inside-the-leader driver does: bound globally, it shows the field's side of a hidden party.
    /// </summary>
    internal sealed class UseCaseHiddenFollowers : IFollowerDriver
    {
        bool IFollowerDriver.ShowsFollowers => false;

        void IFollowerDriver.Reset(IFollowerParty party)
        {
        }

        void IFollowerDriver.Gather(IFollowerParty party)
        {
        }

        void IFollowerDriver.Tick(IFollowerParty party, float deltaTime)
        {
        }
    }
}
