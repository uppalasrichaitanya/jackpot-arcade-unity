using System;
using UnityEngine;
using UnityEngine.UI;

namespace Jackpot
{
    internal sealed class CabinetView
    {
        private static readonly string[] SymbolNames = { "Triple seven", "Cherries", "Bell", "Triple BAR" };
        private static readonly Color ButtonDark = new Color32(41, 40, 68, 255);
        private static readonly Color Shadow = new Color32(12, 12, 31, 255);
        private readonly SlotUi ui = new SlotUi();
        private readonly Button[] betButtons = new Button[3];
        private readonly Text[] betLabels = new Text[3];
        private readonly Text[] payouts = new Text[SlotRules.SymbolCount];
        private readonly Texture[] symbols = new Texture[SlotRules.SymbolCount];
        private readonly Image[] payline = new Image[2];
        private readonly RectTransform stage;
        private Button spinButton;
        private Button leverButton;
        private Button resetButton;
        private Text soundText;
        private Text spinText;
        private Text balanceText;
        private Text winText;
        private Text messageTitle;
        private Text messageHint;
        private RectTransform leverKnob;
        private RectTransform leverShaft;

        internal ReelView[] Reels { get; } = new ReelView[SlotRules.ReelCount];

        internal CabinetView(Transform parent, ReelView reelPrefab, int[] initialSymbols,
            Action<int> pickBet, Action spin, Action reset, Action toggleSound)
        {
            for (int index = 0; index < symbols.Length; index++)
                symbols[index] = LoadTexture("slot-symbol" + (index + 1));

            var canvas = new GameObject("Cabinet UI", typeof(RectTransform), typeof(Canvas),
                typeof(CanvasScaler), typeof(GraphicRaycaster));
            canvas.transform.SetParent(parent, false);
            canvas.GetComponent<Canvas>().renderMode = RenderMode.ScreenSpaceOverlay;
            var scaler = canvas.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1280, 760);
            scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.Expand;

            var background = SlotUi.Art(canvas.transform, "Arcade background", new Rect(), LoadTexture("bg_gradient"));
            background.rectTransform.anchorMin = Vector2.zero;
            background.rectTransform.anchorMax = Vector2.one;
            background.rectTransform.offsetMin = background.rectTransform.offsetMax = Vector2.zero;
            background.color = new Color32(122, 112, 166, 255);

            stage = SlotUi.MakeRect(canvas.transform, "Game layout", new Rect(0, 0, 1280, 760));
            stage.anchorMin = stage.anchorMax = stage.pivot = new Vector2(0.5f, 0.5f);
            stage.anchoredPosition = Vector2.zero;

            BuildHeader(toggleSound);
            BuildCabinet(reelPrefab, initialSymbols, spin);
            BuildControls(pickBet, spin, reset);
        }

        private static Texture LoadTexture(string name)
        {
            var texture = Resources.Load<Texture2D>("SlotArt/" + name);
            if (texture == null)
                throw new InvalidOperationException("Missing slot artwork: " + name);
            texture.filterMode = FilterMode.Point;
            return texture;
        }

        private void BuildHeader(Action toggleSound)
        {
            SlotUi.Fill(stage, "Brand accent", new Rect(90, 42, 4, 31), SlotUi.Gold);
            ui.Label(stage, "JACKPOT ARCADE", new Rect(106, 39, 380, 36), 26, SlotUi.Text, display: true);
            SlotUi.Fill(stage, "Header divider", new Rect(90, 85, 1100, 1), SlotUi.Line);
            var button = ui.Action(stage, "Toggle sound", new Rect(1076, 42, 114, 32), ButtonDark,
                () => toggleSound());
            soundText = ui.Label(button.transform, "SOUND ON", new Rect(0, 0, 114, 32), 14, SlotUi.Text,
                TextAnchor.MiddleCenter, strong: true);
        }

        private void BuildCabinet(ReelView reelPrefab, int[] initialSymbols, Action spin)
        {
            var machine = SlotUi.MakeRect(stage, "Slot cabinet", new Rect(91, 107, 668, 624));
            var cabinet = LoadTexture("slot-machine1");
            SlotUi.Fill(machine, "Cabinet floor shadow", new Rect(11, 616, 656, 10), Shadow);
            SlotUi.Region(machine, "Cabinet body", new Rect(0, 0, 551, 624), cabinet,
                new Rect(137, 0, 551, 624));
            SlotUi.Region(machine, "Lever mounting plate", new Rect(550, 526, 65, 98), cabinet,
                new Rect(687, 526, 65, 98));

            leverShaft = SlotUi.Fill(machine, "Lever shaft", new Rect(585, 359, 21, 193),
                new Color32(103, 119, 166, 255)).rectTransform;
            SlotUi.Fill(leverShaft, "Lever shaft highlight", new Rect(3, 0, 4, 185),
                new Color32(168, 189, 221, 255));

            leverKnob = SlotUi.Region(machine, "Lever knob", new Rect(551, 313, 94, 96), cabinet,
                new Rect(688, 313, 94, 96)).rectTransform;
            leverButton = ui.Action(machine, "Spin with lever", new Rect(549, 310, 100, 103), Color.clear,
                () => spin());

            for (int index = 0; index < Reels.Length; index++)
            {
                Rect window = new Rect(92 + 130 * index, 248, 108, 205);
                var position = SlotUi.MakeRect(machine, "Reel " + (index + 1), window);
                var reel = UnityEngine.Object.Instantiate(reelPrefab, position);
                var rect = (RectTransform)reel.transform;
                rect.offsetMin = rect.offsetMax = Vector2.zero;
                reel.Initialize(symbols, initialSymbols[index]);
                Reels[index] = reel;
            }

            payline[0] = SlotUi.Fill(machine, "Left payline marker", new Rect(65, 348, 21, 4), SlotUi.Gold);
            payline[1] = SlotUi.Fill(machine, "Right payline marker", new Rect(465, 348, 21, 4), SlotUi.Gold);
            SlotUi.Fill(machine, "Result display", new Rect(66, 558, 421, 63), Shadow);
            messageTitle = ui.Label(machine, "", new Rect(68, 564, 417, 30), 26, SlotUi.Text,
                TextAnchor.MiddleCenter, display: true);
            messageHint = ui.Label(machine, "", new Rect(68, 594, 417, 19), 17, SlotUi.Muted,
                TextAnchor.MiddleCenter);
        }

        private void BuildControls(Action<int> pickBet, Action spin, Action reset)
        {
            var control = SlotUi.MakeRect(stage, "Spin controls", new Rect(783, 107, 407, 624));
            SlotUi.Fill(control, "Controls outline", new Rect(0, 0, 407, 624), SlotUi.Line);
            SlotUi.Fill(control, "Controls panel", new Rect(1, 1, 405, 622), SlotUi.Panel);
            SlotUi.Fill(control, "Controls accent", new Rect(1, 1, 405, 2), SlotUi.Gold);
            SlotUi.Fill(control, "Balance backing", new Rect(24, 24, 359, 94), SlotUi.Ink);
            SlotUi.Fill(control, "Balance divider", new Rect(202, 42, 1, 58), SlotUi.Line);

            ui.Label(control, "CREDITS", new Rect(42, 34, 135, 25), 16, SlotUi.Violet, strong: true);
            balanceText = ui.Label(control, "", new Rect(42, 55, 135, 50), 42, SlotUi.Text, display: true);
            ui.Label(control, "LAST WIN", new Rect(225, 34, 135, 25), 16, SlotUi.Violet, strong: true);
            winText = ui.Label(control, "", new Rect(225, 55, 135, 50), 42, SlotUi.Gold, display: true);

            ui.Label(control, "BET PER SPIN", new Rect(24, 132, 359, 23), 16, SlotUi.Violet, strong: true);
            for (int index = 0; index < betButtons.Length; index++)
            {
                int bet = index;
                betButtons[index] = ui.Action(control, "Bet " + SlotRules.GetBet(index),
                    new Rect(24 + 123 * index, 163, 113, 46), ButtonDark, () => pickBet(bet));
                betLabels[index] = ui.Label(betButtons[index].transform, SlotRules.GetBet(index).ToString(),
                    new Rect(0, 0, 113, 45), 23, SlotUi.Text, TextAnchor.MiddleCenter, display: true);
            }

            SlotUi.Fill(control, "Paytable divider", new Rect(24, 230, 359, 1), SlotUi.Line);
            ui.Label(control, "PAYTABLE", new Rect(24, 241, 177, 35), 27, SlotUi.Text, display: true);
            ui.Label(control, "CENTER LINE", new Rect(218, 249, 165, 21), 14, SlotUi.Violet,
                TextAnchor.MiddleRight, strong: true);
            for (int index = 0; index < payouts.Length; index++)
            {
                int y = 282 + 45 * index;
                if (index == 0)
                    SlotUi.Fill(control, "Jackpot row", new Rect(24, y, 359, 40), ButtonDark);
                SlotUi.Art(control, SymbolNames[index] + " icon", new Rect(33, y + 5, 30, 30), symbols[index]);
                ui.Label(control, SymbolNames[index], new Rect(73, y, 175, 40), 19, SlotUi.Text, strong: true);
                ui.Label(control, SlotRules.GetMultiplier(index) + "x", new Rect(231, y, 64, 40), 17, SlotUi.Muted,
                    TextAnchor.MiddleRight);
                payouts[index] = ui.Label(control, "", new Rect(300, y, 72, 40), 22, SlotUi.Gold,
                    TextAnchor.MiddleRight, display: true);
            }

            spinButton = ui.Action(control, "Spin", new Rect(24, 480, 359, 63), SlotUi.Gold, () => spin());
            spinText = ui.Label(spinButton.transform, "SPIN", new Rect(0, 0, 359, 62), 33, SlotUi.Ink,
                TextAnchor.MiddleCenter, display: true);
            ui.Label(control, "SPACE to spin", new Rect(24, 553, 190, 29), 16, SlotUi.Muted);
            resetButton = ui.Action(control, "Reset credits", new Rect(243, 554, 140, 29), ButtonDark, () => reset());
            ui.Label(resetButton.transform, "RESET CREDITS", new Rect(0, 0, 140, 29), 14, SlotUi.Text,
                TextAnchor.MiddleCenter, strong: true);
            ui.Label(control, "Simulated credits", new Rect(24, 589, 359, 24), 15, SlotUi.Muted,
                TextAnchor.MiddleCenter);
        }

        internal void Message(string title, string detail, bool win = false)
        {
            messageTitle.text = title;
            messageTitle.color = win ? SlotUi.Gold : SlotUi.Text;
            messageHint.text = detail;
        }

        internal void SetLever(bool pulled)
        {
            leverKnob.anchoredPosition = new Vector2(pulled ? 543 : 551, pulled ? -423 : -313);
            leverShaft.anchoredPosition = new Vector2(pulled ? 581 : 585, pulled ? -458 : -359);
            leverShaft.sizeDelta = new Vector2(21, pulled ? 94 : 193);
            var highlight = (RectTransform)leverShaft.GetChild(0);
            highlight.sizeDelta = new Vector2(4, pulled ? 86 : 185);
        }

        internal void LightPayline(float amount)
        {
            foreach (var reel in Reels)
                reel.SetWinHighlight(amount * 0.24f);

            float alpha = Mathf.Lerp(0.64f, 1f, amount);
            foreach (var marker in payline)
            {
                var color = marker.color;
                color.a = alpha;
                marker.color = color;
            }
        }

        internal void SetSound(bool muted)
        {
            soundText.text = muted ? "SOUND OFF" : "SOUND ON";
        }

        internal void UpdateControls(long credits, int win, int betIndex, bool playing)
        {
            int bet = SlotRules.GetBet(betIndex);
            balanceText.text = credits.ToString("N0");
            winText.text = win.ToString("N0");
            spinButton.interactable = leverButton.interactable = !playing && credits >= bet;
            resetButton.interactable = !playing;
            spinText.text = playing ? "SPINNING…" : "SPIN";

            for (int index = 0; index < betButtons.Length; index++)
            {
                bool selected = index == betIndex;
                betButtons[index].interactable = !playing && credits >= SlotRules.GetBet(index);
                betButtons[index].image.color = selected ? SlotUi.Gold : ButtonDark;
                betLabels[index].color = selected ? SlotUi.Ink : SlotUi.Text;
            }

            for (int index = 0; index < payouts.Length; index++)
                payouts[index].text = (bet * SlotRules.GetMultiplier(index)).ToString("N0");
        }
    }
}
