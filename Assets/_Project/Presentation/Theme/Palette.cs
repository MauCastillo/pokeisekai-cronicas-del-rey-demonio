using PokeIsekai.Domain.Models;
using UnityEngine;

namespace PokeIsekai.Presentation.Theme
{
    /// <summary>
    /// Art Bible (single source of truth):
    /// "Dark Isekai Diorama & Gothic Comic-Noir: stylized low-poly 3D worlds bathed in biome-tinted
    /// atmospheric fog, paired with heavy-ink halftone comic speech panels and obsidian-crimson Pokedex cards."
    /// </summary>
    public static class Palette
    {
        public static Color Hex(string hex, float alpha = 1f)
        {
            if (ColorUtility.TryParseHtmlString(hex, out Color c))
            {
                c.a = alpha;
                return c;
            }
            return new Color(0.1f, 0.1f, 0.14f, alpha);
        }

        // Core UI & Ink Noir
        public static readonly Color ObsidianBg = Hex("#0B0D14");
        public static readonly Color PanelSlate = Hex("#151926");
        public static readonly Color PanelElevated = Hex("#1F2638");
        public static readonly Color InkBlack = Hex("#06070B");
        public static readonly Color ScrimDark = Hex("#06070B", 0.82f);

        // Accents & Typography
        public static readonly Color CrimsonAccent = Hex("#D92B4B");
        public static readonly Color CrimsonGlow = Hex("#FF4A6E");
        public static readonly Color TarnishedGold = Hex("#E6B34B");
        public static readonly Color ShinyGold = Hex("#FFD859");
        public static readonly Color BoneText = Hex("#F2ECE1");
        public static readonly Color AshMutedText = Hex("#9AA3B5");
        public static readonly Color PhobiaViolet = Hex("#9B30FF");
        public static readonly Color HealEmerald = Hex("#4ADE80");
        public static readonly Color InfoCyan = Hex("#38BDF8");
        public static readonly Color SeductionRose = Hex("#F472B6");

        // Ambient Lighting Gradient
        public static readonly Color AmbientSky = Hex("#24314A");
        public static readonly Color AmbientEquator = Hex("#1C1A26");
        public static readonly Color AmbientGround = Hex("#120D10");

        public static (Color ground, Color prop, Color fog, Color keyLight, Color waterOrAccent) GetRealmColors(RealmId realm)
        {
            return realm switch
            {
                RealmId.HiddenDepths => (Hex("#102A42"), Hex("#1E5F74"), Hex("#0B1F33"), Hex("#B8E3FF"), Hex("#1D7FA8")),
                RealmId.WitheredForest => (Hex("#242B1E"), Hex("#4A3B32"), Hex("#1E1924"), Hex("#E8C99B"), Hex("#6A8042")),
                RealmId.SilentFrost => (Hex("#2B3D4F"), Hex("#8FB8D6"), Hex("#1B2838"), Hex("#D6EEFF"), Hex("#67E8F9")),
                RealmId.ObsidianCitadel => (Hex("#1A1418"), Hex("#362026"), Hex("#241114"), Hex("#FFB085"), Hex("#FF4D1A")),
                _ => (Hex("#102A42"), Hex("#1E5F74"), Hex("#0B1F33"), Hex("#B8E3FF"), Hex("#1D7FA8"))
            };
        }

        public static Color GetElementColor(ElementType type)
        {
            return type switch
            {
                ElementType.Normal => Hex("#A8A77A"),
                ElementType.Fire => Hex("#EE8130"),
                ElementType.Water => Hex("#6390F0"),
                ElementType.Grass => Hex("#7AC74C"),
                ElementType.Electric => Hex("#F7D02C"),
                ElementType.Ice => Hex("#96D9D6"),
                ElementType.Fighting => Hex("#C22E28"),
                ElementType.Poison => Hex("#A33EA1"),
                ElementType.Ground => Hex("#E2BF65"),
                ElementType.Flying => Hex("#A98FF3"),
                ElementType.Psychic => Hex("#F95587"),
                ElementType.Bug => Hex("#A6B91A"),
                ElementType.Rock => Hex("#B6A136"),
                ElementType.Ghost => Hex("#735797"),
                ElementType.Dragon => Hex("#6F35FC"),
                ElementType.Dark => Hex("#4B3B54"),
                ElementType.Steel => Hex("#B7B7CE"),
                ElementType.Fairy => Hex("#D685AD"),
                _ => AshMutedText
            };
        }

        private static Material _templateLitMat;

        public static Material CreateUrpLitMaterial(Color baseColor, float smoothness = 0.25f, float metallic = 0.05f, Color? emission = null)
        {
            if (_templateLitMat == null)
            {
                _templateLitMat = Resources.Load<Material>("Materials/PokemonUrpLitTemplate");
            }

            Material mat = _templateLitMat != null
                ? new Material(_templateLitMat)
                : new Material(Shader.Find("Universal Render Pipeline/Lit"));

            mat.SetColor("_BaseColor", baseColor);
            mat.SetFloat("_Smoothness", smoothness);
            mat.SetFloat("_Metallic", metallic);
            if (emission.HasValue)
            {
                mat.EnableKeyword("_EMISSION");
                mat.SetColor("_EmissionColor", emission.Value);
            }
            else
            {
                mat.SetColor("_EmissionColor", InkBlack);
            }
            return mat;
        }
    }
}
