using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using PokeIsekai.Data;
using PokeIsekai.Domain.Models;
using PokeIsekai.Domain.Services;
using PokeIsekai.Presentation.Audio;
using PokeIsekai.Presentation.Theme;
using PokeIsekai.Presentation.UI.Widgets;
using TMPro;
using Unity.Cinemachine;
using UnityEngine;
using UnityEngine.UI;

namespace PokeIsekai.Presentation.Combat3D
{
    public sealed class BattleScene3DController : MonoBehaviour
    {
        private GameObject _stageRoot;
        private Transform _allyAnchor;
        private Transform _enemyAnchor;
        private ParticleSystem _ambientFogMist;
        private Light _arenaKeyLight;
        private CinemachineCamera _battleCam;
        private CinemachineImpulseSource _impulseSource;

        private PokemonModelLoader _modelLoader;
        private ElementalVfxController _vfxController;

        private GameObject _hudRoot;
        private Image _allyHpFill;
        private Image _allyXpFill;
        private TextMeshProUGUI _allyNameText;
        private TextMeshProUGUI _allyStatsText;
        private Image _allyPortrait;

        private Image _enemyHpFill;
        private TextMeshProUGUI _enemyNameText;
        private TextMeshProUGUI _enemyStatsText;
        private Image _enemyPortrait;

        private GameObject _phobiaBanner;
        private ComicSpeechBubbleView _battleBarkBubble;
        private TextMeshProUGUI _combatCalloutText;
        private readonly Button[] _moveButtons = new Button[4];
        private readonly TextMeshProUGUI[] _moveLabels = new TextMeshProUGUI[4];
        private readonly Image[] _moveIcons = new Image[4];

        private GameObject _resultOverlay;
        private TextMeshProUGUI _resultTitle;
        private TextMeshProUGUI _resultBody;
        private Image _resultRelicIcon;
        private Button _resultActionBtn;
        private TextMeshProUGUI _resultActionLabel;

        private EmbeddedGameDatabase _db;
        private PokemonAssetCacheService _assets;
        private AudioManager _audio;
        private IRandomSource _rng;

        private RunState _run;
        private List<PokemonInstance> _playerTeam;
        private int _activeAllyIndex;
        private PokemonInstance _enemy;
        private RealmId _realm;
        private bool _playerTurnBusy;
        private bool _battleEnded;
        private readonly HashSet<PokemonInstance> _participants = new HashSet<PokemonInstance>();

        private LoadedPokemonModelResult _loadedAlly;
        private LoadedPokemonModelResult _loadedEnemy;

        private Action<bool, BonusTier, bool, bool> _onBattleFinished;
        private bool _isBuilt;

        public LoadedPokemonModelResult LoadedAllyModel => _loadedAlly;
        public LoadedPokemonModelResult LoadedEnemyModel => _loadedEnemy;
        public ParticleSystem LastFiredParticleSystem => _vfxController != null ? _vfxController.LastActiveSystem : null;

        public void Initialize(
            Transform canvasParent,
            CinemachineCamera battleCam,
            EmbeddedGameDatabase db,
            PokemonAssetCacheService assets,
            AudioManager audio,
            IRandomSource rng)
        {
            _battleCam = battleCam;
            _db = db;
            _assets = assets;
            _audio = audio;
            _rng = rng;

            if (!_isBuilt) BuildArenaAndHud(canvasParent);
            SetActive(false);
        }

        private void BuildArenaAndHud(Transform canvasParent)
        {
            _isBuilt = true;

            _stageRoot = new GameObject("BattleStage3D");
            _stageRoot.transform.position = new Vector3(0f, 0f, -180f);

            _modelLoader = _stageRoot.AddComponent<PokemonModelLoader>();
            _vfxController = _stageRoot.AddComponent<ElementalVfxController>();
            _impulseSource = _stageRoot.AddComponent<CinemachineImpulseSource>();

            // Arena Floor & Two Pedestals
            var floor = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            floor.name = "BattleArenaFloor";
            floor.transform.SetParent(_stageRoot.transform, false);
            floor.transform.localPosition = new Vector3(0f, -0.25f, 0f);
            floor.transform.localScale = new Vector3(26f, 0.5f, 20f);
            floor.GetComponent<Renderer>().material = Palette.CreateUrpLitMaterial(Palette.PanelSlate, 0.2f);

            var allyPad = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            allyPad.name = "AllyPlatform";
            allyPad.transform.SetParent(_stageRoot.transform, false);
            allyPad.transform.localPosition = new Vector3(-2.6f, -0.05f, -1.2f);
            allyPad.transform.localScale = new Vector3(3.6f, 0.1f, 3.6f);
            allyPad.GetComponent<Renderer>().material = Palette.CreateUrpLitMaterial(Palette.PanelElevated, 0.3f, 0.1f, Palette.InfoCyan * 0.18f);

            var enemyPad = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            enemyPad.name = "EnemyPlatform";
            enemyPad.transform.SetParent(_stageRoot.transform, false);
            enemyPad.transform.localPosition = new Vector3(2.8f, -0.05f, 1.4f);
            enemyPad.transform.localScale = new Vector3(3.8f, 0.1f, 3.8f);
            enemyPad.GetComponent<Renderer>().material = Palette.CreateUrpLitMaterial(Palette.PanelElevated, 0.3f, 0.1f, Palette.CrimsonAccent * 0.22f);

            _allyAnchor = new GameObject("AllyAnchor").transform;
            _allyAnchor.SetParent(_stageRoot.transform, false);
            _allyAnchor.position = _stageRoot.transform.position + new Vector3(-2.6f, 0.0f, -1.2f);

            _enemyAnchor = new GameObject("EnemyAnchor").transform;
            _enemyAnchor.SetParent(_stageRoot.transform, false);
            _enemyAnchor.position = _stageRoot.transform.position + new Vector3(2.8f, 0.0f, 1.4f);

            var keyGo = new GameObject("ArenaKeyLight", typeof(Light));
            keyGo.transform.SetParent(_stageRoot.transform, false);
            keyGo.transform.localPosition = new Vector3(-3f, 7f, -5f);
            keyGo.transform.LookAt(_stageRoot.transform.position);
            _arenaKeyLight = keyGo.GetComponent<Light>();
            _arenaKeyLight.type = LightType.Point;
            _arenaKeyLight.range = 32f;
            _arenaKeyLight.intensity = 45f;
            _arenaKeyLight.color = Palette.BoneText;

            // Ambient drifting fog mist particles in battle arena
            var mistGo = new GameObject("ArenaFogMist");
            mistGo.transform.SetParent(_stageRoot.transform, false);
            mistGo.transform.localPosition = new Vector3(0f, 0.6f, 0f);
            _ambientFogMist = mistGo.AddComponent<ParticleSystem>();
            var mm = _ambientFogMist.main;
            mm.startLifetime = 4.0f;
            mm.startSpeed = 0.35f;
            mm.startSize = new ParticleSystem.MinMaxCurve(1.4f, 2.8f);
            mm.startColor = new Color(0.7f, 0.75f, 0.9f, 0.14f);
            var ms = _ambientFogMist.shape;
            ms.shapeType = ParticleSystemShapeType.Box;
            ms.scale = new Vector3(14f, 0.5f, 10f);
            var mat = Resources.Load<Material>("Materials/ParticleTranslucentTemplate");
            if (mat != null) mistGo.GetComponent<ParticleSystemRenderer>().material = mat;

            if (_battleCam != null)
            {
                var lookTarget = new GameObject("BattleCamTarget").transform;
                lookTarget.SetParent(_stageRoot.transform, false);
                lookTarget.localPosition = new Vector3(0.1f, 0.95f, 0.1f);
                Vector3 camPos = _stageRoot.transform.position + new Vector3(-0.3f, 3.2f, -8.6f);
                _battleCam.transform.position = camPos;
                _battleCam.Target.TrackingTarget = lookTarget;
                _battleCam.transform.LookAt(lookTarget);
                _battleCam.ForceCameraPosition(camPos, Quaternion.LookRotation(lookTarget.position - camPos));
            }

            BuildHud(canvasParent);
        }

        private void BuildHud(Transform canvasParent)
        {
            var hud = UiFactory.CreatePanel("BattleHud", canvasParent, Color.clear, false);
            _hudRoot = hud.gameObject;

            // Ally Status Card (Top-Left)
            var allyBox = UiFactory.CreatePanel("AllyStatusBox", hud, Palette.ScrimDark, false);
            allyBox.anchorMin = new Vector2(0.02f, 0.77f);
            allyBox.anchorMax = new Vector2(0.38f, 0.96f);
            allyBox.offsetMin = Vector2.zero;
            allyBox.offsetMax = Vector2.zero;
            UiFactory.AddInkBorder(allyBox.gameObject, Palette.HealEmerald, 3f);

            var apGo = new GameObject("AllyPortrait", typeof(RectTransform), typeof(Image));
            apGo.transform.SetParent(allyBox, false);
            var aprt = apGo.GetComponent<RectTransform>();
            aprt.anchorMin = new Vector2(0.02f, 0.1f);
            aprt.anchorMax = new Vector2(0.24f, 0.9f);
            aprt.offsetMin = Vector2.zero;
            aprt.offsetMax = Vector2.zero;
            _allyPortrait = apGo.GetComponent<Image>();
            _allyPortrait.preserveAspect = true;

            _allyNameText = UiFactory.CreateAdaptiveText("AllyName", allyBox, "Aliado", 18f, 26f, Palette.BoneText, TextAlignmentOptions.MidlineLeft, FontStyles.Bold);
            _allyNameText.rectTransform.anchorMin = new Vector2(0.26f, 0.58f);
            _allyNameText.rectTransform.anchorMax = new Vector2(0.97f, 0.92f);
            _allyNameText.rectTransform.offsetMin = Vector2.zero;
            _allyNameText.rectTransform.offsetMax = Vector2.zero;

            _allyStatsText = UiFactory.CreateAdaptiveText("AllyStats", allyBox, "HP 100/100 · XP 0/100", 14f, 19f, Palette.AshMutedText, TextAlignmentOptions.MidlineLeft);
            _allyStatsText.rectTransform.anchorMin = new Vector2(0.26f, 0.34f);
            _allyStatsText.rectTransform.anchorMax = new Vector2(0.97f, 0.58f);
            _allyStatsText.rectTransform.offsetMin = Vector2.zero;
            _allyStatsText.rectTransform.offsetMax = Vector2.zero;

            var allyHpBg = UiFactory.CreatePanel("AllyHpBg", allyBox, Palette.InkBlack, false);
            allyHpBg.anchorMin = new Vector2(0.26f, 0.18f);
            allyHpBg.anchorMax = new Vector2(0.96f, 0.30f);
            allyHpBg.offsetMin = Vector2.zero;
            allyHpBg.offsetMax = Vector2.zero;
            var allyHpFillRt = UiFactory.CreatePanel("AllyHpFill", allyHpBg, Palette.HealEmerald, false);
            _allyHpFill = allyHpFillRt.GetComponent<Image>();
            _allyHpFill.type = Image.Type.Filled;
            _allyHpFill.fillMethod = Image.FillMethod.Horizontal;

            var allyXpBg = UiFactory.CreatePanel("AllyXpBg", allyBox, Palette.InkBlack, false);
            allyXpBg.anchorMin = new Vector2(0.26f, 0.06f);
            allyXpBg.anchorMax = new Vector2(0.96f, 0.14f);
            allyXpBg.offsetMin = Vector2.zero;
            allyXpBg.offsetMax = Vector2.zero;
            var allyXpFillRt = UiFactory.CreatePanel("AllyXpFill", allyXpBg, Palette.InfoCyan, false);
            _allyXpFill = allyXpFillRt.GetComponent<Image>();
            _allyXpFill.type = Image.Type.Filled;
            _allyXpFill.fillMethod = Image.FillMethod.Horizontal;

            // Enemy Status Card (Top-Right)
            var enemyBox = UiFactory.CreatePanel("EnemyStatusBox", hud, Palette.ScrimDark, false);
            enemyBox.anchorMin = new Vector2(0.62f, 0.77f);
            enemyBox.anchorMax = new Vector2(0.98f, 0.96f);
            enemyBox.offsetMin = Vector2.zero;
            enemyBox.offsetMax = Vector2.zero;
            UiFactory.AddInkBorder(enemyBox.gameObject, Palette.CrimsonAccent, 3f);

            var epGo = new GameObject("EnemyPortrait", typeof(RectTransform), typeof(Image));
            epGo.transform.SetParent(enemyBox, false);
            var eprt = epGo.GetComponent<RectTransform>();
            eprt.anchorMin = new Vector2(0.76f, 0.1f);
            eprt.anchorMax = new Vector2(0.98f, 0.9f);
            eprt.offsetMin = Vector2.zero;
            eprt.offsetMax = Vector2.zero;
            _enemyPortrait = epGo.GetComponent<Image>();
            _enemyPortrait.preserveAspect = true;

            _enemyNameText = UiFactory.CreateAdaptiveText("EnemyName", enemyBox, "Enemigo", 18f, 26f, Palette.BoneText, TextAlignmentOptions.MidlineLeft, FontStyles.Bold);
            _enemyNameText.rectTransform.anchorMin = new Vector2(0.04f, 0.58f);
            _enemyNameText.rectTransform.anchorMax = new Vector2(0.74f, 0.92f);
            _enemyNameText.rectTransform.offsetMin = Vector2.zero;
            _enemyNameText.rectTransform.offsetMax = Vector2.zero;

            _enemyStatsText = UiFactory.CreateAdaptiveText("EnemyStats", enemyBox, "HP 100/100", 14f, 19f, Palette.AshMutedText, TextAlignmentOptions.MidlineLeft);
            _enemyStatsText.rectTransform.anchorMin = new Vector2(0.04f, 0.34f);
            _enemyStatsText.rectTransform.anchorMax = new Vector2(0.74f, 0.58f);
            _enemyStatsText.rectTransform.offsetMin = Vector2.zero;
            _enemyStatsText.rectTransform.offsetMax = Vector2.zero;

            var enemyHpBg = UiFactory.CreatePanel("EnemyHpBg", enemyBox, Palette.InkBlack, false);
            enemyHpBg.anchorMin = new Vector2(0.04f, 0.14f);
            enemyHpBg.anchorMax = new Vector2(0.74f, 0.28f);
            enemyHpBg.offsetMin = Vector2.zero;
            enemyHpBg.offsetMax = Vector2.zero;
            var enemyHpFillRt = UiFactory.CreatePanel("EnemyHpFill", enemyHpBg, Palette.CrimsonAccent, false);
            _enemyHpFill = enemyHpFillRt.GetComponent<Image>();
            _enemyHpFill.type = Image.Type.Filled;
            _enemyHpFill.fillMethod = Image.FillMethod.Horizontal;

            // Phobia Alert Banner (Top-Center)
            var phobiaRt = UiFactory.CreatePanel("PhobiaAlert", hud, Palette.Hex("#2A0A3B", 0.92f), false);
            phobiaRt.anchorMin = new Vector2(0.39f, 0.84f);
            phobiaRt.anchorMax = new Vector2(0.61f, 0.95f);
            phobiaRt.offsetMin = Vector2.zero;
            phobiaRt.offsetMax = Vector2.zero;
            UiFactory.AddInkBorder(phobiaRt.gameObject, Palette.PhobiaViolet, 3f);
            var phobiaTxt = UiFactory.CreateAdaptiveText("PhobiaText", phobiaRt, "¡Fobia activada! +10% daño recibido",
                14f, 20f, Palette.BoneText, TextAlignmentOptions.Center, FontStyles.Bold);
            phobiaTxt.rectTransform.anchorMin = Vector2.zero;
            phobiaTxt.rectTransform.anchorMax = Vector2.one;
            phobiaTxt.rectTransform.offsetMin = new Vector2(8f, 4f);
            phobiaTxt.rectTransform.offsetMax = new Vector2(-8f, -4f);
            _phobiaBanner = phobiaRt.gameObject;
            _phobiaBanner.SetActive(false);

            // Combat Outcome Callout (Mid-Center)
            _combatCalloutText = UiFactory.CreateAdaptiveText("CombatCallout", hud, "", 24f, 42f,
                Palette.ShinyGold, TextAlignmentOptions.Center, FontStyles.Bold | FontStyles.Italic);
            _combatCalloutText.rectTransform.anchorMin = new Vector2(0.25f, 0.64f);
            _combatCalloutText.rectTransform.anchorMax = new Vector2(0.75f, 0.77f);
            _combatCalloutText.rectTransform.offsetMin = Vector2.zero;
            _combatCalloutText.rectTransform.offsetMax = Vector2.zero;

            // Emotional Memory Comic Bark (Bottom-Left)
            var barkRt = UiFactory.CreatePanel("BattleBarkBubble", hud, Color.white, false);
            barkRt.anchorMin = new Vector2(0.02f, 0.03f);
            barkRt.anchorMax = new Vector2(0.45f, 0.25f);
            barkRt.offsetMin = Vector2.zero;
            barkRt.offsetMax = Vector2.zero;
            var barkSp = UiFactory.CreateAdaptiveText("Speaker", barkRt, "", 15f, 20f, Palette.TarnishedGold, TextAlignmentOptions.MidlineLeft, FontStyles.Bold);
            barkSp.rectTransform.anchorMin = new Vector2(0.06f, 0.68f);
            barkSp.rectTransform.anchorMax = new Vector2(0.70f, 0.88f);
            barkSp.rectTransform.offsetMin = Vector2.zero;
            barkSp.rectTransform.offsetMax = Vector2.zero;
            var barkOno = UiFactory.CreateAdaptiveText("Ono", barkRt, "", 14f, 20f, Palette.ShinyGold, TextAlignmentOptions.MidlineRight, FontStyles.Bold);
            barkOno.rectTransform.anchorMin = new Vector2(0.68f, 0.68f);
            barkOno.rectTransform.anchorMax = new Vector2(0.92f, 0.88f);
            barkOno.rectTransform.offsetMin = Vector2.zero;
            barkOno.rectTransform.offsetMax = Vector2.zero;
            var barkBody = UiFactory.CreateAdaptiveText("Body", barkRt, "", 14f, 20f, Palette.BoneText, TextAlignmentOptions.TopLeft);
            barkBody.rectTransform.anchorMin = new Vector2(0.06f, 0.14f);
            barkBody.rectTransform.anchorMax = new Vector2(0.92f, 0.66f);
            barkBody.rectTransform.offsetMin = Vector2.zero;
            barkBody.rectTransform.offsetMax = Vector2.zero;
            _battleBarkBubble = barkRt.gameObject.AddComponent<ComicSpeechBubbleView>();
            _battleBarkBubble.ConfigureRefs(barkRt.GetComponent<Image>(), barkSp, barkBody, barkOno, barkRt);

            // 4 Move Buttons (Bottom-Right 2x2)
            var movesGrid = new GameObject("MovesGrid", typeof(RectTransform), typeof(GridLayoutGroup));
            movesGrid.transform.SetParent(hud, false);
            var mgrt = movesGrid.GetComponent<RectTransform>();
            mgrt.anchorMin = new Vector2(0.47f, 0.03f);
            mgrt.anchorMax = new Vector2(0.98f, 0.27f);
            mgrt.offsetMin = Vector2.zero;
            mgrt.offsetMax = Vector2.zero;
            var grid = movesGrid.GetComponent<GridLayoutGroup>();
            grid.constraint = GridLayoutGroup.Constraint.FixedColumnCount;
            grid.constraintCount = 2;
            grid.spacing = new Vector2(12f, 10f);
            grid.cellSize = new Vector2(460f, 106f);

            for (int i = 0; i < 4; i++)
            {
                int idx = i;
                var (btn, lbl, ico) = UiFactory.CreateTouchButton($"MoveBtn_{i}", movesGrid.transform, "Ataque",
                    Palette.PanelSlate, Palette.TarnishedGold, _assets?.LoadIconSprite("type_normal"), 16f, 22f);
                _moveButtons[i] = btn;
                _moveLabels[i] = lbl;
                _moveIcons[i] = ico;
                btn.onClick.AddListener(() => OnPlayerMoveClicked(idx));
            }

            // Post-Battle Result / Evolution / Relic / Defeat Taunt Modal
            var resPanel = UiFactory.CreatePanel("BattleResultOverlay", hud, Palette.ScrimDark, true);
            _resultOverlay = resPanel.gameObject;
            var resCard = UiFactory.CreatePanel("ResultCard", resPanel, Palette.PanelSlate, true);
            resCard.anchorMin = new Vector2(0.20f, 0.16f);
            resCard.anchorMax = new Vector2(0.80f, 0.84f);
            resCard.offsetMin = Vector2.zero;
            resCard.offsetMax = Vector2.zero;
            UiFactory.AddInkBorder(resCard.gameObject, Palette.TarnishedGold, 4f);

            _resultTitle = UiFactory.CreateAdaptiveText("ResultTitle", resCard, "RESULTADO", 24f, 38f,
                Palette.ShinyGold, TextAlignmentOptions.Center, FontStyles.Bold);
            _resultTitle.rectTransform.anchorMin = new Vector2(0.06f, 0.78f);
            _resultTitle.rectTransform.anchorMax = new Vector2(0.94f, 0.94f);
            _resultTitle.rectTransform.offsetMin = Vector2.zero;
            _resultTitle.rectTransform.offsetMax = Vector2.zero;

            var relicGo = new GameObject("RelicDropIcon", typeof(RectTransform), typeof(Image));
            relicGo.transform.SetParent(resCard, false);
            var rirt = relicGo.GetComponent<RectTransform>();
            rirt.anchorMin = new Vector2(0.42f, 0.48f);
            rirt.anchorMax = new Vector2(0.58f, 0.76f);
            rirt.offsetMin = Vector2.zero;
            rirt.offsetMax = Vector2.zero;
            _resultRelicIcon = relicGo.GetComponent<Image>();
            _resultRelicIcon.preserveAspect = true;

            _resultBody = UiFactory.CreateAdaptiveText("ResultBody", resCard, "", 18f, 25f,
                Palette.BoneText, TextAlignmentOptions.Center);
            _resultBody.rectTransform.anchorMin = new Vector2(0.06f, 0.22f);
            _resultBody.rectTransform.anchorMax = new Vector2(0.94f, 0.48f);
            _resultBody.rectTransform.offsetMin = Vector2.zero;
            _resultBody.rectTransform.offsetMax = Vector2.zero;

            (_resultActionBtn, _resultActionLabel, _) = UiFactory.CreateTouchButton("ResultContinue", resCard, "CONTINUAR",
                Palette.CrimsonAccent, Palette.TarnishedGold, null, 20f, 28f);
            var rbrt = _resultActionBtn.GetComponent<RectTransform>();
            rbrt.anchorMin = new Vector2(0.28f, 0.05f);
            rbrt.anchorMax = new Vector2(0.72f, 0.18f);
            rbrt.offsetMin = Vector2.zero;
            rbrt.offsetMax = Vector2.zero;

            _resultOverlay.SetActive(false);
        }

        public void SetActive(bool active)
        {
            if (_stageRoot != null) _stageRoot.SetActive(active);
            if (_hudRoot != null) _hudRoot.SetActive(active);
            if (_battleCam != null)
            {
                _battleCam.gameObject.SetActive(active);
                if (active && _stageRoot != null)
                {
                    Vector3 camPos = _stageRoot.transform.position + new Vector3(-0.3f, 3.2f, -8.6f);
                    Vector3 lookPt = _stageRoot.transform.position + new Vector3(0.1f, 0.95f, 0.1f);
                    Quaternion rot = Quaternion.LookRotation(lookPt - camPos);
                    _battleCam.ForceCameraPosition(camPos, rot);
                    if (Camera.main != null)
                    {
                        var brain = Camera.main.GetComponent<CinemachineBrain>();
                        if (brain != null) brain.DefaultBlend = new CinemachineBlendDefinition(CinemachineBlendDefinition.Styles.Cut, 0f);
                        Camera.main.transform.SetPositionAndRotation(camPos, rot);
                    }
                }
            }
        }

        public void StartBattle(
            RunState run,
            RealmId realm,
            List<PokemonInstance> selectedTeam,
            PokemonInstance enemy,
            Action<bool, BonusTier, bool, bool> onBattleFinished)
        {
            _run = run;
            _realm = realm;
            _playerTeam = selectedTeam;
            _enemy = enemy;
            _onBattleFinished = onBattleFinished;
            _activeAllyIndex = 0;
            _playerTurnBusy = false;
            _battleEnded = false;
            _participants.Clear();

            SetActive(true);
            if (_hudRoot != null) _hudRoot.transform.SetAsLastSibling();
            _resultOverlay.SetActive(false);
            _combatCalloutText.text = "";

            ApplyCombatBiomeFog(realm);

            // Ensure first alive ally
            while (_activeAllyIndex < _playerTeam.Count && _playerTeam[_activeAllyIndex].CurrentHp <= 0)
                _activeAllyIndex++;
            if (_activeAllyIndex >= _playerTeam.Count) _activeAllyIndex = 0;

            _participants.Add(_playerTeam[_activeAllyIndex]);

            RefreshHudInstant();
            ShowEmotionalMemoryBark(_playerTeam[_activeAllyIndex]);
            StartCoroutine(LoadModelsRoutine(_playerTeam[_activeAllyIndex], _enemy));
        }

        public void ApplyCombatBiomeFog(RealmId realm)
        {
            var cols = Palette.GetRealmColors(realm);
            RenderSettings.fog = true;
            RenderSettings.fogMode = FogMode.ExponentialSquared;
            RenderSettings.fogColor = cols.fog;
            RenderSettings.fogDensity = 0.022f;
            if (_arenaKeyLight != null) _arenaKeyLight.color = cols.keyLight;
            if (_ambientFogMist != null)
            {
                var main = _ambientFogMist.main;
                Color mistCol = cols.waterOrAccent;
                mistCol.a = 0.18f;
                main.startColor = mistCol;
            }
        }

        private IEnumerator LoadModelsRoutine(PokemonInstance ally, PokemonInstance enemy)
        {
            ClearLoadedModels();
            var allyTask = _modelLoader.LoadAndPlaceAsync(ally.SpeciesId, ally.IsShiny, ally.EvolutionStage, false, _allyAnchor, _assets, false);
            var enemyTask = _modelLoader.LoadAndPlaceAsync(enemy.SpeciesId, enemy.IsShiny, enemy.EvolutionStage, enemy.IsDemonKing, _enemyAnchor, _assets, true);

            while (!allyTask.IsCompleted || !enemyTask.IsCompleted) yield return null;

            if (!allyTask.IsFaulted) _loadedAlly = allyTask.Result;
            if (!enemyTask.IsFaulted) _loadedEnemy = enemyTask.Result;
        }

        private IEnumerator ReloadAllyModelRoutine(PokemonInstance ally)
        {
            if (_loadedAlly?.Root != null) Destroy(_loadedAlly.Root);
            var task = _modelLoader.LoadAndPlaceAsync(ally.SpeciesId, ally.IsShiny, ally.EvolutionStage, false, _allyAnchor, _assets, false);
            while (!task.IsCompleted) yield return null;
            if (!task.IsFaulted) _loadedAlly = task.Result;
        }

        private void ClearLoadedModels()
        {
            if (_loadedAlly?.Root != null) Destroy(_loadedAlly.Root);
            if (_loadedEnemy?.Root != null) Destroy(_loadedEnemy.Root);
            _loadedAlly = null;
            _loadedEnemy = null;
        }

        private void RefreshHudInstant()
        {
            var ally = _playerTeam[_activeAllyIndex];
            _allyNameText.text = $"{(ally.IsShiny ? "[SHINY] " : "")}{ally.Name} (E{ally.EvolutionStage})";
            _allyStatsText.text = $"HP {ally.CurrentHp}/{ally.MaxHp} · XP {ally.Xp}/100";
            _allyHpFill.fillAmount = Mathf.Clamp01((float)ally.CurrentHp / Mathf.Max(1, ally.MaxHp));
            _allyXpFill.fillAmount = Mathf.Clamp01(ally.Xp / 100f);
            _allyPortrait.sprite = _assets.LoadPokemon2DSprite(ally.SpeciesId, ally.IsShiny);

            _enemyNameText.text = $"{(_enemy.IsShiny ? "[SHINY] " : "")}{_enemy.Name}{(_enemy.IsDemonKing ? " [REY DEMONIO]" : "")}";
            _enemyStatsText.text = $"HP {_enemy.CurrentHp}/{_enemy.MaxHp} · {_enemy.PrimaryType}";
            _enemyHpFill.fillAmount = Mathf.Clamp01((float)_enemy.CurrentHp / Mathf.Max(1, _enemy.MaxHp));
            _enemyPortrait.sprite = _assets.LoadPokemon2DSprite(_enemy.SpeciesId, _enemy.IsShiny);

            bool phobiaHit = PhobiaRules.IsTriggeredByAttacker(_run.PlayerPhobia, _enemy, _enemy.PrimaryType);
            _phobiaBanner.SetActive(phobiaHit);

            for (int i = 0; i < 4; i++)
            {
                if (i < ally.Moves.Count)
                {
                    var m = ally.Moves[i];
                    float eff = TypeChart.GetEffectiveness(m.Type, _enemy.PrimaryType, _enemy.SecondaryType);
                    string effLabel = eff == 0f ? "0x" : eff >= 2f ? $"{eff:0.#}x!" : $"{eff:0.#}x";
                    _moveButtons[i].gameObject.SetActive(true);
                    _moveLabels[i].text = $"{m.Name}\n<size=75%>{m.Type} · Pwr {m.Power} ({effLabel})</size>";
                    _moveIcons[i].sprite = _assets.LoadIconSprite(PokemonAssetCacheService.GetTypeIconKey(m.Type));
                    var img = _moveButtons[i].GetComponent<Image>();
                    img.color = Color.Lerp(Palette.PanelSlate, Palette.GetElementColor(m.Type), 0.25f);
                }
                else
                {
                    _moveButtons[i].gameObject.SetActive(false);
                }
            }
        }

        private void ShowEmotionalMemoryBark(PokemonInstance ally)
        {
            var dlg = _db.GetDialogue(ally.SpeciesId);
            string barkKey = ally.IsInfatuated ? "Infatuated" : ally.RecruitmentMethod.ToString();
            string barkText = $"{ally.Name} entra en combate a tu lado.";
            if (dlg != null && dlg.BattleBarks != null && dlg.BattleBarks.TryGetValue(barkKey, out string found))
            {
                barkText = found;
            }
            var style = ally.IsInfatuated ? ComicBubbleStyle.Wavy :
                ally.RecruitmentMethod == RecruitmentMethod.Intimidation ? ComicBubbleStyle.Jagged : ComicBubbleStyle.Standard;
            _battleBarkBubble.ShowTurn(ally.Name, barkText, style, ally.IsInfatuated ? "[OBSESIÓN]" : "", _assets);
        }

        private void OnPlayerMoveClicked(int moveIdx)
        {
            if (_playerTurnBusy || _battleEnded) return;
            var ally = _playerTeam[_activeAllyIndex];
            if (moveIdx < 0 || moveIdx >= ally.Moves.Count) return;
            StartCoroutine(ExecuteTurnRoutine(ally.Moves[moveIdx]));
        }

        private IEnumerator ExecuteTurnRoutine(MoveDefinition playerMove)
        {
            _playerTurnBusy = true;
            SetMoveButtonsInteractable(false);

            var ally = _playerTeam[_activeAllyIndex];
            yield return PerformStrikeVisualRoutine(ally, _enemy, playerMove, true, null);

            if (_enemy.CurrentHp <= 0)
            {
                yield return HandleVictoryRoutine();
                yield break;
            }

            yield return new WaitForSeconds(0.25f);

            var enemyMove = CombatEngine.ChooseBestAiMove(_enemy, ally, _rng);
            yield return PerformStrikeVisualRoutine(_enemy, ally, enemyMove, false, _run.PlayerPhobia);

            if (ally.CurrentHp <= 0)
            {
                _activeAllyIndex++;
                while (_activeAllyIndex < _playerTeam.Count && _playerTeam[_activeAllyIndex].CurrentHp <= 0)
                    _activeAllyIndex++;

                if (_activeAllyIndex >= _playerTeam.Count)
                {
                    yield return HandleDefeatRoutine();
                    yield break;
                }

                var nextAlly = _playerTeam[_activeAllyIndex];
                _participants.Add(nextAlly);
                RefreshHudInstant();
                ShowEmotionalMemoryBark(nextAlly);
                yield return ReloadAllyModelRoutine(nextAlly);
            }

            _playerTurnBusy = false;
            SetMoveButtonsInteractable(true);
        }

        private IEnumerator PerformStrikeVisualRoutine(
            PokemonInstance attacker,
            PokemonInstance defender,
            MoveDefinition move,
            bool attackerIsAlly,
            PhobiaType? defenderPhobia)
        {
            Vector3 from = (attackerIsAlly ? _allyAnchor : _enemyAnchor).position + Vector3.up * 0.9f;
            Vector3 to = (attackerIsAlly ? _enemyAnchor : _allyAnchor).position + Vector3.up * 0.9f;

            _audio?.PlayElementalAttackSfx(move.Type);
            yield return _vfxController.PlayAttackProjectileAndImpactRoutine(from, to, move.Type);

            var result = CombatEngine.ExecuteStrike(attacker, defender, move, defenderPhobia, _rng);

            if (result.PhobiaTriggered)
            {
                _phobiaBanner.SetActive(true);
                _audio?.PlaySfx("sfx_phobia_dread");
                _impulseSource?.GenerateImpulse(0.35f);
            }
            if (result.Outcome == AttackOutcome.CriticalMax)
            {
                _audio?.PlaySfx("sfx_crit_shatter");
                _impulseSource?.GenerateImpulse(0.45f);
            }

            _combatCalloutText.text = result.Outcome switch
            {
                AttackOutcome.Miss => "¡FALLO! (0)",
                AttackOutcome.Graze => $"¡ROCE! (-{result.DamageDealt})",
                AttackOutcome.CriticalMax => $"¡CRÍTICO MÁXIMO! (-{result.DamageDealt})",
                _ => $"¡IMPACTO! (-{result.DamageDealt})"
            };
            _combatCalloutText.color = result.Outcome switch
            {
                AttackOutcome.Miss => Palette.AshMutedText,
                AttackOutcome.CriticalMax => Palette.ShinyGold,
                _ => Palette.BoneText
            };

            // Tween HP bar smoothly
            Image targetFill = attackerIsAlly ? _enemyHpFill : _allyHpFill;
            float startFill = targetFill.fillAmount;
            float endFill = Mathf.Clamp01((float)defender.CurrentHp / Mathf.Max(1, defender.MaxHp));
            yield return Ease.Tween(0.28f, u => targetFill.fillAmount = Mathf.Lerp(startFill, endFill, u), Ease.OutCubic, false);

            RefreshHudInstant();
        }

        private IEnumerator HandleVictoryRoutine()
        {
            _battleEnded = true;
            _audio?.PlaySfx("sfx_victory");

            bool anyEvolved = false;
            var summary = new System.Text.StringBuilder();
            summary.AppendLine($"¡{_enemy.Name} ha caído!");

            foreach (var p in _participants)
            {
                int prevXp = p.Xp;
                var prog = ProgressionService.ApplyBattleXp(p, true, _db.SpeciesById, _rng);
                if (prog.EvolutionsTriggered > 0)
                {
                    anyEvolved = true;
                    _audio?.PlaySfx("sfx_evolve_fanfare");
                    summary.AppendLine($"¡{p.Name} alcanzó 100 XP y EVOLUCIONÓ!");
                }
                else if (prog.StatBoostsApplied > 0)
                {
                    summary.AppendLine($"¡{p.Name} (+{prog.XpGranted} XP) ganó +2% permanente en {prog.LastBoostedStat}!");
                }
                else
                {
                    summary.AppendLine($"{p.Name}: +{prog.XpGranted} XP ({prevXp} → {p.Xp}/100)");
                }
            }

            // Animate active ally XP bar
            var curAlly = _playerTeam[_activeAllyIndex];
            float endXp = Mathf.Clamp01(curAlly.Xp / 100f);
            yield return Ease.Tween(0.32f, u => _allyXpFill.fillAmount = Mathf.Lerp(_allyXpFill.fillAmount, endXp, u), Ease.OutCubic, true);

            BonusTier drop = _enemy.IsDemonKing ? BonusTier.None : BonusLootService.RollVictoryBonus(_rng);
            if (drop != BonusTier.None)
            {
                _run.Bonuses.Add(drop);
                summary.AppendLine($"Reliquia obtenida: +{(int)drop} al Dado del Destino.");
                _resultRelicIcon.gameObject.SetActive(true);
                _resultRelicIcon.sprite = _assets.LoadIconSprite(PokemonAssetCacheService.GetBonusIconKey(drop));
            }
            else
            {
                _resultRelicIcon.gameObject.SetActive(false);
            }

            bool phobiaBeat = PhobiaRules.IsTriggeredByAttacker(_run.PlayerPhobia, _enemy, _enemy.PrimaryType);
            if (!_enemy.IsDemonKing)
            {
                _enemy.CurrentHp = _enemy.MaxHp;
                _enemy.RecruitmentMethod = RecruitmentMethod.CombatVictory;
                _run.Roster.Add(_enemy);
                summary.AppendLine($"{_enemy.Name} se ha unido a tu reserva.");
            }

            _resultOverlay.SetActive(true);
            _resultTitle.text = _enemy.IsDemonKing ? "¡REY DEMONIO DERROTADO!" : "¡VICTORIA EN COMBATE!";
            _resultTitle.color = Palette.ShinyGold;
            _resultBody.text = summary.ToString();
            _resultActionLabel.text = "CONTINUAR";
            _resultActionBtn.onClick.RemoveAllListeners();
            _resultActionBtn.onClick.AddListener(() =>
            {
                _audio?.PlaySfx("sfx_ui_click");
                ClearLoadedModels();
                SetActive(false);
                _onBattleFinished?.Invoke(true, drop, anyEvolved, phobiaBeat);
            });
        }

        private IEnumerator HandleDefeatRoutine()
        {
            _battleEnded = true;
            _audio?.PlaySfx("sfx_defeat");

            foreach (var p in _participants)
            {
                ProgressionService.ApplyBattleXp(p, false, _db.SpeciesById, _rng);
            }
            yield return new WaitForSeconds(0.25f);

            string taunt;
            if (_enemy.IsDemonKing)
            {
                var dk = _db.GetDemonKing(_run.DemonKingPokemonId);
                int idx = Mathf.Clamp(_run.DemonKingAttemptsUsed, 0, 2);
                taunt = dk != null && dk.AttemptTaunts.Count > idx
                    ? dk.AttemptTaunts[idx]
                    : "Has caído ante el Rey Demonio.";
            }
            else
            {
                var dlg = _db.GetDialogue(_enemy.SpeciesId);
                taunt = dlg?.DefeatTaunt ?? "Nunca debiste haber venido a este mundo; por eso este fue tu fin.";
            }

            _resultOverlay.SetActive(true);
            _resultRelicIcon.gameObject.SetActive(false);
            _resultTitle.text = "EQUIPO DERROTADO (+15 XP)";
            _resultTitle.color = Palette.CrimsonGlow;
            _resultBody.text = $"\"{_enemy.Name}\": {taunt}";
            _resultActionLabel.text = _enemy.IsDemonKing ? "ACEPTAR DESTINO" : "TIRAR DADO DE HUIDA (d20)";
            _resultActionBtn.onClick.RemoveAllListeners();
            _resultActionBtn.onClick.AddListener(() =>
            {
                _audio?.PlaySfx("sfx_ui_click");
                ClearLoadedModels();
                SetActive(false);
                _onBattleFinished?.Invoke(false, BonusTier.None, false, false);
            });
        }

        private void SetMoveButtonsInteractable(bool state)
        {
            foreach (var b in _moveButtons)
            {
                if (b != null) b.interactable = state;
            }
        }
    }
}
