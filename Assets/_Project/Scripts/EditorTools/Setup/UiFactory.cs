using TMPro;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;

namespace ChaosTower.EditorTools.Setup
{
    // uGUI building blocks for the scene builders. Rects are anchored and pivoted at the same point.
    public static class UiFactory
    {
        public static RectTransform NewRect(string name, Transform parent, Vector2 anchor, Vector2 size, Vector2 position)
        {
            var go = new GameObject(name, typeof(RectTransform));
            go.transform.SetParent(parent, false);
            var rect = (RectTransform)go.transform;
            rect.anchorMin = rect.anchorMax = rect.pivot = anchor;
            rect.sizeDelta = size;
            rect.anchoredPosition = position;
            return rect;
        }

        public static RectTransform NewStretch(string name, Transform parent)
        {
            var go = new GameObject(name, typeof(RectTransform));
            go.transform.SetParent(parent, false);
            var rect = (RectTransform)go.transform;
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.offsetMin = rect.offsetMax = Vector2.zero;
            return rect;
        }

        // Fills the parent; uses the TMP default font (Russo One with outline and shadow, Tools → Setup → Build Font).
        public static TextMeshProUGUI AddText(RectTransform parent, string text, float size,
            TextAlignmentOptions alignment = TextAlignmentOptions.Center)
        {
            RectTransform rect = NewStretch("Label", parent);
            var label = rect.gameObject.AddComponent<TextMeshProUGUI>();
            label.text = text;
            label.fontSize = size;
            label.alignment = alignment;
            label.color = Color.white;
            label.raycastTarget = false;
            label.enableAutoSizing = true; // never larger than size; shrinks only when the text does not fit its rect
            label.fontSizeMax = size;
            label.fontSizeMin = size * 0.45f;
            return label;
        }

        public static Image AddImage(RectTransform rect, Sprite sprite, Color color, bool sliced = false)
        {
            var image = rect.gameObject.AddComponent<Image>();
            image.sprite = sprite;
            image.color = color;
            if (sliced)
                image.type = UnityEngine.UI.Image.Type.Sliced;
            return image;
        }

        public static Button AddButton(RectTransform rect, Sprite sprite, Color color, string text, float textSize,
            out TextMeshProUGUI label, out Image background)
        {
            // A darker plate under the face (a pressed-down «3D» edge) and a soft gloss over its upper half.
            RectTransform shadow = NewStretch("Shadow", rect);
            shadow.offsetMin = new Vector2(0f, -10f);
            shadow.offsetMax = new Vector2(0f, -10f);
            AddImage(shadow, sprite, new Color(0.05f, 0.04f, 0.12f, 0.35f), sliced: true).raycastTarget = false;
            background = AddImage(NewStretch("Face", rect), sprite, color, sliced: true);
            RectTransform gloss = NewStretch("Gloss", rect);
            gloss.anchorMin = new Vector2(0f, 0.52f);
            gloss.offsetMin = new Vector2(6f, 0f);
            gloss.offsetMax = new Vector2(-6f, -5f);
            AddImage(gloss, sprite, new Color(1f, 1f, 1f, 0.14f), sliced: true).raycastTarget = false;
            var button = rect.gameObject.AddComponent<Button>();
            button.targetGraphic = background;
            label = AddText(rect, text, textSize);
            return button;
        }

        public static void Set(Object target, string property, Object value)
        {
            var so = new SerializedObject(target);
            SerializedProperty p = so.FindProperty(property);
            if (p == null)
            {
                Debug.LogError($"[UiFactory] В {target.GetType().Name} нет поля {property}.");
                return;
            }
            p.objectReferenceValue = value;
            so.ApplyModifiedPropertiesWithoutUndo();
        }

        public static void SetArray(Object target, string property, Object[] values)
        {
            var so = new SerializedObject(target);
            SerializedProperty list = so.FindProperty(property);
            list.arraySize = values.Length;
            for (int i = 0; i < values.Length; i++)
                list.GetArrayElementAtIndex(i).objectReferenceValue = values[i];
            so.ApplyModifiedPropertiesWithoutUndo();
        }
    }
}
