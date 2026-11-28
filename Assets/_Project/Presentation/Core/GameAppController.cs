using System.Collections;
using System.Collections.Generic;
using System.Linq;
using PokeIsekai.Data;
using PokeIsekai.Domain.Models;
using PokeIsekai.Domain.Services;
using PokeIsekai.Presentation.Audio;
using PokeIsekai.Presentation.Combat3D;
using PokeIsekai.Presentation.Dice3D;
using PokeIsekai.Presentation.Overworld3D;
using PokeIsekai.Presentation.Theme;
using PokeIsekai.Presentation.UI.Screens;
using PokeIsekai.Presentation.UI.Widgets;
using PokeIsekai.Presentation.VisualNovel;
using Unity.Cinemachine;
using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.UI;

namespace PokeIsekai.Presentation.Core
{
    public enum GameAppState
    {
        Title = 0,
        Prologue = 1,
        Overworld = 2,
        VisualNovel = 3,
        DiceRoll = 4,
        TeamSelect = 5,
        Combat = 6,
        Paused = 7,
        Victory = 8,
        GameOver = 9,
        ForbiddenChronicles = 10
    }

    public sealed class GameAppController : MonoBehaviour
    {
        [SerializeField] private CinemachineCamera _overworldCam;
        [SerializeField] private CinemachineCamera _battleCam;
        [SerializeField] private Light _mainKeyLight;
        [SerializeField] private AudioMixer _audioMixer;
        [SerializeField] private RectTransform _safeAreaRoot;

        public GameAppState CurrentState { get; private set; } = GameAppState.Title;
        public RunState ActiveRun => _run;
        public MetaProgressionData MetaProgression => _meta;
        public EmbeddedGameDatabase Database => _db;
        public OverworldMap3DController Overworld3D => _overworldMap;
        public BattleScene3DController Battle3D => _battleController;
        public DiceOverlay3DController DiceOverlay => _diceOverlay;
        public OverworldHudUI OverworldHud => _overworldHud;

        private EmbeddedGameDatabase _db;
        private PokemonAssetCacheService _assets;
        private SaveRepository _saveRepo;
        private IRandomSource _rng;

        private AudioManager _audio;
        private OverworldMap3DController _overworldMap;
        private BattleScene3DController _battleController;
        private DiceOverlay3DController _diceOverlay;
        private VisualNovelComicUI _vnUi;
        private TitleScreenUI _titleUi;
        private PrologueUI _prologueUi;
        private OverworldHudUI _overworldHud;
        private TeamSelectUI _teamSelectUi;
        private PauseAndSettingsUI _pauseUi;
        private AchievementToastUI _achievementUi;
        private ForbiddenChroniclesUI _chroniclesUi;
        private EndScreenUI _endUi;
        private Image _fadeOverlay;

        private RunState _run;
        private MetaProgressionData _meta;
        private OverworldNodeState _currentNode;
        private bool _initialized;

        private void Awake()
        {
            BootstrapIfNeeded();
        }

        public void BootstrapIfNeeded(string customSavePath = null, IRandomSource customRng = null)
        {
            if (_initialized) return;
            _initialized = true;

            _db = EmbeddedGameDatabase.LoadFromResources();
            _assets = new PokemonAssetCacheService();
            _saveRepo = new SaveRepository(customSavePath);
            _rng = customRng ?? new SeededRandomSource();

            _run = _saveRepo.LoadRunState();
            _meta = _saveRepo.LoadMetaProgression();

            if (_safeAreaRoot == null)
            {
                var canvas = FindAnyObjectByType<Canvas>();
                if (canvas != null)
                {
                    var fitter = canvas.GetComponentInChildren<SafeAreaFitter>();
                    _safeAreaRoot = fitter != null ? fitter.GetComponent<RectTransform>() : canvas.GetComponent<RectTransform>();
                }
            }

            _audio = GetComponentInChildren<AudioManager>() ?? gameObject.AddComponent<AudioManager>();
            _audio.Initialize(_audioMixer, _meta.MusicVolume, _meta.SfxVolume);

            _overworldMap = FindAnyObjectByType<OverworldMap3DController>() ?? new GameObject("OverworldMap3D").AddComponent<OverworldMap3DController>();
            _overworldMap.SetupReferences(_overworldCam, _mainKeyLight);

            _battleController = FindAnyObjectByType<BattleScene3DController>() ?? new GameObject("BattleScene3D").AddComponent<BattleScene3DController>();
            _battleController.Initialize(_safeAreaRoot, _battleCam, _db, _assets, _audio, _rng);

            _diceOverlay = gameObject.AddComponent<DiceOverlay3DController>();
            _diceOverlay.Initialize(_safeAreaRoot, _assets, _audio, _rng);

            _vnUi = gameObject.AddComponent<VisualNovelComicUI>();
            _vnUi.Initialize(_safeAreaRoot, _db, _assets, _audio, _rng);

            _titleUi = gameObject.AddComponent<TitleScreenUI>();
            _titleUi.Initialize(_safeAreaRoot, _assets, _audio,
                onNewRun: StartPrologueFlow,
                onContinueRun: ContinueExistingRun,
                onOpenChronicles: OpenChroniclesFromTitle,
                onOpenAchievements: () => _achievementUi.OpenGallery(_meta),
                onOpenSettings: () => _pauseUi.Open(false, _meta.MusicVolume, _meta.SfxVolume));

            _prologueUi = gameObject.AddComponent<PrologueUI>();
            _prologueUi.Initialize(_safeAreaRoot, _db, _assets, _audio);

            _overworldHud = gameObject.AddComponent<OverworldHudUI>();
            _overworldHud.Initialize(_safeAreaRoot, _db, _assets, _audio,
                onEnterCurrentNode: EnterCurrentNode,
                onPause: () => _pauseUi.Open(true, _meta.MusicVolume, _meta.SfxVolume));

            _teamSelectUi = gameObject.AddComponent<TeamSelectUI>();
            _teamSelectUi.Initialize(_safeAreaRoot, _assets, _audio);

            _pauseUi = gameObject.AddComponent<PauseAndSettingsUI>();
            _pauseUi.Initialize(_safeAreaRoot, _audio,
                onResume: () => { CurrentState = GameAppState.Overworld; },
                onRestart: StartPrologueFlow,
                onReturnTitle: GoToTitle,
                onVolumesChanged: (m, s) =>
                {
                    _meta.MusicVolume = m;
                    _meta.SfxVolume = s;
                    _saveRepo.SaveMetaProgression(_meta);
                });

            _achievementUi = gameObject.AddComponent<AchievementToastUI>();
            _achievementUi.Initialize(_safeAreaRoot, _assets, _audio);

            _chroniclesUi = gameObject.AddComponent<ForbiddenChroniclesUI>();
            _chroniclesUi.Initialize(_safeAreaRoot, _db, _assets, _audio, GoToTitle);

            _endUi = gameObject.AddComponent<EndScreenUI>();
            _endUi.Initialize(_safeAreaRoot, _assets, _audio,
                onOpenChronicles: OpenChroniclesFromTitle,
                onRestart: StartPrologueFlow,
                onReturnTitle: GoToTitle);

            var fadeRt = UiFactory.CreatePanel("ScreenFadeOverlay", _safeAreaRoot, Palette.ObsidianBg, false);
            fadeRt.SetAsLastSibling();
            _fadeOverlay = fadeRt.GetComponent<Image>();
            _fadeOverlay.color = new Color(Palette.ObsidianBg.r, Palette.ObsidianBg.g, Palette.ObsidianBg.b, 0f);
            _fadeOverlay.raycastTarget = false;

            GoToTitle();
        }

        private void HideAllScreens()
        {
            _titleUi.Hide();
            _prologueUi.Hide();
            _overworldHud.Hide();
            _vnUi.Hide();
            _diceOverlay.Hide();
            _teamSelectUi.Hide();
            _pauseUi.Hide();
            _chroniclesUi.Hide();
            _endUi.Hide();
            _battleController.SetActive(false);
        }

        public void GoToTitle()
        {
            CurrentState = GameAppState.Title;
            HideAllScreens();
            _overworldMap.BuildWorld(_run, OnNodeClicked, OnSignpostClicked);
            _overworldMap.SetTitleOrbitMode(true);
            _overworldMap.ApplyRealmAtmosphere(RealmId.HiddenDepths);
            if (_overworldCam != null) _overworldCam.gameObject.SetActive(true);
            _titleUi.Show(_run, _meta);
            _audio.PlayBgm("bgm_title");
        }

        public void StartPrologueFlow()
        {
            CurrentState = GameAppState.Prologue;
            HideAllScreens();
            _audio.PlayBgm("bgm_vn_tension");
            _prologueUi.BeginPrologue(OnPrologueFinished);
        }

        private void OnPrologueFinished(PhobiaType phobia, PokemonSpecies starter)
        {
            _run = RunFlowAndCheckpointService.CreateNewRun(phobia, starter, _db.Catalog, _db.DemonKings, _rng);
            _saveRepo.SaveRunState(_run);
            EnterOverworld();
        }

        public void ContinueExistingRun()
        {
            if (_run == null || !_run.HasActiveRun) return;
            EnterOverworld();
        }

        public void EnterOverworld()
        {
            CurrentState = GameAppState.Overworld;
            HideAllScreens();
            _overworldMap.BuildWorld(_run, OnNodeClicked, OnSignpostClicked);
            _overworldMap.SetTitleOrbitMode(false);
            if (_overworldCam != null) _overworldCam.gameObject.SetActive(true);
            _overworldMap.ApplyRealmAtmosphere(_run.CurrentRealm);

            var currentTarget = GetNextPlayableNode();
            if (currentTarget != null) _overworldMap.MoveHeroToNode(currentTarget);

            _overworldHud.Show(_run);
            _audio.PlayRealmBgm(_run.CurrentRealm);
        }

        private OverworldNodeState GetNextPlayableNode()
        {
            return _run?.Nodes.FirstOrDefault(n => !n.IsCleared) ?? _run?.Nodes.LastOrDefault();
        }

        private void EnterCurrentNode()
        {
            var next = GetNextPlayableNode();
            if (next != null) OnNodeClicked(next);
        }

        private void OnSignpostClicked(RealmId realm, int index)
        {
            if (CurrentState != GameAppState.Overworld) return;
            _audio.PlaySfx("sfx_comic_whoosh");
            _overworldHud.ShowSignpost(realm, index);
        }

        public void OnNodeClicked(OverworldNodeState node)
        {
            if (node == null || CurrentState != GameAppState.Overworld) return;
            _currentNode = node;
            _run.CurrentRealm = node.Realm;
            _run.CurrentNodeIndex = node.IndexInRealm;
            _overworldMap.MoveHeroToNode(node);

            if (node.AssignedEncounter == null) return;
            StartVisualNovel(node.AssignedEncounter);
        }

        private void StartVisualNovel(PokemonInstance encounter)
        {
            CurrentState = GameAppState.VisualNovel;
            _overworldHud.Hide();
            _audio.PlayBgm(encounter.IsDemonKing ? "bgm_demon_king" : "bgm_vn_tension");
            var dk = _db.GetDemonKing(_run.DemonKingPokemonId);
            _vnUi.OpenEncounter(encounter, dk, _run.PlayerPhobia, _run.DemonKingAttemptsUsed, OnVnDecision);
        }

        private void OnVnDecision(SocialActionType? socialAction, int dc, int trustDelta)
        {
            var encounter = _currentNode.AssignedEncounter;
            if (!socialAction.HasValue)
            {
                OpenTeamSelectAndBattle(encounter);
                return;
            }

            CurrentState = GameAppState.DiceRoll;
            _diceOverlay.Open($"TIRADA DE {socialAction.Value.ToString().ToUpperInvariant()}", dc, _run.Bonuses, false, roll =>
            {
                if (roll.Success)
                {
                    encounter.RecruitmentMethod = socialAction.Value switch
                    {
                        SocialActionType.Persuasion => RecruitmentMethod.Persuasion,
                        SocialActionType.Deception => RecruitmentMethod.Deception,
                        _ => RecruitmentMethod.Intimidation
                    };
                    encounter.CurrentHp = encounter.MaxHp;
                    _run.Roster.Add(encounter);
                    AdvanceNodeCleared();

                    if (socialAction.Value == SocialActionType.Persuasion) TryUnlockAchievement("silver_tongue");
                    else if (socialAction.Value == SocialActionType.Deception) TryUnlockAchievement("master_deceiver");
                    else TryUnlockAchievement("iron_terror");

                    if (encounter.IsInfatuated) TryUnlockAchievement("dangerous_heart");
                    if (encounter.IsShiny) TryUnlockAchievement("shiny_hunter");

                    _saveRepo.SaveRunState(_run);
                    EnterOverworld();
                }
                else
                {
                    OpenTeamSelectAndBattle(encounter);
                }
            });
        }

        private void OpenTeamSelectAndBattle(PokemonInstance enemy)
        {
            CurrentState = GameAppState.TeamSelect;
            _teamSelectUi.Open(_run, team =>
            {
                CurrentState = GameAppState.Combat;
                if (_overworldCam != null) _overworldCam.gameObject.SetActive(false);
                _audio.PlayBgm(enemy.IsDemonKing ? "bgm_demon_king" : "bgm_realm4_obsidian");
                _battleController.StartBattle(_run, _currentNode.Realm, team, enemy, OnBattleFinished);
            });
        }

        private void OnBattleFinished(bool playerWon, BonusTier relicDrop, bool anyEvolved, bool phobiaBeat)
        {
            if (_overworldCam != null) _overworldCam.gameObject.SetActive(true);
            var enemy = _currentNode.AssignedEncounter;

            if (playerWon)
            {
                _meta.TotalBattlesWon++;
                if (anyEvolved) TryUnlockAchievement("awakened_evo");
                if (phobiaBeat) TryUnlockAchievement("overcome_fear");
                if (relicDrop == BonusTier.Plus5) TryUnlockAchievement("luck_1_percent");
                if (!enemy.IsDemonKing && enemy.IsInfatuated) TryUnlockAchievement("dangerous_heart");
                if (!enemy.IsDemonKing && enemy.IsShiny) TryUnlockAchievement("shiny_hunter");

                if (enemy.IsDemonKing)
                {
                    RunFlowAndCheckpointService.ResolveDemonKingVictory(_run, _meta);
                    TryUnlockAchievement("demon_scourge");
                    _saveRepo.SaveRunState(_run);
                    _saveRepo.SaveMetaProgression(_meta);
                    CurrentState = GameAppState.Victory;
                    HideAllScreens();
                    _endUi.ShowVictory(_db.GetDemonKing(_run.DemonKingPokemonId));
                    return;
                }

                AdvanceNodeCleared();
                _saveRepo.SaveRunState(_run);
                _saveRepo.SaveMetaProgression(_meta);
                EnterOverworld();
            }
            else
            {
                if (enemy.IsDemonKing)
                {
                    bool fullReset = RunFlowAndCheckpointService.ResolveDemonKingDefeat(_run);
                    _saveRepo.SaveRunState(_run);
                    if (fullReset)
                    {
                        CurrentState = GameAppState.GameOver;
                        HideAllScreens();
                        _endUi.ShowGameOver("Has caído 3 veces ante el Rey Demonio. Tu crónica vuelve a las cenizas iniciales.");
                    }
                    else
                    {
                        EnterOverworld();
                    }
                    return;
                }

                // Wild defeat -> Escape d20 (Realm 1 DC = 5)
                CurrentState = GameAppState.DiceRoll;
                int escapeDc = DiceEngine.GetEscapeDifficultyClass(_run.CurrentRealm);
                _diceOverlay.Open("DADO DE HUIDA (d20)", escapeDc, _run.Bonuses, true, roll =>
                {
                    var resolution = RunFlowAndCheckpointService.ResolveWildDefeatAndEscape(_run, roll.Success);
                    _saveRepo.SaveRunState(_run);
                    if (resolution == PostDefeatResolution.TotalGameOver)
                    {
                        CurrentState = GameAppState.GameOver;
                        HideAllScreens();
                        _endUi.ShowGameOver("Tu tirada de huida falló en los reinos iniciales. Game Over total.");
                    }
                    else
                    {
                        EnterOverworld();
                    }
                });
            }
        }

        private void AdvanceNodeCleared()
        {
            if (_currentNode == null) return;
            _currentNode.IsCleared = true;
            var prevRealm = _run.CurrentRealm;
            var next = GetNextPlayableNode();
            if (next != null && next.Realm != prevRealm)
            {
                _run.CurrentRealm = next.Realm;
                _run.CurrentNodeIndex = next.IndexInRealm;
                RunFlowAndCheckpointService.CaptureRealmCheckpoint(_run);
            }
        }

        private void OpenChroniclesFromTitle()
        {
            CurrentState = GameAppState.ForbiddenChronicles;
            HideAllScreens();
            TryUnlockAchievement("forbidden_chronicler");
            _saveRepo.SaveMetaProgression(_meta);
            _chroniclesUi.Open(_meta);
        }

        private void TryUnlockAchievement(string id)
        {
            if (_meta == null || _meta.UnlockedAchievementIds.Contains(id)) return;
            _meta.UnlockedAchievementIds.Add(id);
            _achievementUi?.ShowToast(id);
        }
    }
}
