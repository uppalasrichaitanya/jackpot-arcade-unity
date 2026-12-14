using System.Collections;
using UnityEngine;
using UnityEngine.UI;

namespace Jackpot
{
    public sealed class ReelView : MonoBehaviour
    {
        private const float IconSize = 88;
        private const float Step = 96;
        private const int BufferSize = 5;
        private readonly RawImage[] icons = new RawImage[BufferSize];
        private Texture[] symbols;
        private Image winTint;
        private float width;
        private float center;
        private int currentSymbol;

        public void Initialize(Texture[] art, int initialSymbol)
        {
            var rect = (RectTransform)transform;
            width = rect.rect.width;
            center = rect.rect.height / 2f;
            symbols = art;
            currentSymbol = initialSymbol;
            gameObject.AddComponent<RectMask2D>();

            for (int icon = 0; icon < icons.Length; icon++)
                icons[icon] = SlotUi.Art(transform, "Reel symbol", new Rect(0, 0, IconSize, IconSize), symbols[0]);

            winTint = SlotUi.Fill(transform, "Win highlight", new Rect(0, center - 46, width, 92),
                new Color(1f, 0.61f, 0.11f, 0f));
            Render(currentSymbol);
        }

        public IEnumerator SpinTo(int target, int turns, float duration)
        {
            SetWinHighlight(0);
            int distance = turns * symbols.Length + (target - currentSymbol + symbols.Length) % symbols.Length;

            float elapsed = 0;
            while (elapsed < duration)
            {
                Render(currentSymbol + ReelMotion.Distance(elapsed, duration, distance));
                yield return null;
                elapsed += Time.unscaledDeltaTime;
            }

            currentSymbol = target;
            Render(currentSymbol);
        }

        public void SetWinHighlight(float alpha)
        {
            var color = winTint.color;
            color.a = alpha;
            winTint.color = color;
        }

        private void Render(float position)
        {
            int baseSymbol = Mathf.FloorToInt(position);
            float fractional = position - baseSymbol;
            for (int i = 0; i < icons.Length; i++)
            {
                int offset = i - BufferSize / 2;
                int symbol = ((baseSymbol + offset) % symbols.Length + symbols.Length) % symbols.Length;
                icons[i].texture = symbols[symbol];
                icons[i].rectTransform.anchoredPosition = new Vector2(
                    (width - IconSize) / 2f, -(center - IconSize / 2f + (offset - fractional) * Step));
            }
        }
    }
}
