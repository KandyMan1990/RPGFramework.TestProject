using NUnit.Framework;
using RPGFramework.Core.PlayerLoop;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;

namespace Test.PlayModeTests
{
    /// <summary>
    /// The clock a run of use cases plays by: each frame is a sixtieth of a second to the game however soon it is drawn, so
    /// a run takes as long as its frames, not its fades. Whatever a use case waits for or measures is in this clock's
    /// seconds. A fixture with a frame length of its own gives it to <see cref="Time.captureDeltaTime" />, and
    /// <see cref="UseCaseInput.TearDown" /> puts the run's back.
    /// </summary>
    [SetUpFixture]
    [AutoStaticsCleanup]
    internal sealed partial class UseCaseClock
    {
        // Real time in a built player, whose fades and typing follow no other.
#if UNITY_EDITOR
        private const float FRAME = 1f / 60f;
#else
        private const float FRAME = 0f;
#endif

        private static float m_Now;

        private GameObject m_Counter;

        /// <summary>
        /// Seconds the game has played since the run began, the time scale leaving them alone, and while a module loads
        /// real ones, never faster than the game's.
        /// </summary>
        internal static float Now => m_Now;

        internal static void Restore()
        {
            Time.captureDeltaTime = FRAME;
        }

        /// <summary>
        /// Plays the rest of the use case in real time, for what Unity plays in it whatever a frame's length: a sound, a
        /// stylesheet's transition.
        /// </summary>
        internal static void PlayInRealTime()
        {
            Time.captureDeltaTime = 0f;
        }

        [OneTimeSetUp]
        public void Begin()
        {
            m_Now     = 0f;
            m_Counter = new GameObject(nameof(UseCaseClock));

            m_Counter.AddComponent<Counter>();
            Object.DontDestroyOnLoad(m_Counter);

            Restore();
        }

        [OneTimeTearDown]
        public void End()
        {
            Object.DestroyImmediate(m_Counter);
        }

        private sealed class Counter : MonoBehaviour
        {
            private void Update()
            {
                // Unity loads in real time however many frames are drawn meanwhile, so a limit counts a load's own seconds.
                m_Now += UseCaseGame.TakesInput() ? FrameTime.Unscaled : Mathf.Min(FrameTime.Unscaled, Time.unscaledDeltaTime);
            }

            // However the run ends, stopped partway too: Unity's own time would otherwise stay set for the next play.
            private void OnDestroy()
            {
                Time.captureDeltaTime = 0f;
            }
        }
    }
}
