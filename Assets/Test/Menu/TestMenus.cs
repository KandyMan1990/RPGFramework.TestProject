using RPGFramework.Hashing;

namespace Test.Menu
{
    /// <summary>The test project's own menus, each name beside its hash.</summary>
    internal static class TestMenus
    {
        internal const string COUNTER = "TestCounter";

        internal static readonly ulong Counter = Fnv1a64.Hash(COUNTER);
    }
}
