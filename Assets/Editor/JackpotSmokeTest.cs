using System;
using System.Globalization;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;

namespace Jackpot
{
    // Run with -batchmode -executeMethod Jackpot.JackpotSmokeTest.Run.
    [InitializeOnLoad]
    public static class JackpotSmokeTest
    {
        private const string StateKey = "JackpotSmokeTestRunning";
        private static double started;
        private static Button spin;
        private static int stage;

        static JackpotSmokeTest()
        {
            if (!SessionState.GetBool(StateKey, false))
                return;

            EditorApplication.update += Tick;
            started = EditorApplication.timeSinceStartup;
        }

        public static void Run()
        {
            if (!Application.isBatchMode)
                throw new InvalidOperationException("Run the play-mode smoke test from a separate batch editor.");
            EditorSceneManager.OpenScene("Assets/Scenes/Jackpot.unity");
            SessionState.SetBool(StateKey, true);
            EditorApplication.EnterPlaymode();
        }

        private static void Tick()
        {
            try
            {
                if (EditorApplication.timeSinceStartup - started > 30)
                    throw new InvalidOperationException("Timed out running a spin in play mode.");
                if (!EditorApplication.isPlaying)
                    return;
                if (stage == 0)
                {
                    spin = FindButton("Spin");
                    if (spin == null)
                        return;
                    VerifyStart();
                    stage = 1;
                    return;
                }
                if (spin.interactable)
                    VerifySettlement();
            }
            catch (Exception error)
            {
                Debug.LogException(error);
                Finish(1);
            }
        }

        private static void VerifyStart()
        {
            var cabinet = Resources.Load<Texture2D>("SlotArt/slot-machine1");
            Require(cabinet != null && cabinet.width == 816 && cabinet.height == 624, "Unexpected cabinet import size.");
            var lever = GameObject.Find("Lever knob").GetComponent<RawImage>();
            Require(lever.texture != null && lever.texture.name == "lever-knob", "The lever art did not load.");
            var reels = UnityEngine.Object.FindObjectsByType<ReelView>(FindObjectsSortMode.None);
            Require(reels.Length == 3 && reels.All(r => r.GetComponent<RectMask2D>() != null), "Three masked reels must exist.");
            Require(ReadCredits("CREDITS") == 500, "Unexpected starting credit balance.");

            FindButton("Bet 50").onClick.Invoke();
            spin.onClick.Invoke();
            Require(!spin.interactable, "Spin button stayed active during animation.");
            spin.onClick.Invoke();
            Require(ReadCredits("CREDITS") == 450, "The bet was not deducted exactly once.");
        }

        private static void VerifySettlement()
        {
            var reels = UnityEngine.Object.FindObjectsByType<ReelView>(FindObjectsSortMode.None);
            int[] symbols = reels.Select(reel =>
            {
                var center = reel.GetComponentsInChildren<RawImage>()[2];
                int index = int.Parse(center.texture.name.Substring("slot-symbol".Length));
                return index - 1;
            }).ToArray();
            int payout = SlotRules.Payout(symbols, 50);
            Require(ReadCredits("LAST WIN") == payout, "Payout does not match the stopped reels.");
            Require(ReadCredits("CREDITS") == 450 + payout, "Unexpected final balance.");
            FindButton("Reset credits").onClick.Invoke();
            Require(ReadCredits("CREDITS") == 500 && ReadCredits("LAST WIN") == 0, "Reset did not restore the starting state.");
            Debug.Log("Jackpot play-mode smoke test passed.");
            Finish(0);
        }

        private static int ReadCredits(string label)
        {
            var metric = GameObject.Find(label).transform;
            var value = metric.parent.GetChild(metric.GetSiblingIndex() + 1).GetComponent<Text>();
            return int.Parse(value.text, NumberStyles.AllowThousands, CultureInfo.CurrentCulture);
        }

        private static Button FindButton(string name) => GameObject.Find(name)?.GetComponent<Button>();

        private static void Require(bool condition, string reason)
        {
            if (!condition)
                throw new InvalidOperationException(reason);
        }

        private static void Finish(int status)
        {
            SessionState.EraseBool(StateKey);
            EditorApplication.update -= Tick;
            EditorApplication.Exit(status);
        }
    }
}
