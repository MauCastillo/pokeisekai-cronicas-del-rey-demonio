using PokeIsekai.Data;
using PokeIsekai.Domain.Models;
using PokeIsekai.Presentation.Theme;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace PokeIsekai.Presentation.UI.Widgets
{
    public static class UiFactory
    {
        private static Sprite _solidSprite;

        public static Sprite GetSolidSprite()
        {
            if (_solidSprite != null) return _solidSprite;
            var tex = new Texture2D(4, 4, TextureFormat.RGBA32, false);
            var px = new Color[16];
            for (int i = 0; i < px.Length; i++) px[i] = Color.white;
            tex.SetPixels(px);
            tex.Apply();
            _solidSprite = Sprite.Create(tex, new Rect(0, 0, 4, 4), new Vector2(0.5f, 0.5f));
            return _solidSprite;
        }

        public static RectTransform CreatePanel(string name, Transform parent, Color bgColor, bool raycast = true)
        {
            var go = new GameObject(name, typeof(RectTransform), typeof(Image));
            go.transform.SetParent(parent, false);
            var rt = go.GetComponent<RectTransform>();
            rt.anchorMin = Vector2.zero;
            rt.anchorMax = Vector2.one;
            rt.offsetMin = Vector2.zero;
            rt.offsetMax = Vector2.zero;
            var img = go.GetComponent<Image>();
            img.sprite = GetSolidSprite();
            img.color = bgColor;
            img.raycastTarget = raycast;
            return rt;
        }

        public static void AddInkBorder(GameObject target, Color borderColor, float thickness = 3f)
        {
            var outline = target.GetComponent<Outline>() ?? target.AddComponent<Outline>();
            outline.effectColor = borderColor;
            outline.effectDistance = new Vector2(thickness, -thickness);
        }

        public static TextMeshProUGUI CreateAdaptiveText(
            string name,
            Transform parent,
            string text,
            float minFontSize,
            float maxFontSize,
            Color color,
            TextAlignmentOptions align = TextAlignmentOptions.Left,
            FontStyles style = FontStyles.Normal)
        {
            var go = new GameObject(name, typeof(RectTransform), typeof(TextMeshProUGUI));
            go.transform.SetParent(parent, false);
            var tmp = go.GetComponent<TextMeshProUGUI>();
            tmp.text = text;
            tmp.color = color;
            tmp.alignment = align;
            tmp.fontStyle = style;
            tmp.enableAutoSizing = true;
            tmp.fontSizeMin = minFontSize;
            tmp.fontSizeMax = maxFontSize;
            tmp.fontSize = maxFontSize;
            tmp.textWrappingMode = TextWrappingModes.Normal;
            tmp.overflowMode = TextOverflowModes.Ellipsis;
            tmp.raycastTarget = false;
            return tmp;
        }

        public static (Button button, TextMeshProUGUI label, Image icon) CreateTouchButton(
            string name,
            Transform parent,
            string text,
            Color bgColor,
            Color borderColor,
            Sprite iconSprite = null,
            float minFont = 16f,
            float maxFont = 26f)
        {
            var go = new GameObject(name, typeof(RectTransform), typeof(Image), typeof(Button));
            go.transform.SetParent(parent, false);
            var img = go.GetComponent<Image>();
            img.sprite = GetSolidSprite();
            img.color = bgColor;
            img.raycastTarget = true;

            AddInkBorder(go, borderColor, 3f);

            var btn = go.GetComponent<Button>();
            var colors = btn.colors;
            colors.normalColor = Color.white;
            colors.highlightedColor = new Color(1.12f, 1.12f, 1.12f, 1f);
            colors.pressedColor = new Color(0.82f, 0.82f, 0.85f, 1f);
            colors.disabledColor = new Color(0.45f, 0.45f, 0.50f, 0.65f);
            btn.colors = colors;

            // Ensure touch target >= 48dp (at 1080p ref, >= 64px)
            var le = go.AddComponent<LayoutElement>();
            le.minHeight = 64f;
            le.minWidth = 140f;

            Image iconImg = null;
            if (iconSprite != null)
            {
                var iconGo = new GameObject("Icon", typeof(RectTransform), typeof(Image));
                iconGo.transform.SetParent(go.transform, false);
                var irt = iconGo.GetComponent<RectTransform>();
                irt.anchorMin = new Vector2(0f, 0.15f);
                irt.anchorMax = new Vector2(0f, 0.85f);
                irt.pivot = new Vector2(0f, 0.5f);
                irt.anchoredPosition = new Vector2(12f, 0f);
                irt.sizeDelta = new Vector2(44f, 0f);
                iconImg = iconGo.GetComponent<Image>();
                iconImg.sprite = iconSprite;
                iconImg.preserveAspect = true;
                iconImg.raycastTarget = false;
            }

            var txt = CreateAdaptiveText("Label", go.transform, text, minFont, maxFont, Palette.BoneText,
                iconSprite != null ? TextAlignmentOptions.MidlineLeft : TextAlignmentOptions.Center, FontStyles.Bold);
            var trt = txt.rectTransform;
            trt.anchorMin = Vector2.zero;
            trt.anchorMax = Vector2.one;
            trt.offsetMin = new Vector2(iconSprite != null ? 64f : 12f, 6f);
            trt.offsetMax = new Vector2(-12f, -6f);

            return (btn, txt, iconImg);
        }

        public static PokemonCardView CreatePokedexCard(string name, Transform parent)
        {
            var root = CreatePanel(name, parent, Palette.PanelSlate, true);
            AddInkBorder(root.gameObject, Palette.InkBlack, 3f);

            var le = root.gameObject.AddComponent<LayoutElement>();
            le.minHeight = 148f;
            le.minWidth = 280f;

            var btn = root.gameObject.AddComponent<Button>();
            var ring = CreatePanel("SelectionRing", root, Palette.TarnishedGold, false);
            var ringImg = ring.GetComponent<Image>();
            ringImg.enabled = false;
            AddInkBorder(ring.gameObject, Palette.ShinyGold, 4f);
            ringImg.color = new Color(1f, 0.85f, 0.35f, 0.14f);

            var portraitGo = new GameObject("Portrait", typeof(RectTransform), typeof(Image));
            portraitGo.transform.SetParent(root, false);
            var prt = portraitGo.GetComponent<RectTransform>();
            prt.anchorMin = new Vector2(0f, 0.08f);
            prt.anchorMax = new Vector2(0f, 0.92f);
            prt.pivot = new Vector2(0f, 0.5f);
            prt.anchoredPosition = new Vector2(10f, 0f);
            prt.sizeDelta = new Vector2(116f, 0f);
            var portrait = portraitGo.GetComponent<Image>();
            portrait.preserveAspect = true;
            portrait.raycastTarget = false;

            var nameTmp = CreateAdaptiveText("Name", root, "Pokemon", 18f, 26f, Palette.BoneText, TextAlignmentOptions.MidlineLeft, FontStyles.Bold);
            var nrt = nameTmp.rectTransform;
            nrt.anchorMin = new Vector2(0f, 0.58f);
            nrt.anchorMax = new Vector2(1f, 0.92f);
            nrt.offsetMin = new Vector2(134f, 0f);
            nrt.offsetMax = new Vector2(-96f, -4f);

            var metaTmp = CreateAdaptiveText("Meta", root, "Meta", 14f, 18f, Palette.AshMutedText, TextAlignmentOptions.MidlineLeft);
            var mrt = metaTmp.rectTransform;
            mrt.anchorMin = new Vector2(0f, 0.34f);
            mrt.anchorMax = new Vector2(1f, 0.58f);
            mrt.offsetMin = new Vector2(134f, 0f);
            mrt.offsetMax = new Vector2(-14f, 0f);

            // Type 1, Type 2, Gender, Shiny icons at top right
            Image MakeMiniIcon(string n, float rightOffset)
            {
                var g = new GameObject(n, typeof(RectTransform), typeof(Image));
                g.transform.SetParent(root, false);
                var r = g.GetComponent<RectTransform>();
                r.anchorMin = new Vector2(1f, 1f);
                r.anchorMax = new Vector2(1f, 1f);
                r.pivot = new Vector2(1f, 1f);
                r.anchoredPosition = new Vector2(-rightOffset, -8f);
                r.sizeDelta = new Vector2(28f, 28f);
                var im = g.GetComponent<Image>();
                im.preserveAspect = true;
                im.raycastTarget = false;
                return im;
            }

            var shinyIcon = MakeMiniIcon("Shiny", 10f);
            var genderIcon = MakeMiniIcon("Gender", 42f);
            var type2Icon = MakeMiniIcon("Type2", 74f);
            var type1Icon = MakeMiniIcon("Type1", 106f);

            // HP & XP Bars
            Image MakeBar(string n, float yMin, float yMax, Color fillCol)
            {
                var bg = CreatePanel(n + "_Bg", root, Palette.InkBlack, false);
                bg.anchorMin = new Vector2(0f, yMin);
                bg.anchorMax = new Vector2(1f, yMax);
                bg.offsetMin = new Vector2(134f, 0f);
                bg.offsetMax = new Vector2(-14f, 0f);

                var fill = CreatePanel(n + "_Fill", bg, fillCol, false);
                var im = fill.GetComponent<Image>();
                im.type = Image.Type.Filled;
                im.fillMethod = Image.FillMethod.Horizontal;
                im.fillAmount = 1f;
                return im;
            }

            var hpFill = MakeBar("HP", 0.18f, 0.30f, Palette.HealEmerald);
            var xpFill = MakeBar("XP", 0.07f, 0.14f, Palette.InfoCyan);

            var card = root.gameObject.AddComponent<PokemonCardView>();
            card.ConfigureRefs(root.GetComponent<Image>(), portrait, type1Icon, type2Icon, genderIcon, shinyIcon,
                nameTmp, metaTmp, hpFill, xpFill, ringImg, btn);
            return card;
        }
    }
}
