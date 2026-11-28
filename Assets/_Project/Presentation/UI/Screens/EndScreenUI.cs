using System;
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
    public sealed class EndScreenUI : MonoBehaviour
    {
        private GameObject _root;
        private TextMeshProUGUI _titleText;
        private TextMeshProUGUI _bodyText;
        private Image _demonKingPortrait;
        private Button _codexBtn;

        private PokemonAssetCacheService _assets;
        private AudioManager _audio;
        private bool _isBuilt;

        public void Initialize(
            Transform canvasParent,
            PokemonAssetCacheService assets,
            AudioManager audio,
            Action onOpenChronicles,
            Action onRestart,
            Action onReturnTitle)
        {
            _assets = assets;
            _audio = audio;
            if (!_isBuilt) BuildUi(canvasParent, onOpenChronicles, onRestart, onReturnTitle);
            Hide();
        }

        private void BuildUi(Transform canvasParent, Action onOpenChronicles, Action onRestart, Action onReturnTitle)
        {
            _isBuilt = true;
            var root = UiFactory.CreatePanel("EndScreen", canvasParent, Palette.ScrimDark, true);
            _root = root.gameObject;

            var card = UiFactory.CreatePanel("EndCard", root, Palette.PanelSlate, true);
            card.anchorMin = new Vector2(0.14f, 0.12f);
            card.anchorMax = new Vector2(0.86f, 0.88f);
            card.offsetMin = Vector2.zero;
            card.offsetMax = Vector2.zero;
            UiFactory.AddInkBorder(card.gameObject, Palette.ShinyGold, 4f);

            _titleText = UiFactory.CreateAdaptiveText("Title", card, "FIN DE LA CRÓNICA", 28f, 44f,
                Palette.ShinyGold, TextAlignmentOptions.Center, FontStyles.Bold);
            _titleText.rectTransform.anchorMin = new Vector2(0.06f, 0.78f);
            _titleText.rectTransform.anchorMax = new Vector2(0.94f, 0.94f);
            _titleText.rectTransform.offsetMin = Vector2.zero;
            _titleText.rectTransform.offsetMax = Vector2.zero;

            var pGo = new GameObject("Portrait", typeof(RectTransform), typeof(Image));
            pGo.transform.SetParent(card, false);
            var prt = pGo.GetComponent<RectTransform>();
            prt.anchorMin = new Vector2(0.06f, 0.28f);
            prt.anchorMax = new Vector2(0.32f, 0.75f);
            prt.offsetMin = Vector2.zero;
            prt.offsetMax = Vector2.zero;
            _demonKingPortrait = pGo.GetComponent<Image>();
            _demonKingPortrait.preserveAspect = true;

            _bodyText = UiFactory.CreateAdaptiveText("Body", card, "", 18f, 26f, Palette.BoneText, TextAlignmentOptions.MidlineLeft);
            _bodyText.rectTransform.anchorMin = new Vector2(0.34f, 0.28f);
            _bodyText.rectTransform.anchorMax = new Vector2(0.94f, 0.75f);
            _bodyText.rectTransform.offsetMin = Vector2.zero;
            _bodyText.rectTransform.offsetMax = Vector2.zero;

            var row = new GameObject("EndButtons", typeof(RectTransform), typeof(HorizontalLayoutGroup));
            row.transform.SetParent(card, false);
            var rrt = row.GetComponent<RectTransform>();
            rrt.anchorMin = new Vector2(0.06f, 0.06f);
            rrt.anchorMax = new Vector2(0.94f, 0.21f);
            rrt.offsetMin = Vector2.zero;
            rrt.offsetMax = Vector2.zero;
            var hlg = row.GetComponent<HorizontalLayoutGroup>();
            hlg.spacing = 16f;
            hlg.childControlWidth = true;
            hlg.childControlHeight = true;
            hlg.childForceExpandWidth = true;

            (_codexBtn, _, _) = UiFactory.CreateTouchButton("OpenCodexBtn", row.transform, "Abrir Crónicas Prohibidas",
                Palette.Hex("#4A1426"), Palette.ShinyGold, _assets.LoadIconSprite("icon_book_open"), 16f, 22f);
            _codexBtn.onClick.AddListener(() => { _audio?.PlaySfx("sfx_ui_click"); Hide(); onOpenChronicles?.Invoke(); });

            var (restartBtn, _, _) = UiFactory.CreateTouchButton("RestartBtn", row.transform, "Nueva Travesía",
                Palette.CrimsonAccent, Palette.TarnishedGold, null, 18f, 24f);
            restartBtn.onClick.AddListener(() => { _audio?.PlaySfx("sfx_ui_click"); Hide(); onRestart?.Invoke(); });

            var (titleBtn, _, _) = UiFactory.CreateTouchButton("TitleBtn", row.transform, "Menú Principal",
                Palette.PanelElevated, Palette.AshMutedText, null, 18f, 24f);
            titleBtn.onClick.AddListener(() => { _audio?.PlaySfx("sfx_ui_click"); Hide(); onReturnTitle?.Invoke(); });
        }

        public void ShowVictory(DemonKingData dk)
        {
            _root.SetActive(true);
            _codexBtn.gameObject.SetActive(true);
            _titleText.text = "¡HAS DERROCADO AL REY DEMONIO!";
            _titleText.color = Palette.ShinyGold;
            _demonKingPortrait.sprite = _assets.LoadPokemon2DSprite(dk.PokemonId, false);
            _bodyText.text = $"\"{dk.DefeatMonologue}\"\n\nHas desbloqueado permanentemente el Libro de Crónicas Prohibidas y el capítulo secreto de {dk.Name}.";
        }

        public void ShowGameOver(string reason)
        {
            _root.SetActive(true);
            _codexBtn.gameObject.SetActive(false);
            _titleText.text = "FIN DE LA PARTIDA";
            _titleText.color = Palette.CrimsonGlow;
            _demonKingPortrait.sprite = _assets.LoadIconSprite("icon_demon_skull");
            _bodyText.text = reason;
        }

        public void Hide()
        {
            if (_root != null) _root.SetActive(false);
        }
    }
}
