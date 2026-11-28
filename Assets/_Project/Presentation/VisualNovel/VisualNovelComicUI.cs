using System;
using System.Collections.Generic;
using PokeIsekai.Data;
using PokeIsekai.Domain.Models;
using PokeIsekai.Domain.Services;
using PokeIsekai.Presentation.Audio;
using PokeIsekai.Presentation.Theme;
using PokeIsekai.Presentation.UI.Widgets;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace PokeIsekai.Presentation.VisualNovel
{
    public sealed class VisualNovelComicUI : MonoBehaviour
    {
        private GameObject _root;
        private PokemonCardView _speakerCard;
        private ComicSpeechBubbleView _bubbleView;
        private TextMeshProUGUI _trustText;
        private TextMeshProUGUI _phobiaBadge;
        private GameObject _choicesContainer;
        private GameObject _actionsContainer;

        private Button _btnChoiceA;
        private Button _btnChoiceB;
        private Button _btnChoiceC;
        private TextMeshProUGUI _txtChoiceA;
        private TextMeshProUGUI _txtChoiceB;
        private TextMeshProUGUI _txtChoiceC;

        private Button _btnPersuade;
        private Button _btnDeceive;
        private Button _btnIntimidate;
        private Button _btnFight;
        private TextMeshProUGUI _txtPersuade;
        private TextMeshProUGUI _txtDeceive;
        private TextMeshProUGUI _txtIntimidate;

        private PokemonAssetCacheService _assets;
        private EmbeddedGameDatabase _db;
        private AudioManager _audio;
        private IRandomSource _rng;

        private PokemonInstance _encounter;
        private DemonKingData _demonKing;
        private PhobiaType _playerPhobia;
        private List<VnTurnData> _activeTurns = new List<VnTurnData>();
        private int _turnIndex;
        private int _trustDelta;
        private Action<SocialActionType?, int, int> _onDecision;
        private bool _isBuilt;

        public void Initialize(Transform canvasParent, EmbeddedGameDatabase db, PokemonAssetCacheService assets, AudioManager audio, IRandomSource rng)
        {
            _db = db;
            _assets = assets;
            _audio = audio;
            _rng = rng;
            if (!_isBuilt) BuildUi(canvasParent);
            Hide();
        }

        private void BuildUi(Transform canvasParent)
        {
            _isBuilt = true;
            var root = UiFactory.CreatePanel("VisualNovelComicScreen", canvasParent, Palette.ObsidianBg, true);
            _root = root.gameObject;

            // Left Column: Pokedex Portrait Card + Trust + Phobia Warning
            var leftCol = UiFactory.CreatePanel("VnLeftPanel", root, Palette.PanelSlate, false);
            leftCol.anchorMin = new Vector2(0.03f, 0.08f);
            leftCol.anchorMax = new Vector2(0.35f, 0.92f);
            leftCol.offsetMin = Vector2.zero;
            leftCol.offsetMax = Vector2.zero;
            UiFactory.AddInkBorder(leftCol.gameObject, Palette.InkBlack, 4f);

            _speakerCard = UiFactory.CreatePokedexCard("EncounterCard", leftCol);
            var crt = _speakerCard.GetComponent<RectTransform>();
            crt.anchorMin = new Vector2(0.04f, 0.56f);
            crt.anchorMax = new Vector2(0.96f, 0.96f);
            crt.offsetMin = Vector2.zero;
            crt.offsetMax = Vector2.zero;

            _trustText = UiFactory.CreateAdaptiveText("TrustText", leftCol, "Confianza: Neutral", 18f, 24f,
                Palette.TarnishedGold, TextAlignmentOptions.Center, FontStyles.Bold);
            var trt = _trustText.rectTransform;
            trt.anchorMin = new Vector2(0.05f, 0.42f);
            trt.anchorMax = new Vector2(0.95f, 0.54f);
            trt.offsetMin = Vector2.zero;
            trt.offsetMax = Vector2.zero;

            _phobiaBadge = UiFactory.CreateAdaptiveText("PhobiaBadge", leftCol, "", 16f, 22f,
                Palette.PhobiaViolet, TextAlignmentOptions.Center, FontStyles.Bold);
            var prt = _phobiaBadge.rectTransform;
            prt.anchorMin = new Vector2(0.05f, 0.08f);
            prt.anchorMax = new Vector2(0.95f, 0.40f);
            prt.offsetMin = Vector2.zero;
            prt.offsetMax = Vector2.zero;

            // Right Column: Comic Bubble + Protagonist Reply Choices / 4 Social-Combat Actions
            var rightCol = new GameObject("VnRightPanel", typeof(RectTransform)).GetComponent<RectTransform>();
            rightCol.SetParent(root, false);
            rightCol.anchorMin = new Vector2(0.37f, 0.06f);
            rightCol.anchorMax = new Vector2(0.97f, 0.94f);
            rightCol.offsetMin = Vector2.zero;
            rightCol.offsetMax = Vector2.zero;

            var bubbleRt = UiFactory.CreatePanel("ComicBubble", rightCol, Color.white, false);
            bubbleRt.anchorMin = new Vector2(0.0f, 0.42f);
            bubbleRt.anchorMax = new Vector2(1.0f, 0.98f);
            bubbleRt.offsetMin = Vector2.zero;
            bubbleRt.offsetMax = Vector2.zero;
            var bubbleBg = bubbleRt.GetComponent<Image>();

            var speakerTag = UiFactory.CreateAdaptiveText("SpeakerTag", bubbleRt, "Hablante", 18f, 26f,
                Palette.TarnishedGold, TextAlignmentOptions.MidlineLeft, FontStyles.Bold);
            speakerTag.rectTransform.anchorMin = new Vector2(0.08f, 0.74f);
            speakerTag.rectTransform.anchorMax = new Vector2(0.70f, 0.90f);
            speakerTag.rectTransform.offsetMin = Vector2.zero;
            speakerTag.rectTransform.offsetMax = Vector2.zero;

            var onoText = UiFactory.CreateAdaptiveText("Onomatopoeia", bubbleRt, "", 20f, 32f,
                Palette.ShinyGold, TextAlignmentOptions.MidlineRight, FontStyles.Bold | FontStyles.Italic);
            onoText.rectTransform.anchorMin = new Vector2(0.68f, 0.74f);
            onoText.rectTransform.anchorMax = new Vector2(0.93f, 0.92f);
            onoText.rectTransform.offsetMin = Vector2.zero;
            onoText.rectTransform.offsetMax = Vector2.zero;

            var bodyText = UiFactory.CreateAdaptiveText("BodyText", bubbleRt, "...", 18f, 28f,
                Palette.BoneText, TextAlignmentOptions.TopLeft);
            bodyText.rectTransform.anchorMin = new Vector2(0.08f, 0.14f);
            bodyText.rectTransform.anchorMax = new Vector2(0.92f, 0.72f);
            bodyText.rectTransform.offsetMin = Vector2.zero;
            bodyText.rectTransform.offsetMax = Vector2.zero;

            _bubbleView = bubbleRt.gameObject.AddComponent<ComicSpeechBubbleView>();
            _bubbleView.ConfigureRefs(bubbleBg, speakerTag, bodyText, onoText, bubbleRt);

            // Choices Container (Vertical stack of 3 protagonist responses)
            var choicesGo = new GameObject("ChoicesContainer", typeof(RectTransform), typeof(VerticalLayoutGroup));
            choicesGo.transform.SetParent(rightCol, false);
            var chRt = choicesGo.GetComponent<RectTransform>();
            chRt.anchorMin = new Vector2(0f, 0.02f);
            chRt.anchorMax = new Vector2(1f, 0.39f);
            chRt.offsetMin = Vector2.zero;
            chRt.offsetMax = Vector2.zero;
            var vlg = choicesGo.GetComponent<VerticalLayoutGroup>();
            vlg.spacing = 10f;
            vlg.childControlWidth = true;
            vlg.childControlHeight = true;
            vlg.childForceExpandHeight = true;
            _choicesContainer = choicesGo;

            (_btnChoiceA, _txtChoiceA, _) = UiFactory.CreateTouchButton("ReplyEmpathetic", choicesGo.transform, "Responder...",
                Palette.PanelElevated, Palette.HealEmerald, null, 15f, 21f);
            (_btnChoiceB, _txtChoiceB, _) = UiFactory.CreateTouchButton("ReplyCynical", choicesGo.transform, "Responder...",
                Palette.PanelElevated, Palette.CrimsonAccent, null, 15f, 21f);
            (_btnChoiceC, _txtChoiceC, _) = UiFactory.CreateTouchButton("ReplyLore", choicesGo.transform, "Preguntar...",
                Palette.PanelElevated, Palette.TarnishedGold, null, 15f, 21f);

            _btnChoiceA.onClick.AddListener(() => AdvanceWithTrust(+1));
            _btnChoiceB.onClick.AddListener(() => AdvanceWithTrust(-1));
            _btnChoiceC.onClick.AddListener(() => AdvanceWithTrust(0));

            // 4 Final Action Buttons (2x2 grid)
            var actGo = new GameObject("ActionsContainer", typeof(RectTransform), typeof(GridLayoutGroup));
            actGo.transform.SetParent(rightCol, false);
            var aRt = actGo.GetComponent<RectTransform>();
            aRt.anchorMin = new Vector2(0f, 0.02f);
            aRt.anchorMax = new Vector2(1f, 0.39f);
            aRt.offsetMin = Vector2.zero;
            aRt.offsetMax = Vector2.zero;
            var grid = actGo.GetComponent<GridLayoutGroup>();
            grid.constraint = GridLayoutGroup.Constraint.FixedColumnCount;
            grid.constraintCount = 2;
            grid.spacing = new Vector2(14f, 12f);
            grid.cellSize = new Vector2(530f, 96f);
            _actionsContainer = actGo;

            (_btnPersuade, _txtPersuade, _) = UiFactory.CreateTouchButton("PersuasionBtn", actGo.transform, "Persuasión (d20)",
                Palette.Hex("#162B24"), Palette.HealEmerald, _assets?.LoadIconSprite("action_persuasion"), 18f, 24f);
            (_btnDeceive, _txtDeceive, _) = UiFactory.CreateTouchButton("DeceptionBtn", actGo.transform, "Engaño (d20)",
                Palette.Hex("#251936"), Palette.InfoCyan, _assets?.LoadIconSprite("action_deception"), 18f, 24f);
            (_btnIntimidate, _txtIntimidate, _) = UiFactory.CreateTouchButton("IntimidationBtn", actGo.transform, "Intimidación (d20)",
                Palette.Hex("#36151C"), Palette.CrimsonGlow, _assets?.LoadIconSprite("action_intimidation"), 18f, 24f);
            (_btnFight, _, _) = UiFactory.CreateTouchButton("FightBtn", actGo.transform, "Pelear directamente",
                Palette.Hex("#381D0F"), Palette.TarnishedGold, _assets?.LoadIconSprite("action_fight"), 18f, 24f);

            _btnPersuade.onClick.AddListener(() => FinishSocial(SocialActionType.Persuasion));
            _btnDeceive.onClick.AddListener(() => FinishSocial(SocialActionType.Deception));
            _btnIntimidate.onClick.AddListener(() => FinishSocial(SocialActionType.Intimidation));
            _btnFight.onClick.AddListener(() => FinishFight());
        }

        public void OpenEncounter(
            PokemonInstance encounter,
            DemonKingData demonKing,
            PhobiaType playerPhobia,
            int demonKingAttemptsUsed,
            Action<SocialActionType?, int, int> onDecision)
        {
            _encounter = encounter;
            _demonKing = demonKing;
            _playerPhobia = playerPhobia;
            _onDecision = onDecision;
            _turnIndex = 0;
            _trustDelta = 0;

            _root.SetActive(true);
            _root.transform.SetAsLastSibling();
            _speakerCard.Bind(encounter, _assets, false, null);

            bool phobiaHit = PhobiaRules.IsTriggeredByAttacker(playerPhobia, encounter, encounter.PrimaryType);
            _phobiaBadge.text = phobiaHit
                ? $"¡FOBIA ACTIVADA!\nEsta criatura despierta tu miedo (+10% daño recibido)."
                : encounter.IsInfatuated
                    ? "RASGO OBSESIVO\nAtracción oscura detectada (hasta 8 viñetas)."
                    : $"Rey Demonio Activo:\n{demonKing.Name} ({demonKing.PrimaryType})";

            BuildTurns(demonKingAttemptsUsed);
            RenderCurrentTurn();
        }

        public void Hide()
        {
            if (_root != null) _root.SetActive(false);
        }

        private void BuildTurns(int demonKingAttemptsUsed)
        {
            _activeTurns.Clear();

            if (_encounter.IsDemonKing)
            {
                if (demonKingAttemptsUsed > 0 && _demonKing.AttemptTaunts.Count >= demonKingAttemptsUsed)
                {
                    _activeTurns.Add(new VnTurnData
                    {
                        Speaker = _demonKing.Name,
                        BubbleStyle = ComicBubbleStyle.Jagged,
                        Onomatopoeia = "¡JAJAJA!",
                        Text = _demonKing.AttemptTaunts[Mathf.Clamp(demonKingAttemptsUsed - 1, 0, 2)]
                    });
                }
                foreach (var line in _demonKing.ThroneOpening)
                {
                    _activeTurns.Add(new VnTurnData
                    {
                        Speaker = $"{_demonKing.Name} — {_demonKing.Title}",
                        BubbleStyle = _demonKing.Archetype == DemonKingArchetype.Yandere ? ComicBubbleStyle.Wavy : ComicBubbleStyle.Jagged,
                        Onomatopoeia = "",
                        Text = line
                    });
                }
                return;
            }

            var dlg = _db.GetDialogue(_encounter.SpeciesId);
            if (dlg == null) return;

            var seq = _encounter.IsInfatuated && dlg.SeductionSequence != null
                ? dlg.SeductionSequence
                : dlg.Sequences[_rng.NextInt(0, dlg.Sequences.Count)];

            string hook = dlg.DemonKingHooks != null && dlg.DemonKingHooks.TryGetValue(_demonKing.PokemonId.ToString(), out string h)
                ? h
                : _demonKing.CatastropheSummary;

            foreach (var t in seq.Turns)
            {
                string txt = t.Text
                    .Replace("{DEMON_KING_NAME}", _demonKing.Name)
                    .Replace("{DEMON_KING_HOOK}", hook)
                    .Replace("{DEMON_KING_CATASTROPHE}", _demonKing.CatastropheNoun);

                _activeTurns.Add(new VnTurnData
                {
                    Speaker = t.Speaker == "Narrator" ? "NARRADOR" : _encounter.Name,
                    BubbleStyle = t.BubbleStyle,
                    Onomatopoeia = t.Onomatopoeia,
                    Text = txt
                });
            }
        }

        private void RenderCurrentTurn()
        {
            _trustText.text = _trustDelta > 0 ? "Confianza: Cautelosa (+1 DC)" :
                _trustDelta < 0 ? "Confianza: Hostil (-1 DC)" : "Confianza: Neutral";

            if (_turnIndex < _activeTurns.Count)
            {
                _choicesContainer.SetActive(true);
                _actionsContainer.SetActive(false);

                var turn = _activeTurns[_turnIndex];
                _bubbleView.ShowTurn(turn.Speaker, turn.Text, turn.BubbleStyle, turn.Onomatopoeia, _assets);

                var bank = _db.PlayerDialogues;
                bool phobiaTriggered = PhobiaRules.IsTriggeredByAttacker(_playerPhobia, _encounter, _encounter.PrimaryType);

                if (_encounter.IsInfatuated && bank.SeductionReply.Count > 0)
                {
                    _txtChoiceA.text = PickVariant(bank.SeductionReply);
                }
                else if (phobiaTriggered && _turnIndex == 0 && bank.PhobiaReaction.Count > 0)
                {
                    _txtChoiceA.text = PickVariant(bank.PhobiaReaction);
                }
                else
                {
                    _txtChoiceA.text = PickVariant(bank.Empathetic);
                }
                _txtChoiceB.text = PickVariant(bank.Cynical);
                _txtChoiceC.text = PickVariant(bank.LoreProbe);
            }
            else
            {
                _choicesContainer.SetActive(false);
                _actionsContainer.SetActive(true);

                int dc = DiceEngine.GetRecruitmentDifficultyClass(_encounter.EvolutionStage, _trustDelta);
                bool isBoss = _encounter.IsDemonKing;
                _btnPersuade.gameObject.SetActive(!isBoss);
                _btnDeceive.gameObject.SetActive(!isBoss);
                _btnIntimidate.gameObject.SetActive(!isBoss);

                _txtPersuade.text = $"Persuasión (CD {dc})";
                _txtDeceive.text = $"Engaño (CD {dc})";
                _txtIntimidate.text = $"Intimidación (CD {dc})";

                _bubbleView.ShowTurn(
                    isBoss ? _demonKing.Name : _encounter.Name,
                    isBoss ? "No hay negociación ni huida en el trono. ¡Saca a tus criaturas!"
                           : "Se acabó la charla. ¿Intentas persuadirme, engañarme, intimidarme... o peleamos?",
                    ComicBubbleStyle.Jagged, "¡CLIMAX!", _assets);
            }
        }

        private string PickVariant(List<string> list)
        {
            if (list == null || list.Count == 0) return "Continuar...";
            return list[_rng.NextInt(0, list.Count)];
        }

        private void AdvanceWithTrust(int delta)
        {
            _audio?.PlaySfx("sfx_comic_whoosh");
            _trustDelta = Mathf.Clamp(_trustDelta + delta, -1, 1);
            _turnIndex++;
            RenderCurrentTurn();
        }

        private void FinishSocial(SocialActionType action)
        {
            _audio?.PlaySfx("sfx_ui_click");
            int dc = DiceEngine.GetRecruitmentDifficultyClass(_encounter.EvolutionStage, _trustDelta);
            Hide();
            _onDecision?.Invoke(action, dc, _trustDelta);
        }

        private void FinishFight()
        {
            _audio?.PlaySfx("sfx_ui_click");
            Hide();
            _onDecision?.Invoke(null, 0, _trustDelta);
        }
    }
}
