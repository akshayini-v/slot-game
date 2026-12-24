using UnityEngine;
using UnityEngine.UI;

namespace SlotGame.EditorTools
{
    /// <summary>Creates UI objects: empty boxes, pictures, texts and buttons.</summary>
    internal static class UIFactory
    {
        /// <summary>Creates a UI object. Its position is measured from the middle of the parent.</summary>
        public static RectTransform CreateRect(string name, Transform parent, Vector2 position, Vector2 size)
        {
            var gameObject = new GameObject(name, typeof(RectTransform));
            var rect = gameObject.GetComponent<RectTransform>();
            rect.SetParent(parent, false);
            rect.anchoredPosition = position;
            rect.sizeDelta = size;
            return rect;
        }

        /// <summary>Makes the object as big as its parent.</summary>
        public static void Stretch(RectTransform rect)
        {
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.anchoredPosition = Vector2.zero;
            rect.sizeDelta = Vector2.zero;
        }

        public static Image CreateImage(string name, Transform parent, string spriteName, Vector2 position, Vector2 size)
        {
            Image image = CreateRect(name, parent, position, size).gameObject.AddComponent<Image>();
            image.sprite = EditorHelpers.LoadSprite(spriteName);
            image.raycastTarget = false; // Only buttons need to feel clicks.
            return image;
        }

        /// <summary>A picture whose corners keep their shape at any size.</summary>
        public static Image CreatePanel(string name, Transform parent, string spriteName, Vector2 position, Vector2 size)
        {
            Image image = CreateImage(name, parent, spriteName, position, size);
            image.type = Image.Type.Sliced;
            image.pixelsPerUnitMultiplier = 2f;
            return image;
        }

        public static Text CreateText(string name, Transform parent, string content, int fontSize, Color color,
            Vector2 position, Vector2 size, TextAnchor alignment = TextAnchor.MiddleCenter)
        {
            Text text = CreateRect(name, parent, position, size).gameObject.AddComponent<Text>();
            text.font = EditorHelpers.Load<Font>(ProjectPaths.Font);
            text.text = content;
            text.fontSize = fontSize;
            text.color = color;
            text.alignment = alignment;
            text.raycastTarget = false;
            text.horizontalOverflow = HorizontalWrapMode.Wrap;
            text.verticalOverflow = VerticalWrapMode.Overflow;
            return text;
        }

        /// <summary>A button with a different picture for each state (normal, hover, pressed, disabled).</summary>
        public static Button CreateSpriteButton(string name, Transform parent, string spriteName,
            Vector2 position, Vector2 size, bool hasDisabledSprite = true)
        {
            Image image = CreateImage(name, parent, spriteName + "Normal", position, size);
            image.raycastTarget = true;

            Button button = image.gameObject.AddComponent<Button>();
            button.targetGraphic = image;
            button.transition = Selectable.Transition.SpriteSwap;
            button.spriteState = new SpriteState
            {
                highlightedSprite = EditorHelpers.LoadSprite(spriteName + "Hover"),
                pressedSprite = EditorHelpers.LoadSprite(spriteName + "Pressed"),
                disabledSprite = hasDisabledSprite ? EditorHelpers.LoadSprite(spriteName + "Disabled") : null
            };
            DisableKeyboardNavigation(button);
            return button;
        }

        /// <summary>A button made from a panel and a text. Its color changes with its state.</summary>
        public static Button CreateTextButton(string name, Transform parent, string label, int fontSize,
            Vector2 position, Vector2 size)
        {
            Image image = CreatePanel(name, parent, "Box", position, size);
            image.raycastTarget = true;
            Button button = image.gameObject.AddComponent<Button>();
            button.targetGraphic = image;
            DisableKeyboardNavigation(button);
            CreateText("Label", image.transform, label, fontSize, Color.white, Vector2.zero, size);
            return button;
        }

        /// <summary>Stops a clicked button from staying selected (and highlighted).</summary>
        public static void DisableKeyboardNavigation(Button button)
        {
            button.navigation = new Navigation { mode = Navigation.Mode.None };
        }
    }
}
