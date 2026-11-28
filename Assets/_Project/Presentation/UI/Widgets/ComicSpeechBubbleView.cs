using System.Collections;
using PokeIsekai.Data;
using PokeIsekai.Domain.Models;
using PokeIsekai.Presentation.Theme;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace PokeIsekai.Presentation.UI.Widgets
{
    public sealed class ComicSpeechBubbleView : MonoBehaviour
    {
        [SerializeField] private Image _bubbleBackground;
        [SerializeField] private TextMeshProUGUI _speakerTag;
        [SerializeField] private TextMeshProUGUI _bodyText;
        [SerializeField] private TextMeshProUGUI _onomatopoeiaText;
        [SerializeField] private RectTransform _bubbleRoot;

        public void ConfigureRefs(
            Image bg,
            TextMeshProUGUI speakerTag,
            TextMeshProUGUI bodyText,
            TextMeshProUGUI onomatopoeiaText,
            RectTransform bubbleRoot)
        {
            _bubbleBackground = bg;
            _speakerTag = speakerTag;
            _bodyText = bodyText;
            _onomatopoeiaText = onomatopoeiaText;
            _bubbleRoot = bubbleRoot;
        }

        public void ShowTurn(string speakerName, string text, ComicBubbleStyle style, string onomatopoeia, PokemonAssetCacheService assets)
        {
            if (_bubbleBackground != null && assets != null)
            {
                string key = style switch
                {
                    ComicBubbleStyle.Jagged => "bubble_jagged",
                    ComicBubbleStyle.Wavy => "bubble_wavy",
                    ComicBubbleStyle.CaptionBox => "caption_narrator",
                    _ => "bubble_standard"
                };
                _bubbleBackground.sprite = assets.LoadComicSprite(key);
                _bubbleBackground.color = Color.white;
            }

            if (_speakerTag != null)
            {
                _speakerTag.text = speakerName;
                _speakerTag.color = style switch
                {
                    ComicBubbleStyle.Jagged => Palette.CrimsonGlow,
                    ComicBubbleStyle.Wavy => Palette.SeductionRose,
                    ComicBubbleStyle.CaptionBox => Palette.TarnishedGold,
                    _ => Palette.BoneText
                };
            }

            if (_bodyText != null)
            {
                _bodyText.text = text;
                _bodyText.color = Palette.BoneText;
            }

            if (_onomatopoeiaText != null)
            {
                bool hasOno = !string.IsNullOrEmpty(onomatopoeia);
                _onomatopoeiaText.gameObject.SetActive(hasOno);
                if (hasOno)
                {
                    _onomatopoeiaText.text = onomatopoeia;
                    _onomatopoeiaText.color = style == ComicBubbleStyle.Wavy ? Palette.SeductionRose : Palette.ShinyGold;
                }
            }

            if (_bubbleRoot != null && gameObject.activeInHierarchy)
            {
                StopAllCoroutines();
                StartCoroutine(PopRoutine());
            }
        }

        private IEnumerator PopRoutine()
        {
            yield return Ease.Tween(0.20f, v =>
            {
                float s = Mathf.Lerp(0.86f, 1.0f, v);
                _bubbleRoot.localScale = new Vector3(s, s, 1f);
            }, Ease.OutBack, true);
        }
    }
}
