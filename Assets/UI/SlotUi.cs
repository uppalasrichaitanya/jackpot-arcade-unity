using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace Jackpot
{
    internal sealed class SlotUi
    {
        internal static readonly Color Ink = new Color32(13, 13, 29, 255);
        internal static readonly Color Panel = new Color32(24, 24, 47, 255);
        internal static readonly Color Line = new Color32(60, 58, 94, 255);
        internal static readonly Color Text = new Color32(248, 242, 229, 255);
        internal static readonly Color Muted = new Color32(180, 176, 201, 255);
        internal static readonly Color Gold = new Color32(255, 192, 96, 255);
        internal static readonly Color Violet = new Color32(169, 157, 246, 255);

        private readonly Font body = LoadFont("Barlow-Regular");
        private readonly Font medium = LoadFont("Barlow-SemiBold");
        private readonly Font title = LoadFont("BarlowCondensed-Bold");

        private static Font LoadFont(string name)
        {
            return Resources.Load<Font>("SlotFonts/" + name)
                ?? Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        }

        internal static RectTransform MakeRect(Transform parent, string name, Rect box)
        {
            var child = new GameObject(name, typeof(RectTransform));
            var rect = (RectTransform)child.transform;
            rect.SetParent(parent, false);
            rect.anchorMin = rect.anchorMax = rect.pivot = new Vector2(0, 1);
            rect.anchoredPosition = new Vector2(box.x, -box.y);
            rect.sizeDelta = box.size;
            return rect;
        }

        internal static Image Fill(Transform parent, string name, Rect box, Color color)
        {
            var image = MakeRect(parent, name, box).gameObject.AddComponent<Image>();
            image.color = color;
            image.raycastTarget = false;
            return image;
        }

        internal static RawImage Art(Transform parent, string name, Rect box, Texture texture)
        {
            var image = MakeRect(parent, name, box).gameObject.AddComponent<RawImage>();
            image.texture = texture;
            image.raycastTarget = false;
            return image;
        }

        internal static RawImage Region(Transform parent, string name, Rect box, Texture texture, Rect source)
        {
            var image = Art(parent, name, box, texture);
            image.uvRect = new Rect(source.x / texture.width, 1 - source.yMax / texture.height,
                source.width / texture.width, source.height / texture.height);
            return image;
        }

        internal Text Label(Transform parent, string value, Rect box, int size, Color color,
            TextAnchor anchor = TextAnchor.MiddleLeft, bool display = false, bool strong = false)
        {
            var text = MakeRect(parent, value, box).gameObject.AddComponent<Text>();
            text.font = display ? title : strong ? medium : body;
            text.text = value;
            text.fontSize = size;
            text.color = color;
            text.alignment = anchor;
            text.raycastTarget = false;
            text.horizontalOverflow = HorizontalWrapMode.Overflow;
            text.verticalOverflow = VerticalWrapMode.Overflow;
            return text;
        }

        internal Button Action(Transform parent, string name, Rect box, Color normal, UnityAction onClick)
        {
            var image = Fill(parent, name, box, normal);
            image.raycastTarget = true;
            var button = image.gameObject.AddComponent<Button>();
            button.targetGraphic = image;
            var colors = button.colors;
            colors.normalColor = Color.white;
            colors.highlightedColor = new Color(1f, 0.93f, 0.83f);
            colors.pressedColor = new Color(0.84f, 0.78f, 0.72f);
            colors.selectedColor = colors.highlightedColor;
            colors.disabledColor = new Color(0.64f, 0.64f, 0.70f, 0.87f);
            colors.fadeDuration = 0.09f;
            button.colors = colors;
            // Space is handled by the game, so an old UI selection cannot submit a second action.
            button.navigation = new Navigation { mode = Navigation.Mode.None };
            button.onClick.AddListener(onClick);
            return button;
        }
    }
}
