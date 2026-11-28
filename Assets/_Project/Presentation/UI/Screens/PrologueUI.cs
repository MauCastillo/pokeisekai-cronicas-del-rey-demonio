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
    public sealed class PrologueUI : MonoBehaviour
    {
        private GameObject _root;
        private GameObject _phobiaStepPanel;
        private GameObject _starterStepPanel;
        private TextMeshProUGUI _narrativeText;
        private readonly List<PokemonCardView> _starterCards = new List<PokemonCardView>();

        private EmbeddedGameDatabase _db;
        private PokemonAssetCacheService _assets;
        private AudioManager _audio;
        private PhobiaType _chosenPhobia;
        private Action<PhobiaType, PokemonSpecies> _onPrologueCompleted;
        private bool _isBuilt;

        public void Initialize(Transform canvasParent, EmbeddedGameDatabase db, PokemonAssetCacheService assets, AudioManager audio)
        {
            _db = db;
            _assets = assets;
            _audio = audio;
            if (!_isBuilt) BuildUi(canvasParent);
            Hide();
        }

        private void BuildUi(Transform canvasParent)
        {
            _isBuilt = true;
            var root = UiFactory.CreatePanel("PrologueScreen", canvasParent, Palette.ObsidianBg, true);
            _root = root.gameObject;

            var header = UiFactory.CreatePanel("NarrativeHeader", root, Palette.PanelSlate, false);
            header.anchorMin = new Vector2(0.05f, 0.68f);
            header.anchorMax = new Vector2(0.95f, 0.94f);
            header.offsetMin = Vector2.zero;
            header.offsetMax = Vector2.zero;
            UiFactory.AddInkBorder(header.gameObject, Palette.CrimsonAccent, 4f);

            _narrativeText = UiFactory.CreateAdaptiveText("PrologueNarrative", header,
                "No fuiste invocado como un héroe elegido. Fuiste arrojado como ceniza descartable a un continente fracturado por el Rey Demonio.\nAntes de despertar entre los restos, responde: ¿QUÉ TE HACE TEMBLAR EN LA OSCURIDAD?",
                18f, 28f, Palette.BoneText, TextAlignmentOptions.Center);
            _narrativeText.rectTransform.anchorMin = new Vector2(0.04f, 0.08f);
            _narrativeText.rectTransform.anchorMax = new Vector2(0.96f, 0.92f);
            _narrativeText.rectTransform.offsetMin = Vector2.zero;
            _narrativeText.rectTransform.offsetMax = Vector2.zero;

            // Step 1: 3 Phobias
            var phobiaRow = new GameObject("PhobiaRow", typeof(RectTransform), typeof(HorizontalLayoutGroup));
            phobiaRow.transform.SetParent(root, false);
            var prt = phobiaRow.GetComponent<RectTransform>();
            prt.anchorMin = new Vector2(0.06f, 0.16f);
            prt.anchorMax = new Vector2(0.94f, 0.60f);
            prt.offsetMin = Vector2.zero;
            prt.offsetMax = Vector2.zero;
            var phlg = phobiaRow.GetComponent<HorizontalLayoutGroup>();
            phlg.spacing = 24f;
            phlg.childControlWidth = true;
            phlg.childControlHeight = true;
            phlg.childForceExpandWidth = true;
            _phobiaStepPanel = phobiaRow;

            var (bDark, _, _) = UiFactory.CreateTouchButton("PhobiaDarkness", phobiaRow.transform,
                "OSCURIDAD\n<size=75%>Siniestro y Fantasma\n(+10% daño recibido)</size>",
                Palette.Hex("#1A1228"), Palette.PhobiaViolet, _assets?.LoadIconSprite("phobia_darkness"), 18f, 26f);
            var (bBug, _, _) = UiFactory.CreateTouchButton("PhobiaInsects", phobiaRow.transform,
                "INSECTOS / BICHOS\n<size=75%>Tipo Bicho\n(+10% daño recibido)</size>",
                Palette.Hex("#1D2612"), Palette.Hex("#A6B91A"), _assets?.LoadIconSprite("phobia_insects"), 18f, 26f);
            var (bDeath, _, _) = UiFactory.CreateTouchButton("PhobiaDeath", phobiaRow.transform,
                "LA MUERTE\n<size=75%>Fantasma, Veneno y Siniestro\n(+10% daño recibido)</size>",
                Palette.Hex("#291016"), Palette.CrimsonGlow, _assets?.LoadIconSprite("phobia_death"), 18f, 26f);

            bDark.onClick.AddListener(() => SelectPhobia(PhobiaType.Darkness));
            bBug.onClick.AddListener(() => SelectPhobia(PhobiaType.Insects));
            bDeath.onClick.AddListener(() => SelectPhobia(PhobiaType.Death));

            // Step 2: 3 Starters (Pokedex Grid Cards)
            var starterRow = new GameObject("StarterRow", typeof(RectTransform), typeof(HorizontalLayoutGroup));
            starterRow.transform.SetParent(root, false);
            var srt = starterRow.GetComponent<RectTransform>();
            srt.anchorMin = new Vector2(0.05f, 0.12f);
            srt.anchorMax = new Vector2(0.95f, 0.62f);
            srt.offsetMin = Vector2.zero;
            srt.offsetMax = Vector2.zero;
            var shlg = starterRow.GetComponent<HorizontalLayoutGroup>();
            shlg.spacing = 20f;
            shlg.childControlWidth = true;
            shlg.childControlHeight = true;
            shlg.childForceExpandWidth = true;
            _starterStepPanel = starterRow;

            for (int i = 0; i < 3; i++)
            {
                var card = UiFactory.CreatePokedexCard($"StarterCard_{i}", starterRow.transform);
                _starterCards.Add(card);
            }
        }

        public void BeginPrologue(Action<PhobiaType, PokemonSpecies> onCompleted)
        {
            _onPrologueCompleted = onCompleted;
            _root.SetActive(true);
            _phobiaStepPanel.SetActive(true);
            _starterStepPanel.SetActive(false);
            _narrativeText.text = "No fuiste invocado como un héroe elegido. Fuiste arrojado como ceniza descartable a un continente fracturado por el Rey Demonio.\nAntes de despertar entre los restos, confiesa tu trauma: ¿QUÉ TE ATERRA?";
        }

        public void Hide()
        {
            if (_root != null) _root.SetActive(false);
        }

        private void SelectPhobia(PhobiaType phobia)
        {
            _chosenPhobia = phobia;
            _audio?.PlaySfx("sfx_phobia_dread");

            string reaction = phobia switch
            {
                PhobiaType.Darkness => "Temes a la Oscuridad. Las sombras de este reino susurran que los tipos Siniestro y Fantasma golpearán tu alma con +10% más crueldad.",
                PhobiaType.Insects => "Temes a los Insectos. El zumbido de quitina en la espesura te paraliza; el tipo Bicho te infligirá +10% de daño adicional.",
                _ => "Temes a la Muerte. El hedor sepulcral de Fantasma, Veneno y Siniestro perforará tus defensas con +10% de daño adicional."
            };

            _narrativeText.text = $"{reaction}\n\nElige a 1 de estas 3 criaturas en su etapa inicial para sobrevivir:";
            _phobiaStepPanel.SetActive(false);
            _starterStepPanel.SetActive(true);

            var starters = _db.Starters;
            for (int i = 0; i < _starterCards.Count; i++)
            {
                if (i < starters.Count)
                {
                    var sp = starters[i];
                    _starterCards[i].gameObject.SetActive(true);
                    _starterCards[i].BindSpeciesPreview(sp, _assets, false, () =>
                    {
                        _audio?.PlaySfx("sfx_ui_click");
                        Hide();
                        _onPrologueCompleted?.Invoke(_chosenPhobia, sp);
                    });
                }
                else
                {
                    _starterCards[i].gameObject.SetActive(false);
                }
            }
        }
    }
}
