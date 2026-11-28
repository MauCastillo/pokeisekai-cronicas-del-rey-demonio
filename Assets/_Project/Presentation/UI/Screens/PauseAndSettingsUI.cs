using System;
using PokeIsekai.Presentation.Audio;
using PokeIsekai.Presentation.Theme;
using PokeIsekai.Presentation.UI.Widgets;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace PokeIsekai.Presentation.UI.Screens
{
    public sealed class PauseAndSettingsUI : MonoBehaviour
    {
        private GameObject _root;
        private Slider _musicSlider;
        private Slider _sfxSlider;
        private Button _resumeBtn;
        private Button _restartBtn;
        private Button _titleBtn;

        private AudioManager _audio;
        private Action<float, float> _onVolumesChanged;
        private bool _isBuilt;

        public void Initialize(
            Transform canvasParent,
            AudioManager audio,
            Action onResume,
            Action onRestart,
            Action onReturnTitle,
            Action<float, float> onVolumesChanged)
        {
            _audio = audio;
            _onVolumesChanged = onVolumesChanged;
            if (!_isBuilt) BuildUi(canvasParent, onResume, onRestart, onReturnTitle);
            Hide();
        }

        private void BuildUi(Transform canvasParent, Action onResume, Action onRestart, Action onReturnTitle)
        {
            _isBuilt = true;
            var root = UiFactory.CreatePanel("PauseSettingsOverlay", canvasParent, Palette.ScrimDark, true);
            _root = root.gameObject;

            var card = UiFactory.CreatePanel("PauseCard", root, Palette.PanelSlate, true);
            card.anchorMin = new Vector2(0.24f, 0.14f);
            card.anchorMax = new Vector2(0.76f, 0.86f);
            card.offsetMin = Vector2.zero;
            card.offsetMax = Vector2.zero;
            UiFactory.AddInkBorder(card.gameObject, Palette.TarnishedGold, 4f);

            var title = UiFactory.CreateAdaptiveText("PauseTitle", card, "PAUSA Y AJUSTES", 24f, 38f,
                Palette.ShinyGold, TextAlignmentOptions.Center, FontStyles.Bold);
            title.rectTransform.anchorMin = new Vector2(0.08f, 0.80f);
            title.rectTransform.anchorMax = new Vector2(0.92f, 0.95f);
            title.rectTransform.offsetMin = Vector2.zero;
            title.rectTransform.offsetMax = Vector2.zero;

            _musicSlider = CreateSliderRow(card, "Volumen Música", 0.60f, 0.72f, val =>
            {
                _audio?.SetMusicVolume(val);
                _onVolumesChanged?.Invoke(val, _sfxSlider.value);
            });
            _sfxSlider = CreateSliderRow(card, "Volumen Efectos (SFX)", 0.44f, 0.56f, val =>
            {
                _audio?.SetSfxVolume(val);
                _onVolumesChanged?.Invoke(_musicSlider.value, val);
            });

            var btnRow = new GameObject("PauseButtons", typeof(RectTransform), typeof(HorizontalLayoutGroup));
            btnRow.transform.SetParent(card, false);
            var brt = btnRow.GetComponent<RectTransform>();
            brt.anchorMin = new Vector2(0.06f, 0.10f);
            brt.anchorMax = new Vector2(0.94f, 0.28f);
            brt.offsetMin = Vector2.zero;
            brt.offsetMax = Vector2.zero;
            var hlg = btnRow.GetComponent<HorizontalLayoutGroup>();
            hlg.spacing = 14f;
            hlg.childControlWidth = true;
            hlg.childControlHeight = true;
            hlg.childForceExpandWidth = true;

            (_resumeBtn, _, _) = UiFactory.CreateTouchButton("ResumeBtn", btnRow.transform, "Reanudar",
                Palette.CrimsonAccent, Palette.HealEmerald, null, 18f, 24f);
            (_restartBtn, _, _) = UiFactory.CreateTouchButton("RestartBtn", btnRow.transform, "Reiniciar Run",
                Palette.PanelElevated, Palette.TarnishedGold, null, 18f, 24f);
            (_titleBtn, _, _) = UiFactory.CreateTouchButton("TitleBtn", btnRow.transform, "Menú Principal",
                Palette.PanelElevated, Palette.AshMutedText, null, 18f, 24f);

            _resumeBtn.onClick.AddListener(() => { _audio?.PlaySfx("sfx_ui_click"); Hide(); onResume?.Invoke(); });
            _restartBtn.onClick.AddListener(() => { _audio?.PlaySfx("sfx_ui_click"); Hide(); onRestart?.Invoke(); });
            _titleBtn.onClick.AddListener(() => { _audio?.PlaySfx("sfx_ui_click"); Hide(); onReturnTitle?.Invoke(); });
        }

        private static Slider CreateSliderRow(Transform parent, string label, float yMin, float yMax, Action<float> onChanged)
        {
            var row = UiFactory.CreatePanel(label + "_Row", parent, Palette.PanelElevated, false);
            row.anchorMin = new Vector2(0.08f, yMin);
            row.anchorMax = new Vector2(0.92f, yMax);
            row.offsetMin = Vector2.zero;
            row.offsetMax = Vector2.zero;

            var lbl = UiFactory.CreateAdaptiveText("Label", row, label, 16f, 22f, Palette.BoneText, TextAlignmentOptions.MidlineLeft, FontStyles.Bold);
            lbl.rectTransform.anchorMin = new Vector2(0.04f, 0.1f);
            lbl.rectTransform.anchorMax = new Vector2(0.42f, 0.9f);
            lbl.rectTransform.offsetMin = Vector2.zero;
            lbl.rectTransform.offsetMax = Vector2.zero;

            var sGo = new GameObject("Slider", typeof(RectTransform), typeof(Slider));
            sGo.transform.SetParent(row, false);
            var srt = sGo.GetComponent<RectTransform>();
            srt.anchorMin = new Vector2(0.45f, 0.25f);
            srt.anchorMax = new Vector2(0.96f, 0.75f);
            srt.offsetMin = Vector2.zero;
            srt.offsetMax = Vector2.zero;

            var bg = UiFactory.CreatePanel("Bg", sGo.transform, Palette.InkBlack, false);
            var fillArea = new GameObject("FillArea", typeof(RectTransform)).GetComponent<RectTransform>();
            fillArea.SetParent(sGo.transform, false);
            fillArea.anchorMin = Vector2.zero;
            fillArea.anchorMax = Vector2.one;
            fillArea.offsetMin = Vector2.zero;
            fillArea.offsetMax = Vector2.zero;

            var fill = UiFactory.CreatePanel("Fill", fillArea, Palette.TarnishedGold, false);
            var handleArea = new GameObject("HandleArea", typeof(RectTransform)).GetComponent<RectTransform>();
            handleArea.SetParent(sGo.transform, false);
            handleArea.anchorMin = Vector2.zero;
            handleArea.anchorMax = Vector2.one;
            handleArea.offsetMin = Vector2.zero;
            handleArea.offsetMax = Vector2.zero;

            var handle = UiFactory.CreatePanel("Handle", handleArea, Palette.BoneText, true);
            handle.sizeDelta = new Vector2(28f, 36f);

            var slider = sGo.GetComponent<Slider>();
            slider.fillRect = fill;
            slider.handleRect = handle;
            slider.targetGraphic = handle.GetComponent<Image>();
            slider.minValue = 0f;
            slider.maxValue = 1f;
            slider.onValueChanged.AddListener(v => onChanged?.Invoke(v));
            return slider;
        }

        public void Open(bool fromGameplay, float musicVol, float sfxVol)
        {
            _musicSlider.SetValueWithoutNotify(musicVol);
            _sfxSlider.SetValueWithoutNotify(sfxVol);
            _restartBtn.gameObject.SetActive(fromGameplay);
            _titleBtn.gameObject.SetActive(fromGameplay);
            _root.SetActive(true);
            if (fromGameplay) Time.timeScale = 0f;
        }

        public void Hide()
        {
            if (_root != null) _root.SetActive(false);
            Time.timeScale = 1f;
        }
    }
}
