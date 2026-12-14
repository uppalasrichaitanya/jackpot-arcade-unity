using System.Collections;
using UnityEngine;
using UnityEngine.EventSystems;

namespace Jackpot
{
    public sealed class SlotMachine : MonoBehaviour
    {
        [SerializeField] private ReelView reelPrefab;
        private static readonly int[] InitialSymbols = { 1, 2, 3 };
        private readonly SlotSession session = new SlotSession(new System.Random());
        private CabinetView view;
        private AudioSource audioSource;
        private AudioClip startSound;
        private AudioClip stopSound;
        private AudioClip winSound;
        private AudioClip jackpotSound;
        private Coroutine celebration;
        private int betIndex;
        private int stopped;
        private bool muted;

        private void Awake()
        {
            QualitySettings.vSyncCount = 1;
            Application.targetFrameRate = 60;
            CreateCamera();
            CreateEventSystem();
            audioSource = gameObject.AddComponent<AudioSource>();
            audioSource.playOnAwake = false;
            audioSource.volume = 0.56f;
            startSound = Resources.Load<AudioClip>("SlotSounds/Start");
            stopSound = Resources.Load<AudioClip>("SlotSounds/Stop");
            winSound = Resources.Load<AudioClip>("SlotSounds/Win");
            jackpotSound = Resources.Load<AudioClip>("SlotSounds/Jackpot");

            view = new CabinetView(transform, reelPrefab, InitialSymbols, PickBet, Spin, ResetCredits, ToggleSound);
            view.Message("READY TO SPIN", "Match three symbols on the center line.");
            Refresh();
        }

        private void Update()
        {
            if (Input.GetKeyDown(KeyCode.Space))
                Spin();
        }

        private void PickBet(int index)
        {
            if (session.IsSpinning)
                return;
            betIndex = index;
            Refresh();
        }

        private void Spin()
        {
            var outcome = session.StartSpin(betIndex);
            if (outcome == null)
                return;

            StopCelebration();
            stopped = 0;
            view.Message("REELS IN MOTION", "Watch the center line.");
            view.SetLever(true);
            Play(startSound);
            Refresh();

            for (int reel = 0; reel < SlotRules.ReelCount; reel++)
                StartCoroutine(AnimateReel(reel, outcome));
        }

        private IEnumerator AnimateReel(int reel, Spin outcome)
        {
            yield return view.Reels[reel].SpinTo(outcome.GetSymbol(reel), 4 + reel, 1.25f + reel * 0.31f);
            Play(stopSound);
            stopped++;
            if (stopped != SlotRules.ReelCount)
                yield break;

            view.SetLever(false);
            int payout = session.Settle(outcome);
            if (payout == 0)
            {
                string hint = session.Credits < SlotRules.GetBet(0)
                    ? "Reset for a fresh 500 credits."
                    : "Match any three symbols to win.";
                view.Message("NO MATCH", hint);
            }
            else
            {
                bool jackpot = outcome.GetSymbol(0) == 0;
                view.Message(jackpot ? "TRIPLE SEVEN!" : "THREE OF A KIND",
                    "+" + payout.ToString("N0") + " credits", true);
                Play(jackpot ? jackpotSound : winSound);
                celebration = StartCoroutine(Celebrate(jackpot));
            }

            Refresh();
        }

        private IEnumerator Celebrate(bool jackpot)
        {
            float duration = jackpot ? 2.4f : 1.5f;
            float time = 0;
            while (time < duration)
            {
                float pulse = 0.5f + 0.5f * Mathf.Sin(time * (jackpot ? 15f : 10f));
                view.LightPayline(0.45f + 0.55f * pulse);
                yield return null;
                time += Time.unscaledDeltaTime;
            }

            view.LightPayline(0.4f);
            celebration = null;
        }

        private void StopCelebration()
        {
            if (celebration != null)
            {
                StopCoroutine(celebration);
                celebration = null;
            }
            view.LightPayline(0);
        }

        private void ResetCredits()
        {
            if (!session.Reset())
                return;

            StopCelebration();
            view.Message("CREDITS RESET", "500 credits are ready to play.");
            betIndex = 0;
            Refresh();
        }

        private void ToggleSound()
        {
            muted = !muted;
            audioSource.mute = muted;
            view.SetSound(muted);
        }

        private void Refresh()
        {
            view.UpdateControls(session.Credits, session.LastWin, betIndex, session.IsSpinning);
        }

        private void Play(AudioClip clip)
        {
            if (!muted && clip != null)
                audioSource.PlayOneShot(clip);
        }

        private void CreateEventSystem()
        {
            if (FindAnyObjectByType<EventSystem>() != null)
                return;

            var eventSystem = new GameObject("Event System", typeof(EventSystem), typeof(StandaloneInputModule));
            eventSystem.transform.SetParent(transform, false);
            eventSystem.GetComponent<EventSystem>().sendNavigationEvents = false;
        }

        private void CreateCamera()
        {
            var backdrop = new GameObject("Backdrop Camera", typeof(Camera), typeof(AudioListener));
            backdrop.transform.SetParent(transform, false);
            var camera = backdrop.GetComponent<Camera>();
            camera.clearFlags = CameraClearFlags.SolidColor;
            camera.backgroundColor = SlotUi.Ink;
            camera.cullingMask = 0;
            camera.orthographic = true;
        }
    }
}
