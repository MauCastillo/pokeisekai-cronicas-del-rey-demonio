using System;
using System.Collections.Generic;
using System.Linq;
using PokeIsekai.Data;
using PokeIsekai.Domain.Models;
using PokeIsekai.Domain.Services;
using PokeIsekai.Presentation.Audio;
using PokeIsekai.Presentation.Theme;
using PokeIsekai.Presentation.UI.Widgets;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace PokeIsekai.Presentation.UI.Screens
{
    public sealed class OverworldHudUI : MonoBehaviour
    {
        private GameObject _root;
        private TextMeshProUGUI _realmTitleText;
        private TextMeshProUGUI _demonKingOmenText;
        private TextMeshProUGUI _bonus1Text;
        private TextMeshProUGUI _bonus2Text;
        private TextMeshProUGUI _bonus5Text;
        private GameObject _skullBadgeObj;
        private TextMeshProUGUI _skullAttemptText;

        private GameObject _signpostModal;
        private TextMeshProUGUI _signpostText;
        private GameObject _bestiaryModal;
        private Transform _bestiaryGridContent;
        private readonly List<PokemonCardView> _bestiaryCards = new List<PokemonCardView>();

        private EmbeddedGameDatabase _db;
        private PokemonAssetCacheService _assets;
        private AudioManager _audio;
        private RunState _run;
        private Action _onEnterCurrentNode;
        private Action _onPause;
        private bool _isBuilt;

        public bool IsSkullIndicatorActive => _skullBadgeObj != null && _skullBadgeObj.activeSelf;
        public string RealmTitle => _realmTitleText != null ? _realmTitleText.text : string.Empty;

        public void Initialize(
            Transform canvasParent,
            EmbeddedGameDatabase db,
            PokemonAssetCacheService assets,
            AudioManager audio,
            Action onEnterCurrentNode,
            Action onPause)
        {
            _db = db;
            _assets = assets;
            _audio = audio;
            _onEnterCurrentNode = onEnterCurrentNode;
            _onPause = onPause;
            if (!_isBuilt) BuildUi(canvasParent);
            Hide();
        }

        private void BuildUi(Transform canvasParent)
        {
            _isBuilt = true;
            var root = UiFactory.CreatePanel("OverworldHud", canvasParent, Color.clear, false);
            _root = root.gameObject;

            // Top Bar
            var topBar = UiFactory.CreatePanel("TopHudBar", root, Palette.ScrimDark, false);
            topBar.anchorMin = new Vector2(0.02f, 0.83f);
            topBar.anchorMax = new Vector2(0.98f, 0.98f);
            topBar.offsetMin = Vector2.zero;
            topBar.offsetMax = Vector2.zero;
            UiFactory.AddInkBorder(topBar.gameObject, Palette.TarnishedGold, 3f);

            _realmTitleText = UiFactory.CreateAdaptiveText("RealmTitle", topBar, "Reino Escondido en las Profundidades",
                20f, 30f, Palette.ShinyGold, TextAlignmentOptions.MidlineLeft, FontStyles.Bold);
            _realmTitleText.rectTransform.anchorMin = new Vector2(0.02f, 0.48f);
            _realmTitleText.rectTransform.anchorMax = new Vector2(0.46f, 0.94f);
            _realmTitleText.rectTransform.offsetMin = Vector2.zero;
            _realmTitleText.rectTransform.offsetMax = Vector2.zero;

            _demonKingOmenText = UiFactory.CreateAdaptiveText("DemonKingOmen", topBar, "Amenaza: ...",
                14f, 20f, Palette.AshMutedText, TextAlignmentOptions.MidlineLeft);
            _demonKingOmenText.rectTransform.anchorMin = new Vector2(0.02f, 0.06f);
            _demonKingOmenText.rectTransform.anchorMax = new Vector2(0.46f, 0.48f);
            _demonKingOmenText.rectTransform.offsetMin = Vector2.zero;
            _demonKingOmenText.rectTransform.offsetMax = Vector2.zero;

            // Bonus Relics Display with Icons
            (TextMeshProUGUI txt, RectTransform rt) MakeRelicChip(string n, string iconKey, float xMin, float xMax)
            {
                var chip = UiFactory.CreatePanel(n, topBar, Palette.PanelSlate, false);
                chip.anchorMin = new Vector2(xMin, 0.14f);
                chip.anchorMax = new Vector2(xMax, 0.86f);
                chip.offsetMin = Vector2.zero;
                chip.offsetMax = Vector2.zero;
                var ico = new GameObject("Icon", typeof(RectTransform), typeof(Image));
                ico.transform.SetParent(chip, false);
                var irt = ico.GetComponent<RectTransform>();
                irt.anchorMin = new Vector2(0.05f, 0.1f);
                irt.anchorMax = new Vector2(0.45f, 0.9f);
                irt.offsetMin = Vector2.zero;
                irt.offsetMax = Vector2.zero;
                var img = ico.GetComponent<Image>();
                img.sprite = _assets.LoadIconSprite(iconKey);
                img.preserveAspect = true;
                var t = UiFactory.CreateAdaptiveText("Count", chip, "0", 18f, 24f, Palette.BoneText, TextAlignmentOptions.Center, FontStyles.Bold);
                t.rectTransform.anchorMin = new Vector2(0.45f, 0.1f);
                t.rectTransform.anchorMax = new Vector2(0.95f, 0.9f);
                t.rectTransform.offsetMin = Vector2.zero;
                t.rectTransform.offsetMax = Vector2.zero;
                return (t, chip);
            }

            (_bonus1Text, _) = MakeRelicChip("Relic1", "bonus_1_bronze_rune", 0.47f, 0.55f);
            (_bonus2Text, _) = MakeRelicChip("Relic2", "bonus_2_silver_seal", 0.56f, 0.64f);
            (_bonus5Text, _) = MakeRelicChip("Relic5", "bonus_5_crimson_gold_relic", 0.65f, 0.73f);

            // Demon King Attempts Skull Indicator
            var skullPanel = UiFactory.CreatePanel("DemonSkullIndicator", topBar, Palette.Hex("#360A14"), false);
            skullPanel.anchorMin = new Vector2(0.74f, 0.12f);
            skullPanel.anchorMax = new Vector2(0.91f, 0.88f);
            skullPanel.offsetMin = Vector2.zero;
            skullPanel.offsetMax = Vector2.zero;
            UiFactory.AddInkBorder(skullPanel.gameObject, Palette.CrimsonGlow, 2f);
            var skIco = new GameObject("SkullIco", typeof(RectTransform), typeof(Image));
            skIco.transform.SetParent(skullPanel, false);
            var sirt = skIco.GetComponent<RectTransform>();
            sirt.anchorMin = new Vector2(0.04f, 0.1f);
            sirt.anchorMax = new Vector2(0.28f, 0.9f);
            sirt.offsetMin = Vector2.zero;
            sirt.offsetMax = Vector2.zero;
            skIco.GetComponent<Image>().sprite = _assets.LoadIconSprite("icon_demon_skull");
            skIco.GetComponent<Image>().preserveAspect = true;
            _skullAttemptText = UiFactory.CreateAdaptiveText("SkullTxt", skullPanel, "Intento 1/3", 13f, 18f, Palette.CrimsonGlow, TextAlignmentOptions.Center, FontStyles.Bold);
            _skullAttemptText.rectTransform.anchorMin = new Vector2(0.30f, 0.05f);
            _skullAttemptText.rectTransform.anchorMax = new Vector2(0.96f, 0.95f);
            _skullAttemptText.rectTransform.offsetMin = Vector2.zero;
            _skullAttemptText.rectTransform.offsetMax = Vector2.zero;
            _skullBadgeObj = skullPanel.gameObject;
            _skullBadgeObj.SetActive(false);

            var (pauseBtn, _, _) = UiFactory.CreateTouchButton("PauseBtn", topBar, "", Palette.PanelSlate, Palette.AshMutedText,
                _assets.LoadIconSprite("icon_pause"), 14f, 18f);
            var pbrt = pauseBtn.GetComponent<RectTransform>();
            pbrt.anchorMin = new Vector2(0.92f, 0.12f);
            pbrt.anchorMax = new Vector2(0.985f, 0.88f);
            pbrt.offsetMin = Vector2.zero;
            pbrt.offsetMax = Vector2.zero;
            pauseBtn.onClick.AddListener(() => { _audio?.PlaySfx("sfx_ui_click"); _onPause?.Invoke(); });

            // Bottom Action Bar (Touch-Friendly Mobile Landscape)
            var bottomRow = new GameObject("BottomOverworldActions", typeof(RectTransform), typeof(HorizontalLayoutGroup));
            bottomRow.transform.SetParent(root, false);
            var brt = bottomRow.GetComponent<RectTransform>();
            brt.anchorMin = new Vector2(0.05f, 0.03f);
            brt.anchorMax = new Vector2(0.95f, 0.15f);
            brt.offsetMin = Vector2.zero;
            brt.offsetMax = Vector2.zero;
            var hlg = bottomRow.GetComponent<HorizontalLayoutGroup>();
            hlg.spacing = 16f;
            hlg.childControlWidth = true;
            hlg.childControlHeight = true;
            hlg.childForceExpandWidth = true;

            var (teamBtn, _, _) = UiFactory.CreateTouchButton("OpenTeamBtn", bottomRow.transform, "Equipo / Bestiario",
                Palette.PanelSlate, Palette.InfoCyan, _assets.LoadIconSprite("icon_achievement"), 16f, 22f);
            teamBtn.onClick.AddListener(() => { _audio?.PlaySfx("sfx_ui_click"); OpenBestiary(); });

            var (signBtn, _, _) = UiFactory.CreateTouchButton("ReadSignBtn", bottomRow.transform, "Leer Epitafio",
                Palette.PanelSlate, Palette.TarnishedGold, _assets.LoadIconSprite("icon_signpost"), 16f, 22f);
            signBtn.onClick.AddListener(() =>
            {
                _audio?.PlaySfx("sfx_comic_whoosh");
                if (_run != null) ShowSignpost(_run.CurrentRealm, Mathf.Clamp(_run.CurrentNodeIndex, 0, 2));
            });

            var (enterBtn, _, _) = UiFactory.CreateTouchButton("EnterNodeBtn", bottomRow.transform, "AVANZAR AL NODO",
                Palette.CrimsonAccent, Palette.ShinyGold, _assets.LoadIconSprite("icon_flag"), 18f, 25f);
            enterBtn.onClick.AddListener(() => { _audio?.PlaySfx("sfx_ui_click"); _onEnterCurrentNode?.Invoke(); });

            // Signpost Modal
            var spModal = UiFactory.CreatePanel("SignpostModal", root, Palette.ScrimDark, true);
            _signpostModal = spModal.gameObject;
            var spCard = UiFactory.CreatePanel("SignpostCard", spModal, Palette.PanelSlate, true);
            spCard.anchorMin = new Vector2(0.20f, 0.24f);
            spCard.anchorMax = new Vector2(0.80f, 0.76f);
            spCard.offsetMin = Vector2.zero;
            spCard.offsetMax = Vector2.zero;
            UiFactory.AddInkBorder(spCard.gameObject, Palette.TarnishedGold, 4f);

            var spTitle = UiFactory.CreateAdaptiveText("SignTitle", spCard, "EPITAFIO DEL SENDERO", 22f, 32f, Palette.TarnishedGold, TextAlignmentOptions.Center, FontStyles.Bold);
            spTitle.rectTransform.anchorMin = new Vector2(0.06f, 0.76f);
            spTitle.rectTransform.anchorMax = new Vector2(0.94f, 0.94f);
            spTitle.rectTransform.offsetMin = Vector2.zero;
            spTitle.rectTransform.offsetMax = Vector2.zero;

            _signpostText = UiFactory.CreateAdaptiveText("SignBody", spCard, "...", 18f, 26f, Palette.BoneText, TextAlignmentOptions.Center);
            _signpostText.rectTransform.anchorMin = new Vector2(0.06f, 0.24f);
            _signpostText.rectTransform.anchorMax = new Vector2(0.94f, 0.74f);
            _signpostText.rectTransform.offsetMin = Vector2.zero;
            _signpostText.rectTransform.offsetMax = Vector2.zero;

            var (closeSign, _, _) = UiFactory.CreateTouchButton("CloseSign", spCard, "CERRAR", Palette.CrimsonAccent, Palette.TarnishedGold, null, 18f, 24f);
            closeSign.GetComponent<RectTransform>().anchorMin = new Vector2(0.32f, 0.05f);
            closeSign.GetComponent<RectTransform>().anchorMax = new Vector2(0.68f, 0.20f);
            closeSign.GetComponent<RectTransform>().offsetMin = Vector2.zero;
            closeSign.GetComponent<RectTransform>().offsetMax = Vector2.zero;
            closeSign.onClick.AddListener(() => _signpostModal.SetActive(false));
            _signpostModal.SetActive(false);

            // Bestiary / Pokedex Grid Modal
            var bModal = UiFactory.CreatePanel("BestiaryModal", root, Palette.ScrimDark, true);
            _bestiaryModal = bModal.gameObject;
            var bCard = UiFactory.CreatePanel("BestiaryCard", bModal, Palette.ObsidianBg, true);
            bCard.anchorMin = new Vector2(0.06f, 0.08f);
            bCard.anchorMax = new Vector2(0.94f, 0.92f);
            bCard.offsetMin = Vector2.zero;
            bCard.offsetMax = Vector2.zero;
            UiFactory.AddInkBorder(bCard.gameObject, Palette.InfoCyan, 4f);

            var bTitle = UiFactory.CreateAdaptiveText("BestiaryTitle", bCard, "EQUIPO Y RESERVA POKÉDEX", 22f, 32f, Palette.InfoCyan, TextAlignmentOptions.MidlineLeft, FontStyles.Bold);
            bTitle.rectTransform.anchorMin = new Vector2(0.03f, 0.87f);
            bTitle.rectTransform.anchorMax = new Vector2(0.75f, 0.97f);
            bTitle.rectTransform.offsetMin = Vector2.zero;
            bTitle.rectTransform.offsetMax = Vector2.zero;

            var (closeB, _, _) = UiFactory.CreateTouchButton("CloseBestiary", bCard, "CERRAR", Palette.CrimsonAccent, Palette.TarnishedGold, null, 18f, 24f);
            closeB.GetComponent<RectTransform>().anchorMin = new Vector2(0.78f, 0.87f);
            closeB.GetComponent<RectTransform>().anchorMax = new Vector2(0.97f, 0.97f);
            closeB.GetComponent<RectTransform>().offsetMin = Vector2.zero;
            closeB.GetComponent<RectTransform>().offsetMax = Vector2.zero;
            closeB.onClick.AddListener(() => _bestiaryModal.SetActive(false));

            var scrollGo = new GameObject("BestiaryScroll", typeof(RectTransform), typeof(ScrollRect), typeof(Image));
            scrollGo.transform.SetParent(bCard, false);
            var scrt = scrollGo.GetComponent<RectTransform>();
            scrt.anchorMin = new Vector2(0.03f, 0.04f);
            scrt.anchorMax = new Vector2(0.97f, 0.84f);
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

            var content = new GameObject("GridContent", typeof(RectTransform), typeof(GridLayoutGroup), typeof(ContentSizeFitter));
            content.transform.SetParent(vp.transform, false);
            var crt = content.GetComponent<RectTransform>();
            crt.anchorMin = new Vector2(0f, 1f);
            crt.anchorMax = new Vector2(1f, 1f);
            crt.pivot = new Vector2(0.5f, 1f);
            crt.offsetMin = Vector2.zero;
            crt.offsetMax = Vector2.zero;
            var grid = content.GetComponent<GridLayoutGroup>();
            grid.cellSize = new Vector2(510f, 155f);
            grid.spacing = new Vector2(14f, 14f);
            grid.padding = new RectOffset(14, 14, 14, 14);
            var csf = content.GetComponent<ContentSizeFitter>();
            csf.verticalFit = ContentSizeFitter.FitMode.PreferredSize;

            var sr = scrollGo.GetComponent<ScrollRect>();
            sr.viewport = vprt;
            sr.content = crt;
            sr.horizontal = false;
            _bestiaryGridContent = content.transform;
            _bestiaryModal.SetActive(false);
        }

        public void Show(RunState run)
        {
            _run = run;
            _root.SetActive(true);
            Refresh(run);
        }

        public void Refresh(RunState run)
        {
            _run = run;
            if (run == null) return;

            _realmTitleText.text = EncounterGenerator.GetRealmDisplayName(run.CurrentRealm);
            var dk = _db.GetDemonKing(run.DemonKingPokemonId);
            _demonKingOmenText.text = dk != null
                ? $"Rey Demonio: {dk.Name} ({dk.PrimaryType}) · Fobia: {run.PlayerPhobia}"
                : $"Fobia: {run.PlayerPhobia}";

            _bonus1Text.text = run.Bonuses.Plus1Count.ToString();
            _bonus2Text.text = run.Bonuses.Plus2Count.ToString();
            _bonus5Text.text = run.Bonuses.Plus5Count.ToString();

            bool showSkull = RunFlowAndCheckpointService.ShouldShowDemonKingSkullHud(run);
            _skullBadgeObj.SetActive(showSkull);
            if (showSkull)
            {
                _skullAttemptText.text = $"Intento {run.DemonKingAttemptsUsed + 1}/3 — Caído ante el Rey Demonio";
            }
        }

        public void ShowSignpost(RealmId realm, int index)
        {
            if (_run == null) return;
            string text = _db.GetSignpostText(_run.DemonKingPokemonId, realm, index);
            _signpostText.text = text;
            _signpostModal.SetActive(true);
        }

        private void OpenBestiary()
        {
            if (_run == null) return;
            foreach (var c in _bestiaryCards) Destroy(c.gameObject);
            _bestiaryCards.Clear();

            foreach (var p in _run.Roster)
            {
                var card = UiFactory.CreatePokedexCard($"Card_{p.Uid}", _bestiaryGridContent);
                bool inTeam = _run.ActiveTeamUids.Contains(p.Uid);
                card.Bind(p, _assets, inTeam, null);
                _bestiaryCards.Add(card);
            }
            _bestiaryModal.SetActive(true);
        }

        public void Hide()
        {
            if (_root != null) _root.SetActive(false);
        }
    }
}
