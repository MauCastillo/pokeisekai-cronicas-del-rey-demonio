using System;
using System.Collections.Generic;
using PokeIsekai.Data;
using PokeIsekai.Domain.Models;
using PokeIsekai.Presentation.Audio;
using PokeIsekai.Presentation.Theme;
using PokeIsekai.Presentation.UI.Widgets;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace PokeIsekai.Presentation.UI.Screens
{
    public sealed class ForbiddenChroniclesUI : MonoBehaviour
    {
        private GameObject _root;
        private Transform _chapterListContent;
        private TextMeshProUGUI _chapterTitleText;
        private TextMeshProUGUI _chapterBodyText;
        private Image _demonPortrait;
        private readonly List<GameObject> _chapterButtons = new List<GameObject>();

        private EmbeddedGameDatabase _db;
        private PokemonAssetCacheService _assets;
        private AudioManager _audio;
        private bool _isBuilt;

        public void Initialize(Transform canvasParent, EmbeddedGameDatabase db, PokemonAssetCacheService assets, AudioManager audio, Action onClose)
        {
            _db = db;
            _assets = assets;
            _audio = audio;
            if (!_isBuilt) BuildUi(canvasParent, onClose);
            Hide();
        }

        private void BuildUi(Transform canvasParent, Action onClose)
        {
            _isBuilt = true;
            var root = UiFactory.CreatePanel("ForbiddenChroniclesScreen", canvasParent, Palette.ObsidianBg, true);
            _root = root.gameObject;

            var header = UiFactory.CreateAdaptiveText("Header", root, "LIBRO DE CRÓNICAS PROHIBIDAS", 26f, 40f,
                Palette.ShinyGold, TextAlignmentOptions.MidlineLeft, FontStyles.Bold);
            header.rectTransform.anchorMin = new Vector2(0.04f, 0.87f);
            header.rectTransform.anchorMax = new Vector2(0.75f, 0.97f);
            header.rectTransform.offsetMin = Vector2.zero;
            header.rectTransform.offsetMax = Vector2.zero;

            var (closeBtn, _, _) = UiFactory.CreateTouchButton("CloseChronicles", root, "VOLVER",
                Palette.CrimsonAccent, Palette.TarnishedGold, null, 18f, 24f);
            closeBtn.GetComponent<RectTransform>().anchorMin = new Vector2(0.78f, 0.87f);
            closeBtn.GetComponent<RectTransform>().anchorMax = new Vector2(0.96f, 0.96f);
            closeBtn.GetComponent<RectTransform>().offsetMin = Vector2.zero;
            closeBtn.GetComponent<RectTransform>().offsetMax = Vector2.zero;
            closeBtn.onClick.AddListener(() => { _audio?.PlaySfx("sfx_ui_click"); Hide(); onClose?.Invoke(); });

            // Left Chapter Index
            var scrollGo = new GameObject("ChaptersScroll", typeof(RectTransform), typeof(ScrollRect), typeof(Image));
            scrollGo.transform.SetParent(root, false);
            var scrt = scrollGo.GetComponent<RectTransform>();
            scrt.anchorMin = new Vector2(0.04f, 0.06f);
            scrt.anchorMax = new Vector2(0.38f, 0.84f);
            scrt.offsetMin = Vector2.zero;
            scrt.offsetMax = Vector2.zero;
            scrollGo.GetComponent<Image>().color = Palette.PanelSlate;

            var vp = new GameObject("Viewport", typeof(RectTransform), typeof(RectMask2D));
            vp.transform.SetParent(scrollGo.transform, false);
            var vprt = vp.GetComponent<RectTransform>();
            vprt.anchorMin = Vector2.zero;
            vprt.anchorMax = Vector2.one;
            vprt.offsetMin = Vector2.zero;
            vprt.offsetMax = Vector2.zero;

            var content = new GameObject("ListContent", typeof(RectTransform), typeof(VerticalLayoutGroup), typeof(ContentSizeFitter));
            content.transform.SetParent(vp.transform, false);
            var crt = content.GetComponent<RectTransform>();
            crt.anchorMin = new Vector2(0f, 1f);
            crt.anchorMax = new Vector2(1f, 1f);
            crt.pivot = new Vector2(0.5f, 1f);
            crt.offsetMin = Vector2.zero;
            crt.offsetMax = Vector2.zero;
            var vlg = content.GetComponent<VerticalLayoutGroup>();
            vlg.spacing = 10f;
            vlg.padding = new RectOffset(10, 10, 10, 10);
            vlg.childControlWidth = true;
            vlg.childControlHeight = false;
            var csf = content.GetComponent<ContentSizeFitter>();
            csf.verticalFit = ContentSizeFitter.FitMode.PreferredSize;

            var sr = scrollGo.GetComponent<ScrollRect>();
            sr.viewport = vprt;
            sr.content = crt;
            sr.horizontal = false;
            _chapterListContent = content.transform;

            // Right Lore Page
            var page = UiFactory.CreatePanel("LorePage", root, Palette.PanelSlate, false);
            page.anchorMin = new Vector2(0.40f, 0.06f);
            page.anchorMax = new Vector2(0.96f, 0.84f);
            page.offsetMin = Vector2.zero;
            page.offsetMax = Vector2.zero;
            UiFactory.AddInkBorder(page.gameObject, Palette.TarnishedGold, 4f);

            var pGo = new GameObject("ChapterPortrait", typeof(RectTransform), typeof(Image));
            pGo.transform.SetParent(page, false);
            var prt = pGo.GetComponent<RectTransform>();
            prt.anchorMin = new Vector2(0.04f, 0.62f);
            prt.anchorMax = new Vector2(0.28f, 0.94f);
            prt.offsetMin = Vector2.zero;
            prt.offsetMax = Vector2.zero;
            _demonPortrait = pGo.GetComponent<Image>();
            _demonPortrait.preserveAspect = true;

            _chapterTitleText = UiFactory.CreateAdaptiveText("ChapterTitle", page, "Selecciona un capítulo",
                22f, 32f, Palette.ShinyGold, TextAlignmentOptions.MidlineLeft, FontStyles.Bold);
            _chapterTitleText.rectTransform.anchorMin = new Vector2(0.30f, 0.68f);
            _chapterTitleText.rectTransform.anchorMax = new Vector2(0.95f, 0.94f);
            _chapterTitleText.rectTransform.offsetMin = Vector2.zero;
            _chapterTitleText.rectTransform.offsetMax = Vector2.zero;

            _chapterBodyText = UiFactory.CreateAdaptiveText("ChapterBody", page, "",
                18f, 26f, Palette.BoneText, TextAlignmentOptions.TopLeft);
            _chapterBodyText.rectTransform.anchorMin = new Vector2(0.05f, 0.06f);
            _chapterBodyText.rectTransform.anchorMax = new Vector2(0.95f, 0.60f);
            _chapterBodyText.rectTransform.offsetMin = Vector2.zero;
            _chapterBodyText.rectTransform.offsetMax = Vector2.zero;
        }

        public void Open(MetaProgressionData meta)
        {
            _root.SetActive(true);
            foreach (var g in _chapterButtons) Destroy(g);
            _chapterButtons.Clear();

            var defeatedSet = meta != null ? new HashSet<int>(meta.DefeatedDemonKingIds) : new HashSet<int>();

            foreach (var wc in _db.WorldChapters)
            {
                var captured = wc;
                var (btn, _, _) = UiFactory.CreateTouchButton($"World_{wc.Id}", _chapterListContent, wc.Title,
                    Palette.PanelElevated, Palette.TarnishedGold, _assets.LoadIconSprite("icon_book_open"), 14f, 19f);
                btn.onClick.AddListener(() => ShowChapter(captured.Title, captured.Body, null));
                _chapterButtons.Add(btn.gameObject);
            }

            foreach (var dk in _db.DemonKings)
            {
                bool unlocked = defeatedSet.Contains(dk.PokemonId);
                var captured = dk;
                string label = unlocked ? dk.ChronicleTitle : $"[Sellado] {dk.Name} ({dk.PrimaryType})";
                var (btn, _, _) = UiFactory.CreateTouchButton($"DK_{dk.PokemonId}", _chapterListContent, label,
                    unlocked ? Palette.Hex("#36131D") : Palette.ObsidianBg,
                    unlocked ? Palette.ShinyGold : Palette.AshMutedText,
                    _assets.LoadIconSprite(unlocked ? "icon_book_open" : "icon_book_locked"), 14f, 19f);
                btn.interactable = unlocked;
                btn.onClick.AddListener(() => ShowChapter(captured.ChronicleTitle,
                    $"{captured.Title}\n\n{captured.ChronicleBody}",
                    _assets.LoadPokemon2DSprite(captured.PokemonId, false)));
                _chapterButtons.Add(btn.gameObject);
            }

            if (_db.WorldChapters.Count > 0)
            {
                ShowChapter(_db.WorldChapters[0].Title, _db.WorldChapters[0].Body, null);
            }
        }

        private void ShowChapter(string title, string body, Sprite portrait)
        {
            _audio?.PlaySfx("sfx_comic_whoosh");
            _chapterTitleText.text = title;
            _chapterBodyText.text = body;
            _demonPortrait.gameObject.SetActive(portrait != null);
            if (portrait != null) _demonPortrait.sprite = portrait;
        }

        public void Hide()
        {
            if (_root != null) _root.SetActive(false);
        }
    }
}
