using System.Collections;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using UnityEngine.UIElements;

namespace Test.PlayModeTests.SystemAndModules
{
    /// <summary>
    /// UseCaseBattleSpoils, the module router's config opening the victory screens over the battle.
    /// </summary>
    [PrebuildSetup("Test.PlayModeTests.Editor.UseCaseBundles")]
    internal sealed class WhenTheSpoilsAreOverTheArena
    {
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

        // How far apart the battle's background and the menu's camera's are, in green, at the least.
        private const float APART = 0.1f;

        private RenderTexture m_Texture;

        [UnityTest]
        public IEnumerator ThenTheBattleIsStillLoadedWithoutItsUI()
        {
            yield return UseCaseSpoils.Win(m_Input, UseCaseSpoils.SPOILS);

            bool          loaded = SceneManager.GetSceneByName(UseCaseGame.BATTLE_SCENE).isLoaded;
            VisualElement ui     = BattleUI();
            bool          shown  = ui == null || UseCaseUI.IsDisplayed(ui);

            yield return UseCaseSpoils.Leave();

            Assert.That(loaded, Is.True, "the battle under the victory screens");
            Assert.That(shown, Is.False, "its own UI hidden");
        }

        [UnityTest]
        public IEnumerator ThenTheArenaIsDrawnBeneathThem()
        {
            yield return UseCaseSpoils.Win(m_Input, UseCaseSpoils.SPOILS);

            Camera battle = CameraOf(UseCaseGame.BATTLE_SCENE);
            Camera menu   = CameraOf(UseCaseGame.TITLE_SCENE);

            // Both cameras drawn to one texture, as they are to one screen, and its corner read, where no arena stands.
            m_Texture            = new RenderTexture(64, 36, 24);
            battle.targetTexture = m_Texture;
            menu.targetTexture   = m_Texture;

            yield return null;
            yield return null;
            yield return null;

            float drawn    = CornerOf(m_Texture).g;
            float expected = battle.backgroundColor.g;
            float covering = menu.backgroundColor.g;

            battle.targetTexture = null;
            menu.targetTexture   = null;

            yield return UseCaseSpoils.Leave();

            Object.DestroyImmediate(m_Texture);

            Assert.That(Mathf.Abs(expected - covering), Is.GreaterThan(APART), "the two backgrounds told apart");
            Assert.That(drawn, Is.EqualTo(expected).Within(APART / 2f), "the battle's camera drawn after the menu's");
        }

        [UnityTest]
        public IEnumerator ThenOnlyTheFieldIsLeftAfterTheLastPress()
        {
            yield return UseCaseSpoils.Win(m_Input, UseCaseSpoils.SPOILS);
            yield return UseCaseSpoils.Leave();

            Assert.That(SceneManager.GetSceneByName(UseCaseGame.BATTLE_SCENE).isLoaded, Is.False, "the battle gone with the screens");
        }

        [UnityTest]
        public IEnumerator ThenTheBattleIsNeverHiddenAsTheyOpen()
        {
            yield return UseCaseSpoils.StartBattle(m_Input, UseCaseSpoils.SPOILS);
            yield return Wait.Until(() => !UseCaseField.IsCovered(), 5f, "the battle was revealed");

            bool hidden = false;

            yield return Wait.Until(() =>
                                    {
                                        hidden |= UseCaseField.IsCovered();

                                        return UseCaseSpoils.IsPageShown && UseCaseSpoils.IsPageIn;
                                    }, 15f, "the battle was won and the first page came in");

            yield return UseCaseSpoils.Leave();

            Assert.That(hidden, Is.False, "no cover over the battle between its end and the page");
        }

        private static VisualElement BattleUI()
        {
            PanelRenderer[] panels = Object.FindObjectsByType<PanelRenderer>();

            for (int i = 0; i < panels.Length; i++)
            {
                if (panels[i].gameObject.scene.name == UseCaseGame.BATTLE_SCENE)
                {
                    return UseCaseUI.Root(panels[i]).Q("Root");
                }
            }

            return null;
        }

        private static Camera CameraOf(string scene)
        {
            Camera[] cameras = Object.FindObjectsByType<Camera>();

            for (int i = 0; i < cameras.Length; i++)
            {
                if (cameras[i].gameObject.scene.name == scene)
                {
                    return cameras[i];
                }
            }

            return null;
        }

        private static Color CornerOf(RenderTexture texture)
        {
            RenderTexture active = RenderTexture.active;
            Texture2D     read   = new Texture2D(1, 1, TextureFormat.RGBA32, false);

            RenderTexture.active = texture;
            read.ReadPixels(new Rect(0f, 0f, 1f, 1f), 0, 0);
            RenderTexture.active = active;

            Color corner = read.GetPixel(0, 0);

            Object.DestroyImmediate(read);

            return corner;
        }
    }
}
