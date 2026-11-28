using System;
using System.Collections;
using PokeIsekai.Data;
using PokeIsekai.Domain.Models;
using PokeIsekai.Domain.Services;
using PokeIsekai.Presentation.Audio;
using PokeIsekai.Presentation.Theme;
using PokeIsekai.Presentation.UI.Widgets;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace PokeIsekai.Presentation.Dice3D
{
    public sealed class DiceOverlay3DController : MonoBehaviour
    {
        private GameObject _modalRoot;
        private RawImage _diceRenderView;
        private RenderTexture _renderTex;
        private Camera _diceCamera;
        private IcosahedronDice3D _dice3D;

        private TextMeshProUGUI _titleText;
        private TextMeshProUGUI _dcText;
        private TextMeshProUGUI _resultBanner;
        private TextMeshProUGUI _bonus1CountText;
        private TextMeshProUGUI _bonus2CountText;
        private TextMeshProUGUI _bonus5CountText;
        private Button _btnPlus1;
        private Button _btnPlus2;
        private Button _btnPlus5;
        private Button _btnRoll;
        private Button _btnContinue;

        private BonusInventory _inventory;
        private int _pendingBonus;
        private int _difficultyClass;
        private bool _isEscapeRoll;
        private IRandomSource _rng;
        private AudioManager _audio;
        private PokemonAssetCacheService _assets;
        private Action<DiceRollResult> _onComplete;
        private DiceRollResult _lastResult;
        private bool _isBuilt;

        public IcosahedronDice3D Dice3D => _dice3D;
        public bool IsRolling { get; private set; }

        public void Initialize(Transform canvasParent, PokemonAssetCacheService assets, AudioManager audio, IRandomSource rng)
        {
            _assets = assets;
            _audio = audio;
            _rng = rng;
            if (!_isBuilt) BuildUiAndStage(canvasParent);
            Hide();
        }

        private void BuildUiAndStage(Transform canvasParent)
        {
            _isBuilt = true;

            // Isolated 3D Dice Stage
            var stage = new GameObject("Dice3DStage");
            stage.transform.position = new Vector3(0f, -200f, 0f);

            var camGo = new GameObject("Dice3DCamera", typeof(Camera));
            camGo.transform.SetParent(stage.transform, false);
            camGo.transform.localPosition = new Vector3(0f, 0.3f, -3.6f);
            camGo.transform.LookAt(stage.transform.position);
            _diceCamera = camGo.GetComponent<Camera>();
            _diceCamera.clearFlags = CameraClearFlags.SolidColor;
            _diceCamera.backgroundColor = new Color(0.04f, 0.05f, 0.08f, 0f);
            _diceCamera.fieldOfView = 42f;
            _renderTex = new RenderTexture(512, 512, 16);
            _diceCamera.targetTexture = _renderTex;

            var keyLightGo = new GameObject("DiceLightWarm", typeof(Light));
            keyLightGo.transform.SetParent(stage.transform, false);
            keyLightGo.transform.localPosition = new Vector3(2.5f, 3.0f, -2.5f);
            var kl = keyLightGo.GetComponent<Light>();
            kl.type = LightType.Point;
            kl.range = 14f;
            kl.intensity = 18f;
            kl.color = Palette.TarnishedGold;

            var rimLightGo = new GameObject("DiceLightCrimson", typeof(Light));
            rimLightGo.transform.SetParent(stage.transform, false);
            rimLightGo.transform.localPosition = new Vector3(-2.8f, -1.2f, -2.0f);
            var rl = rimLightGo.GetComponent<Light>();
            rl.type = LightType.Point;
            rl.range = 14f;
            rl.intensity = 14f;
            rl.color = Palette.CrimsonGlow;

            var diceGo = new GameObject("IcosahedronDice3D");
            diceGo.transform.SetParent(stage.transform, false);
            _dice3D = diceGo.AddComponent<IcosahedronDice3D>();
            _dice3D.EnsureBuilt();

            // UI Overlay
            var modal = UiFactory.CreatePanel("DiceOverlayModal", canvasParent, Palette.ScrimDark, true);
            _modalRoot = modal.gameObject;

            var card = UiFactory.CreatePanel("DiceCard", modal, Palette.PanelSlate, true);
            card.anchorMin = new Vector2(0.16f, 0.08f);
            card.anchorMax = new Vector2(0.84f, 0.92f);
            card.offsetMin = Vector2.zero;
            card.offsetMax = Vector2.zero;
            UiFactory.AddInkBorder(card.gameObject, Palette.TarnishedGold, 4f);

            _titleText = UiFactory.CreateAdaptiveText("Title", card, "DADO DEL DESTINO (d20)", 24f, 36f,
                Palette.TarnishedGold, TextAlignmentOptions.Center, FontStyles.Bold);
            var trt = _titleText.rectTransform;
            trt.anchorMin = new Vector2(0.05f, 0.86f);
            trt.anchorMax = new Vector2(0.95f, 0.97f);
            trt.offsetMin = Vector2.zero;
            trt.offsetMax = Vector2.zero;

            _dcText = UiFactory.CreateAdaptiveText("DCBadge", card, "CD Objetivo: 10", 20f, 30f,
                Palette.BoneText, TextAlignmentOptions.Center, FontStyles.Bold);
            var drt = _dcText.rectTransform;
            drt.anchorMin = new Vector2(0.05f, 0.77f);
            drt.anchorMax = new Vector2(0.95f, 0.86f);
            drt.offsetMin = Vector2.zero;
            drt.offsetMax = Vector2.zero;

            // 3D Render Preview
            var rawGo = new GameObject("Dice3DRawImage", typeof(RectTransform), typeof(RawImage));
            rawGo.transform.SetParent(card, false);
            var rrt = rawGo.GetComponent<RectTransform>();
            rrt.anchorMin = new Vector2(0.28f, 0.30f);
            rrt.anchorMax = new Vector2(0.72f, 0.77f);
            rrt.offsetMin = Vector2.zero;
            rrt.offsetMax = Vector2.zero;
            _diceRenderView = rawGo.GetComponent<RawImage>();
            _diceRenderView.texture = _renderTex;
            _diceRenderView.raycastTarget = false;

            _resultBanner = UiFactory.CreateAdaptiveText("ResultBanner", card, "Aplica reliquias opcionales y lanza el d20",
                18f, 28f, Palette.BoneText, TextAlignmentOptions.Center, FontStyles.Bold);
            var brt = _resultBanner.rectTransform;
            brt.anchorMin = new Vector2(0.05f, 0.20f);
            brt.anchorMax = new Vector2(0.95f, 0.31f);
            brt.offsetMin = Vector2.zero;
            brt.offsetMax = Vector2.zero;

            // Bonus Relic Row (+1, +2, +5 with custom icons)
            var bonusRow = new GameObject("BonusRelicsRow", typeof(RectTransform), typeof(HorizontalLayoutGroup));
            bonusRow.transform.SetParent(card, false);
            var blrt = bonusRow.GetComponent<RectTransform>();
            blrt.anchorMin = new Vector2(0.05f, 0.11f);
            blrt.anchorMax = new Vector2(0.95f, 0.20f);
            blrt.offsetMin = Vector2.zero;
            blrt.offsetMax = Vector2.zero;
            var hlg = bonusRow.GetComponent<HorizontalLayoutGroup>();
            hlg.spacing = 14f;
            hlg.childControlWidth = true;
            hlg.childControlHeight = true;
            hlg.childForceExpandWidth = true;

            (_btnPlus1, _bonus1CountText, _) = UiFactory.CreateTouchButton("UsePlus1", bonusRow.transform, "Runa +1 (0)",
                Palette.PanelElevated, Palette.Hex("#E2A472"), _assets?.LoadIconSprite("bonus_1_bronze_rune"), 16f, 22f);
            (_btnPlus2, _bonus2CountText, _) = UiFactory.CreateTouchButton("UsePlus2", bonusRow.transform, "Sello +2 (0)",
                Palette.PanelElevated, Palette.InfoCyan, _assets?.LoadIconSprite("bonus_2_silver_seal"), 16f, 22f);
            (_btnPlus5, _bonus5CountText, _) = UiFactory.CreateTouchButton("UsePlus5", bonusRow.transform, "Reliquia +5 (0)",
                Palette.PanelElevated, Palette.ShinyGold, _assets?.LoadIconSprite("bonus_5_crimson_gold_relic"), 16f, 22f);

            _btnPlus1.onClick.AddListener(() => ApplyBonus(BonusTier.Plus1));
            _btnPlus2.onClick.AddListener(() => ApplyBonus(BonusTier.Plus2));
            _btnPlus5.onClick.AddListener(() => ApplyBonus(BonusTier.Plus5));

            // Action Row
            var actionRow = new GameObject("ActionRow", typeof(RectTransform));
            actionRow.transform.SetParent(card, false);
            var art = actionRow.GetComponent<RectTransform>();
            art.anchorMin = new Vector2(0.20f, 0.02f);
            art.anchorMax = new Vector2(0.80f, 0.10f);
            art.offsetMin = Vector2.zero;
            art.offsetMax = Vector2.zero;

            (_btnRoll, _, _) = UiFactory.CreateTouchButton("RollBtn", actionRow.transform, "LANZAR DADO d20",
                Palette.CrimsonAccent, Palette.TarnishedGold, null, 20f, 28f);
            var rollRt = _btnRoll.GetComponent<RectTransform>();
            rollRt.anchorMin = Vector2.zero;
            rollRt.anchorMax = Vector2.one;
            rollRt.offsetMin = Vector2.zero;
            rollRt.offsetMax = Vector2.zero;
            _btnRoll.onClick.AddListener(StartRoll);

            (_btnContinue, _, _) = UiFactory.CreateTouchButton("ContinueBtn", actionRow.transform, "CONTINUAR",
                Palette.PanelElevated, Palette.HealEmerald, null, 20f, 28f);
            var contRt = _btnContinue.GetComponent<RectTransform>();
            contRt.anchorMin = Vector2.zero;
            contRt.anchorMax = Vector2.one;
            contRt.offsetMin = Vector2.zero;
            contRt.offsetMax = Vector2.zero;
            _btnContinue.onClick.AddListener(() =>
            {
                _audio?.PlaySfx("sfx_ui_click");
                Hide();
                _onComplete?.Invoke(_lastResult);
            });
        }

        public void Open(
            string title,
            int difficultyClass,
            BonusInventory inventory,
            bool isEscapeRoll,
            Action<DiceRollResult> onComplete)
        {
            _titleText.text = title;
            _difficultyClass = difficultyClass;
            _inventory = inventory ?? new BonusInventory();
            _isEscapeRoll = isEscapeRoll;
            _pendingBonus = 0;
            _onComplete = onComplete;
            _lastResult = null;
            IsRolling = false;

            _modalRoot.SetActive(true);
            _modalRoot.transform.SetAsLastSibling();
            if (_diceCamera != null) _diceCamera.enabled = true;
            _btnRoll.gameObject.SetActive(true);
            _btnRoll.interactable = true;
            _btnContinue.gameObject.SetActive(false);

            RefreshTexts();
        }

        public void Hide()
        {
            if (_modalRoot != null) _modalRoot.SetActive(false);
            if (_diceCamera != null) _diceCamera.enabled = false;
        }

        private void ApplyBonus(BonusTier tier)
        {
            if (IsRolling || _inventory == null) return;
            if (_inventory.TryConsume(tier))
            {
                _pendingBonus += (int)tier;
                _audio?.PlaySfx("sfx_xp_tick");
                RefreshTexts();
            }
        }

        private void RefreshTexts()
        {
            _dcText.text = $"Clase de Dificultad (CD): {_difficultyClass}   |   Bono Aplicado: +{_pendingBonus}";
            _bonus1CountText.text = $"Runa +1 ({_inventory.Plus1Count})";
            _bonus2CountText.text = $"Sello +2 ({_inventory.Plus2Count})";
            _bonus5CountText.text = $"Reliquia +5 ({_inventory.Plus5Count})";
            _btnPlus1.interactable = !IsRolling && _inventory.Plus1Count > 0;
            _btnPlus2.interactable = !IsRolling && _inventory.Plus2Count > 0;
            _btnPlus5.interactable = !IsRolling && _inventory.Plus5Count > 0;
            if (_lastResult == null)
            {
                _resultBanner.text = _isEscapeRoll
                    ? "Tira el d20 para escapar del encuentro con vida."
                    : "El destino decidirá si evitas el combate.";
                _resultBanner.color = Palette.BoneText;
            }
        }

        private void StartRoll()
        {
            if (IsRolling) return;
            StartCoroutine(RollSequenceRoutine());
        }

        public DiceRollResult ExecuteInstantRollForTest()
        {
            _lastResult = DiceEngine.RollD20(_difficultyClass, _pendingBonus, _rng);
            return _lastResult;
        }

        private IEnumerator RollSequenceRoutine()
        {
            IsRolling = true;
            _btnRoll.interactable = false;
            RefreshTexts();
            _audio?.PlaySfx("sfx_dice_roll");

            _lastResult = DiceEngine.RollD20(_difficultyClass, _pendingBonus, _rng);
            _resultBanner.text = "Rodando Dado del Destino...";
            _resultBanner.color = Palette.TarnishedGold;

            yield return _dice3D.RollToFaceRoutine(_lastResult.NaturalRoll, _diceCamera.transform.forward);
            _audio?.PlaySfx("sfx_dice_land");

            yield return new WaitForSecondsRealtime(0.15f);

            string outcomeWord = _lastResult.Success ? "¡ÉXITO!" : "¡FALLO!";
            _resultBanner.text = $"d20 ({_lastResult.NaturalRoll}) + Bono ({_lastResult.BonusApplied}) = {_lastResult.Total} vs CD {_lastResult.DifficultyClass} → {outcomeWord}";
            _resultBanner.color = _lastResult.Success ? Palette.HealEmerald : Palette.CrimsonGlow;
            _audio?.PlaySfx(_lastResult.Success ? "sfx_dice_success" : "sfx_dice_fail");

            IsRolling = false;
            _btnRoll.gameObject.SetActive(false);
            _btnContinue.gameObject.SetActive(true);
        }
    }
}
