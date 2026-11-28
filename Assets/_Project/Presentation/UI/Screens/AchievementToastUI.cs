using System.Collections;
using System.Collections.Generic;
using PokeIsekai.Data;
using PokeIsekai.Domain.Models;
using PokeIsekai.Presentation.Audio;
using PokeIsekai.Presentation.Core;
using PokeIsekai.Presentation.Theme;
using PokeIsekai.Presentation.UI.Widgets;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace PokeIsekai.Presentation.UI.Screens
{
    public sealed class AchievementToastUI : MonoBehaviour
    {
        private RectTransform _toastRt;
        private TextMeshProUGUI _toastTitle;
        private TextMeshProUGUI _toastDesc;

        private GameObject _galleryModal;
        private Transform _galleryContent;
        private readonly List<GameObject> _galleryRows = new List<GameObject>();

        private PokemonAssetCacheService _assets;
        private AudioManager _audio;
        private bool _isBuilt;

        public void Initialize(Transform canvasParent, PokemonAssetCacheService assets, AudioManager audio)
        {
            _assets = assets;
            _audio = audio;
            if (!_isBuilt) BuildUi(canvasParent);
            _toastRt.gameObject.SetActive(false);
            _galleryModal.SetActive(false);
        }

        private void BuildUi(Transform canvasParent)
        {
            _isBuilt = true;

            // Toast Banner (Top Center)
            var toast = UiFactory.CreatePanel("AchievementToast", canvasParent, Palette.PanelElevated, false);
            toast.anchorMin = new Vector2(0.28f, 0.85f);
            toast.anchorMax = new Vector2(0.72f, 0.98f);
            toast.offsetMin = Vector2.zero;
            toast.offsetMax = Vector2.zero;
            UiFactory.AddInkBorder(toast.gameObject, Palette.ShinyGold, 3f);
            _toastRt = toast;

            var icoGo = new GameObject("MedalIcon", typeof(RectTransform), typeof(Image));
            icoGo.transform.SetParent(toast, false);
            var irt = icoGo.GetComponent<RectTransform>();
            irt.anchorMin = new Vector2(0.03f, 0.12f);
            irt.anchorMax = new Vector2(0.16f, 0.88f);
            irt.offsetMin = Vector2.zero;
            irt.offsetMax = Vector2.zero;
            var img = icoGo.GetComponent<Image>();
            img.sprite = _assets.LoadIconSprite("icon_achievement");
            img.preserveAspect = true;

            _toastTitle = UiFactory.CreateAdaptiveText("ToastTitle", toast, "INSIGNIA DESBLOQUEADA", 16f, 22f, Palette.ShinyGold, TextAlignmentOptions.MidlineLeft, FontStyles.Bold);
            _toastTitle.rectTransform.anchorMin = new Vector2(0.18f, 0.50f);
            _toastTitle.rectTransform.anchorMax = new Vector2(0.96f, 0.92f);
            _toastTitle.rectTransform.offsetMin = Vector2.zero;
            _toastTitle.rectTransform.offsetMax = Vector2.zero;

            _toastDesc = UiFactory.CreateAdaptiveText("ToastDesc", toast, "", 14f, 19f, Palette.BoneText, TextAlignmentOptions.MidlineLeft);
            _toastDesc.rectTransform.anchorMin = new Vector2(0.18f, 0.08f);
            _toastDesc.rectTransform.anchorMax = new Vector2(0.96f, 0.52f);
            _toastDesc.rectTransform.offsetMin = Vector2.zero;
            _toastDesc.rectTransform.offsetMax = Vector2.zero;

            // Gallery Modal
            var modal = UiFactory.CreatePanel("AchievementsGallery", canvasParent, Palette.ScrimDark, true);
            _galleryModal = modal.gameObject;
            var card = UiFactory.CreatePanel("GalleryCard", modal, Palette.ObsidianBg, true);
            card.anchorMin = new Vector2(0.10f, 0.08f);
            card.anchorMax = new Vector2(0.90f, 0.92f);
            card.offsetMin = Vector2.zero;
            card.offsetMax = Vector2.zero;
            UiFactory.AddInkBorder(card.gameObject, Palette.InfoCyan, 4f);

            var header = UiFactory.CreateAdaptiveText("Title", card, "INSIGNIAS Y LOGROS", 24f, 34f, Palette.ShinyGold, TextAlignmentOptions.MidlineLeft, FontStyles.Bold);
            header.rectTransform.anchorMin = new Vector2(0.04f, 0.87f);
            header.rectTransform.anchorMax = new Vector2(0.74f, 0.97f);
            header.rectTransform.offsetMin = Vector2.zero;
            header.rectTransform.offsetMax = Vector2.zero;

            var (closeBtn, _, _) = UiFactory.CreateTouchButton("CloseGallery", card, "CERRAR", Palette.CrimsonAccent, Palette.TarnishedGold, null, 18f, 24f);
            closeBtn.GetComponent<RectTransform>().anchorMin = new Vector2(0.76f, 0.87f);
            closeBtn.GetComponent<RectTransform>().anchorMax = new Vector2(0.96f, 0.97f);
            closeBtn.GetComponent<RectTransform>().offsetMin = Vector2.zero;
            closeBtn.GetComponent<RectTransform>().offsetMax = Vector2.zero;
            closeBtn.onClick.AddListener(() => _galleryModal.SetActive(false));

            var scrollGo = new GameObject("Scroll", typeof(RectTransform), typeof(ScrollRect), typeof(Image));
            scrollGo.transform.SetParent(card, false);
            var scrt = scrollGo.GetComponent<RectTransform>();
            scrt.anchorMin = new Vector2(0.03f, 0.04f);
            scrt.anchorMax = new Vector2(0.97f, 0.84f);
            scrt.offsetMin = Vector2.zero;
            scrt.offsetMax = Vector2.zero;
            scrollGo.GetComponent<Image>().color = Palette.PanelSlate;

            var vp = new GameObject("Viewport", typeof(RectTransform), typeof(RectMask2D));
            vp.transform.SetParent(scrollGo.transform, false);
            var vprt = vp.GetComponent<RectTransform>();
            vprt.anchorMin = Vector2.zero;
            vprt.anchorMax = Vector2.one;
            vprt.offsetMin = Vector2.zero;
            vprt.offsetMax = Vector2.zero;

            var content = new GameObject("Content", typeof(RectTransform), typeof(GridLayoutGroup), typeof(ContentSizeFitter));
            content.transform.SetParent(vp.transform, false);
            var crt = content.GetComponent<RectTransform>();
            crt.anchorMin = new Vector2(0f, 1f);
            crt.anchorMax = new Vector2(1f, 1f);
            crt.pivot = new Vector2(0.5f, 1f);
            crt.offsetMin = Vector2.zero;
            crt.offsetMax = Vector2.zero;
            var grid = content.GetComponent<GridLayoutGroup>();
            grid.cellSize = new Vector2(680f, 106f);
            grid.spacing = new Vector2(14f, 12f);
            grid.padding = new RectOffset(14, 14, 14, 14);
            var csf = content.GetComponent<ContentSizeFitter>();
            csf.verticalFit = ContentSizeFitter.FitMode.PreferredSize;

            var sr = scrollGo.GetComponent<ScrollRect>();
            sr.viewport = vprt;
            sr.content = crt;
            sr.horizontal = false;
            _galleryContent = content.transform;
        }

        public void ShowToast(string achievementId)
        {
            var meta = AchievementCatalog.Get(achievementId);
            if (meta == null) return;
            _toastTitle.text = $"LOGRO: {meta.Title}";
            _toastDesc.text = meta.Description;
            _toastRt.gameObject.SetActive(true);
            _audio?.PlaySfx("sfx_achievement");
            if (gameObject.activeInHierarchy)
            {
                StopAllCoroutines();
                StartCoroutine(ToastAnimRoutine());
            }
        }

        private IEnumerator ToastAnimRoutine()
        {
            yield return Ease.Tween(0.25f, u => _toastRt.localScale = new Vector3(u, u, 1f), Ease.OutBack, true);
            yield return new WaitForSecondsRealtime(2.4f);
            yield return Ease.Tween(0.20f, u => _toastRt.localScale = new Vector3(1f - u, 1f - u, 1f), Ease.OutCubic, true);
            _toastRt.gameObject.SetActive(false);
        }

        public void OpenGallery(MetaProgressionData meta)
        {
            foreach (var g in _galleryRows) Destroy(g);
            _galleryRows.Clear();

            var unlockedSet = meta != null ? new HashSet<string>(meta.UnlockedAchievementIds) : new HashSet<string>();
            foreach (var a in AchievementCatalog.All)
            {
                bool unlocked = unlockedSet.Contains(a.Id);
                var row = UiFactory.CreatePanel($"Ach_{a.Id}", _galleryContent,
                    unlocked ? Palette.PanelElevated : Palette.ObsidianBg, false);
                UiFactory.AddInkBorder(row.gameObject, unlocked ? Palette.ShinyGold : Palette.AshMutedText, 2f);

                var ico = new GameObject("Icon", typeof(RectTransform), typeof(Image));
                ico.transform.SetParent(row, false);
                var irt = ico.GetComponent<RectTransform>();
                irt.anchorMin = new Vector2(0.02f, 0.14f);
                irt.anchorMax = new Vector2(0.14f, 0.86f);
                irt.offsetMin = Vector2.zero;
                irt.offsetMax = Vector2.zero;
                var img = ico.GetComponent<Image>();
                img.sprite = _assets.LoadIconSprite("icon_achievement");
                img.color = unlocked ? Color.white : new Color(0.4f, 0.4f, 0.45f, 0.5f);
                img.preserveAspect = true;

                var t = UiFactory.CreateAdaptiveText("Txt", row,
                    $"{a.Title} {(unlocked ? "[DESBLOQUEADO]" : "[BLOQUEADO]")}\n<size=78%>{a.Description}</size>",
                    15f, 21f, unlocked ? Palette.BoneText : Palette.AshMutedText, TextAlignmentOptions.MidlineLeft);
                t.rectTransform.anchorMin = new Vector2(0.16f, 0.08f);
                t.rectTransform.anchorMax = new Vector2(0.97f, 0.92f);
                t.rectTransform.offsetMin = Vector2.zero;
                t.rectTransform.offsetMax = Vector2.zero;

                _galleryRows.Add(row.gameObject);
            }
            _galleryModal.SetActive(true);
        }
    }
}
