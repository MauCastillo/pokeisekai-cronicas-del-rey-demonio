using System;
using System.Collections;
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
    public sealed class TitleScreenUI : MonoBehaviour
    {
        private GameObject _root;
        private TextMeshProUGUI _promptPulseText;
        private Button _continueBtn;
        private Button _codexBtn;
        private Image _codexIcon;
        private TextMeshProUGUI _codexLabel;

        private PokemonAssetCacheService _assets;
        private AudioManager _audio;
        private bool _isBuilt;

        public void Initialize(
            Transform canvasParent,
            PokemonAssetCacheService assets,
            AudioManager audio,
            Action onNewRun,
            Action onContinueRun,
            Action onOpenChronicles,
            Action onOpenAchievements,
            Action onOpenSettings)
        {
            _assets = assets;
            _audio = audio;
            if (!_isBuilt) BuildUi(canvasParent, onNewRun, onContinueRun, onOpenChronicles, onOpenAchievements, onOpenSettings);
            Hide();
        }

        private void BuildUi(
            Transform canvasParent,
            Action onNewRun,
            Action onContinueRun,
            Action onOpenChronicles,
            Action onOpenAchievements,
            Action onOpenSettings)
        {
            _isBuilt = true;
            var root = UiFactory.CreatePanel("TitleScreen", canvasParent, Palette.Hex("#0B0D14", 0.58f), true);
            _root = root.gameObject;

            var titleTmp = UiFactory.CreateAdaptiveText("GameTitle", root,
                "POKEISEKAI\n<size=52%>CRÓNICAS DEL REY DEMONIO</size>",
                38f, 76f, Palette.ShinyGold, TextAlignmentOptions.Center, FontStyles.Bold);
            titleTmp.rectTransform.anchorMin = new Vector2(0.08f, 0.56f);
            titleTmp.rectTransform.anchorMax = new Vector2(0.92f, 0.90f);
            titleTmp.rectTransform.offsetMin = Vector2.zero;
            titleTmp.rectTransform.offsetMax = Vector2.zero;

            _promptPulseText = UiFactory.CreateAdaptiveText("PromptSubtitle", root,
                "ARROJADO A UN MUNDO AGONIZANTE — TOQUE PARA CONTINUAR",
                16f, 24f, Palette.BoneText, TextAlignmentOptions.Center, FontStyles.Bold);
            _promptPulseText.rectTransform.anchorMin = new Vector2(0.10f, 0.45f);
            _promptPulseText.rectTransform.anchorMax = new Vector2(0.90f, 0.54f);
            _promptPulseText.rectTransform.offsetMin = Vector2.zero;
            _promptPulseText.rectTransform.offsetMax = Vector2.zero;

            var row = new GameObject("TitleButtonsRow", typeof(RectTransform), typeof(HorizontalLayoutGroup));
            row.transform.SetParent(root, false);
            var rrt = row.GetComponent<RectTransform>();
            rrt.anchorMin = new Vector2(0.06f, 0.14f);
            rrt.anchorMax = new Vector2(0.94f, 0.34f);
            rrt.offsetMin = Vector2.zero;
            rrt.offsetMax = Vector2.zero;
            var hlg = row.GetComponent<HorizontalLayoutGroup>();
            hlg.spacing = 16f;
            hlg.childControlWidth = true;
            hlg.childControlHeight = true;
            hlg.childForceExpandWidth = true;

            var (newBtn, _, _) = UiFactory.CreateTouchButton("NewRunBtn", row.transform, "Nueva Travesía",
                Palette.CrimsonAccent, Palette.TarnishedGold, _assets?.LoadIconSprite("action_fight"), 18f, 26f);
            newBtn.onClick.AddListener(() => { _audio?.PlaySfx("sfx_ui_click"); onNewRun?.Invoke(); });

            (_continueBtn, _, _) = UiFactory.CreateTouchButton("ContinueBtn", row.transform, "Continuar",
                Palette.PanelElevated, Palette.HealEmerald, _assets?.LoadIconSprite("icon_flag"), 18f, 26f);
            _continueBtn.onClick.AddListener(() => { _audio?.PlaySfx("sfx_ui_click"); onContinueRun?.Invoke(); });

            (_codexBtn, _codexLabel, _codexIcon) = UiFactory.CreateTouchButton("ChroniclesBtn", row.transform, "Crónicas Prohibidas",
                Palette.PanelSlate, Palette.TarnishedGold, _assets?.LoadIconSprite("icon_book_locked"), 16f, 24f);
            _codexBtn.onClick.AddListener(() => { _audio?.PlaySfx("sfx_ui_click"); onOpenChronicles?.Invoke(); });

            var (achBtn, _, _) = UiFactory.CreateTouchButton("AchievementsBtn", row.transform, "Logros",
                Palette.PanelSlate, Palette.InfoCyan, _assets?.LoadIconSprite("icon_achievement"), 16f, 24f);
            achBtn.onClick.AddListener(() => { _audio?.PlaySfx("sfx_ui_click"); onOpenAchievements?.Invoke(); });

            var (setBtn, _, _) = UiFactory.CreateTouchButton("SettingsBtn", row.transform, "Ajustes",
                Palette.PanelSlate, Palette.AshMutedText, _assets?.LoadIconSprite("icon_audio"), 16f, 24f);
            setBtn.onClick.AddListener(() => { _audio?.PlaySfx("sfx_ui_click"); onOpenSettings?.Invoke(); });
        }

        public void Show(RunState run, MetaProgressionData meta)
        {
            _root.SetActive(true);
            bool hasActive = run != null && run.HasActiveRun && run.Roster.Count > 0;
            _continueBtn.interactable = hasActive;

            bool unlocked = meta != null && meta.ForbiddenChroniclesUnlocked;
            _codexBtn.interactable = unlocked;
            if (_codexIcon != null)
            {
                _codexIcon.sprite = _assets.LoadIconSprite(unlocked ? "icon_book_open" : "icon_book_locked");
            }
            if (_codexLabel != null)
            {
                _codexLabel.text = unlocked
                    ? $"Crónicas Prohibidas ({meta.DefeatedDemonKingIds.Count}/10)"
                    : "Crónicas (Bloqueado)";
            }

            StopAllCoroutines();
            if (gameObject.activeInHierarchy) StartCoroutine(PulsePromptRoutine());
        }

        public void Hide()
        {
            if (_root != null) _root.SetActive(false);
        }

        private IEnumerator PulsePromptRoutine()
        {
            while (_root != null && _root.activeSelf)
            {
                float a = 0.52f + 0.48f * (0.5f + 0.5f * Mathf.Sin(Time.unscaledTime * 3.8f));
                Color c = Palette.BoneText;
                c.a = a;
                _promptPulseText.color = c;
                yield return null;
            }
        }
    }
}
