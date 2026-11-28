using System;
using System.Collections.Generic;
using System.Linq;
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
    public sealed class TeamSelectUI : MonoBehaviour
    {
        private GameObject _root;
        private Transform _gridContent;
        private TextMeshProUGUI _subtitleText;
        private Button _startBattleBtn;

        private readonly List<PokemonCardView> _cards = new List<PokemonCardView>();
        private readonly List<string> _selectedUids = new List<string>();
        private RunState _run;
        private PokemonAssetCacheService _assets;
        private AudioManager _audio;
        private Action<List<PokemonInstance>> _onConfirm;
        private bool _isBuilt;

        public void Initialize(Transform canvasParent, PokemonAssetCacheService assets, AudioManager audio)
        {
            _assets = assets;
            _audio = audio;
            if (!_isBuilt) BuildUi(canvasParent);
            Hide();
        }

        private void BuildUi(Transform canvasParent)
        {
            _isBuilt = true;
            var root = UiFactory.CreatePanel("TeamSelectScreen", canvasParent, Palette.ScrimDark, true);
            _root = root.gameObject;

            var card = UiFactory.CreatePanel("TeamCard", root, Palette.ObsidianBg, true);
            card.anchorMin = new Vector2(0.06f, 0.06f);
            card.anchorMax = new Vector2(0.94f, 0.94f);
            card.offsetMin = Vector2.zero;
            card.offsetMax = Vector2.zero;
            UiFactory.AddInkBorder(card.gameObject, Palette.TarnishedGold, 4f);

            var title = UiFactory.CreateAdaptiveText("Title", card, "SELECCIONA TU EQUIPO DE COMBATE (HASTA 3)",
                22f, 34f, Palette.ShinyGold, TextAlignmentOptions.MidlineLeft, FontStyles.Bold);
            title.rectTransform.anchorMin = new Vector2(0.03f, 0.87f);
            title.rectTransform.anchorMax = new Vector2(0.75f, 0.97f);
            title.rectTransform.offsetMin = Vector2.zero;
            title.rectTransform.offsetMax = Vector2.zero;

            _subtitleText = UiFactory.CreateAdaptiveText("SelectedCount", card, "Seleccionados: 1/3",
                16f, 24f, Palette.BoneText, TextAlignmentOptions.MidlineRight, FontStyles.Bold);
            _subtitleText.rectTransform.anchorMin = new Vector2(0.72f, 0.87f);
            _subtitleText.rectTransform.anchorMax = new Vector2(0.97f, 0.97f);
            _subtitleText.rectTransform.offsetMin = Vector2.zero;
            _subtitleText.rectTransform.offsetMax = Vector2.zero;

            var scrollGo = new GameObject("TeamScroll", typeof(RectTransform), typeof(ScrollRect), typeof(Image));
            scrollGo.transform.SetParent(card, false);
            var scrt = scrollGo.GetComponent<RectTransform>();
            scrt.anchorMin = new Vector2(0.03f, 0.16f);
            scrt.anchorMax = new Vector2(0.97f, 0.85f);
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
            _gridContent = content.transform;

            (_startBattleBtn, _, _) = UiFactory.CreateTouchButton("ConfirmTeamBtn", card, "¡INICIAR COMBATE!",
                Palette.CrimsonAccent, Palette.ShinyGold, _assets?.LoadIconSprite("action_fight"), 20f, 28f);
            var brt = _startBattleBtn.GetComponent<RectTransform>();
            brt.anchorMin = new Vector2(0.32f, 0.03f);
            brt.anchorMax = new Vector2(0.68f, 0.13f);
            brt.offsetMin = Vector2.zero;
            brt.offsetMax = Vector2.zero;
            _startBattleBtn.onClick.AddListener(Confirm);
        }

        public void Open(RunState run, Action<List<PokemonInstance>> onConfirm)
        {
            _run = run;
            _onConfirm = onConfirm;
            _selectedUids.Clear();

            foreach (var p in run.Roster)
            {
                p.CurrentHp = p.MaxHp;
            }

            foreach (var uid in run.ActiveTeamUids)
            {
                if (_selectedUids.Count < 3 && run.Roster.Any(p => p.Uid == uid))
                    _selectedUids.Add(uid);
            }
            if (_selectedUids.Count == 0 && run.Roster.Count > 0)
            {
                foreach (var p in run.Roster.Take(3)) _selectedUids.Add(p.Uid);
            }

            _root.SetActive(true);
            RebuildGrid();
        }

        private void RebuildGrid()
        {
            foreach (var c in _cards) Destroy(c.gameObject);
            _cards.Clear();

            foreach (var p in _run.Roster)
            {
                var card = UiFactory.CreatePokedexCard($"Slot_{p.Uid}", _gridContent);
                bool isSel = _selectedUids.Contains(p.Uid);
                var captured = p;
                card.Bind(captured, _assets, isSel, () => TogglePokemon(captured.Uid));
                _cards.Add(card);
            }
            _subtitleText.text = $"Seleccionados: {_selectedUids.Count}/3";
            _startBattleBtn.interactable = _selectedUids.Count >= 1;
        }

        private void TogglePokemon(string uid)
        {
            _audio?.PlaySfx("sfx_ui_click");
            if (_selectedUids.Contains(uid))
            {
                if (_selectedUids.Count > 1) _selectedUids.Remove(uid);
            }
            else if (_selectedUids.Count < 3)
            {
                _selectedUids.Add(uid);
            }
            RebuildGrid();
        }

        private void Confirm()
        {
            _audio?.PlaySfx("sfx_ui_click");
            _run.ActiveTeamUids = new List<string>(_selectedUids);
            var team = _selectedUids
                .Select(uid => _run.Roster.FirstOrDefault(p => p.Uid == uid))
                .Where(p => p != null)
                .ToList();
            Hide();
            _onConfirm?.Invoke(team);
        }

        public void Hide()
        {
            if (_root != null) _root.SetActive(false);
        }
    }
}
