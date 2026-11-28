using System;
using PokeIsekai.Data;
using PokeIsekai.Domain.Models;
using PokeIsekai.Presentation.Theme;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace PokeIsekai.Presentation.UI.Widgets
{
    public sealed class PokemonCardView : MonoBehaviour
    {
        [SerializeField] private Image _frameBg;
        [SerializeField] private Image _portraitImage;
        [SerializeField] private Image _primaryTypeIcon;
        [SerializeField] private Image _secondaryTypeIcon;
        [SerializeField] private Image _genderIcon;
        [SerializeField] private Image _shinyIcon;
        [SerializeField] private TextMeshProUGUI _nameText;
        [SerializeField] private TextMeshProUGUI _metaText;
        [SerializeField] private Image _hpFill;
        [SerializeField] private Image _xpFill;
        [SerializeField] private Image _selectionRing;
        [SerializeField] private Button _cardButton;

        public void Bind(
            PokemonInstance pokemon,
            PokemonAssetCacheService assets,
            bool selected,
            Action onClick = null)
        {
            if (pokemon == null) return;

            if (_frameBg != null)
            {
                _frameBg.color = pokemon.IsShiny ? Palette.Hex("#282112") : Palette.PanelSlate;
            }

            if (_portraitImage != null && assets != null)
            {
                _portraitImage.sprite = assets.LoadPokemon2DSprite(pokemon.SpeciesId, pokemon.IsShiny);
                _portraitImage.preserveAspect = true;
                _portraitImage.color = Color.white;
            }

            if (_primaryTypeIcon != null && assets != null)
            {
                _primaryTypeIcon.sprite = assets.LoadIconSprite(PokemonAssetCacheService.GetTypeIconKey(pokemon.PrimaryType));
                _primaryTypeIcon.gameObject.SetActive(true);
            }

            if (_secondaryTypeIcon != null && assets != null)
            {
                bool hasSec = pokemon.SecondaryType != ElementType.None && pokemon.SecondaryType != pokemon.PrimaryType;
                _secondaryTypeIcon.gameObject.SetActive(hasSec);
                if (hasSec)
                    _secondaryTypeIcon.sprite = assets.LoadIconSprite(PokemonAssetCacheService.GetTypeIconKey(pokemon.SecondaryType));
            }

            if (_genderIcon != null && assets != null)
            {
                string gKey = pokemon.Gender switch
                {
                    PokemonGender.Male => "gender_male",
                    PokemonGender.Female => "gender_female",
                    _ => "gender_genderless"
                };
                _genderIcon.sprite = assets.LoadIconSprite(gKey);
            }

            if (_shinyIcon != null && assets != null)
            {
                _shinyIcon.sprite = assets.LoadIconSprite("icon_shiny");
                _shinyIcon.gameObject.SetActive(pokemon.IsShiny);
            }

            if (_nameText != null)
            {
                string prefix = pokemon.IsInfatuated ? "[OBSESIÓN] " : "";
                _nameText.text = $"{prefix}{pokemon.Name}";
                _nameText.color = pokemon.IsShiny ? Palette.ShinyGold : Palette.BoneText;
            }

            if (_metaText != null)
            {
                string recLabel = pokemon.RecruitmentMethod switch
                {
                    RecruitmentMethod.Starter => "Inicial",
                    RecruitmentMethod.Persuasion => "Persuadido",
                    RecruitmentMethod.Deception => "Engañado",
                    RecruitmentMethod.Intimidation => "Intimidado",
                    _ => "Combate"
                };
                _metaText.text = $"E{pokemon.EvolutionStage} · {recLabel} · HP {pokemon.CurrentHp}/{pokemon.MaxHp} · XP {pokemon.Xp}/100";
                _metaText.color = Palette.AshMutedText;
            }

            if (_hpFill != null)
            {
                _hpFill.fillAmount = pokemon.MaxHp > 0 ? Mathf.Clamp01((float)pokemon.CurrentHp / pokemon.MaxHp) : 0f;
                _hpFill.color = pokemon.CurrentHp > pokemon.MaxHp * 0.35f ? Palette.HealEmerald : Palette.CrimsonAccent;
            }

            if (_xpFill != null)
            {
                _xpFill.fillAmount = Mathf.Clamp01(pokemon.Xp / 100f);
                _xpFill.color = Palette.InfoCyan;
            }

            if (_selectionRing != null)
            {
                _selectionRing.enabled = selected;
                _selectionRing.color = Palette.TarnishedGold;
            }

            if (_cardButton != null)
            {
                _cardButton.onClick.RemoveAllListeners();
                if (onClick != null)
                {
                    _cardButton.onClick.AddListener(() => onClick());
                    _cardButton.interactable = true;
                }
                else
                {
                    _cardButton.interactable = false;
                }
            }
        }

        public void BindSpeciesPreview(PokemonSpecies sp, PokemonAssetCacheService assets, bool selected, Action onClick)
        {
            if (sp == null) return;
            var preview = new PokemonInstance
            {
                SpeciesId = sp.Id,
                Name = sp.Name,
                PrimaryType = sp.PrimaryType,
                SecondaryType = sp.SecondaryType,
                EvolutionStage = sp.EvolutionStage,
                IsShiny = false,
                Gender = sp.GenderRule == GenderRule.FixedFemale ? PokemonGender.Female :
                    sp.GenderRule == GenderRule.Genderless ? PokemonGender.Genderless : PokemonGender.Male,
                RecruitmentMethod = RecruitmentMethod.Starter,
                MaxHp = sp.BaseHp + 55,
                CurrentHp = sp.BaseHp + 55,
                Xp = 0
            };
            Bind(preview, assets, selected, onClick);
            if (_metaText != null)
            {
                _metaText.text = $"Etapa {sp.EvolutionStage} · {sp.PrimaryType} · Cadena 3 Fases";
            }
        }

        public void ConfigureRefs(
            Image frameBg,
            Image portrait,
            Image type1,
            Image type2,
            Image gender,
            Image shiny,
            TextMeshProUGUI nameText,
            TextMeshProUGUI metaText,
            Image hpFill,
            Image xpFill,
            Image selectionRing,
            Button button)
        {
            _frameBg = frameBg;
            _portraitImage = portrait;
            _primaryTypeIcon = type1;
            _secondaryTypeIcon = type2;
            _genderIcon = gender;
            _shinyIcon = shiny;
            _nameText = nameText;
            _metaText = metaText;
            _hpFill = hpFill;
            _xpFill = xpFill;
            _selectionRing = selectionRing;
            _cardButton = button;
        }
    }
}
