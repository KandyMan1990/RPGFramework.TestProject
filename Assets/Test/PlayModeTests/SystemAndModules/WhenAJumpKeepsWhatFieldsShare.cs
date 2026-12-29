using System;
using System.Collections;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

namespace Test.PlayModeTests.SystemAndModules
{
    /// <summary>
    /// UseCaseSystem, whose player is in a bundle other fields share: its gateway, by spawn point 0, jumps to a field using the
    /// same one, itself again, and UseCaseBattleWon, by spawn point 4, leaves it for a battle.
    /// </summary>
    [PrebuildSetup("Test.PlayModeTests.Editor.UseCaseBundles")]
    internal sealed class WhenAJumpKeepsWhatFieldsShare
    {
        private const string SHARED = "shared-";

        private UseCaseInput m_Input;

        [SetUp]
        public void SetUp()
        {
            m_Input = new UseCaseInput();
        }

        [TearDown]
        public void TearDown()
        {
            m_Input.TearDown();
        }

        [UnityTest]
        public IEnumerator ThenItIsNotLoadedAgain()
        {
            yield return UseCaseGame.Enter(UseCaseField.SYSTEM, 0);

            AssetBundle[] before = LoadedShared();

            Assert.IsNotEmpty(before, "the field uses a shared bundle");

            GameObject entered = UseCaseField.Loaded().gameObject;

            m_Input.Hold(m_Input.Keyboard.dKey);

            yield return Wait.Until(() => entered == null, 10f, "the player walked into the gateway and left the field");

            m_Input.Release(m_Input.Keyboard.dKey);

            yield return Wait.Until(() => UseCaseField.Loaded() != null, 10f, "the field loaded again");

            CollectionAssert.AreEquivalent(before, LoadedShared());
        }

        [UnityTest]
        public IEnumerator ThenItGoesOnceNoFieldFollows()
        {
            yield return UseCaseGame.Enter(UseCaseField.SYSTEM, 4);

            yield return m_Input.Talk();

            yield return Wait.Until(() => UseCaseGame.Scene == UseCaseGame.BATTLE_SCENE, 10f, "the battle started");

            CollectionAssert.IsEmpty(LoadedShared());

            yield return Wait.Until(() => UseCaseGame.Scene == UseCaseGame.FIELD_SCENE && UseCaseField.Loaded() != null, 15f, "the battle was won and the field came back");

            Assert.IsNotEmpty(LoadedShared(), "the field took its shared bundles again");
        }

        // One loaded again would be another object, and the one from before destroyed.
        private static AssetBundle[] LoadedShared()
        {
            AssetBundle[] loaded = Array.Empty<AssetBundle>();

            foreach (AssetBundle bundle in AssetBundle.GetAllLoadedAssetBundles())
            {
                if (bundle.name.StartsWith(SHARED, StringComparison.Ordinal))
                {
                    Array.Resize(ref loaded, loaded.Length + 1);
                    loaded[^1] = bundle;
                }
            }

            return loaded;
        }
    }
}
