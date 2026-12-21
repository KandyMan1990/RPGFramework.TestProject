using RPGFramework.Hashing;

namespace Test.Menu
{
    /// <summary>The shops the test project's own menus open, each name beside its hash.</summary>
    internal static class TestShops
    {
        internal const string GENERAL_STORE = "GeneralStore";

        internal static readonly ulong GeneralStore = Fnv1a64.Hash(GENERAL_STORE);
    }
}
