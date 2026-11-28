using System.Collections.Generic;
using PokeIsekai.Domain.Models;

namespace PokeIsekai.Presentation.Core
{
    public sealed class AchievementMeta
    {
        public string Id;
        public string Title;
        public string Description;
    }

    public static class AchievementCatalog
    {
        public static readonly List<AchievementMeta> All = new List<AchievementMeta>
        {
            new AchievementMeta { Id = "silver_tongue", Title = "Lengua de Plata", Description = "Recluta a un Pokémon mediante Persuasión." },
            new AchievementMeta { Id = "master_deceiver", Title = "Maestro del Engaño", Description = "Recluta a un Pokémon mediante Engaño." },
            new AchievementMeta { Id = "iron_terror", Title = "Terror de Hierro", Description = "Somete a un Pokémon mediante Intimidación." },
            new AchievementMeta { Id = "luck_1_percent", Title = "Suerte de 1%", Description = "Obtén la reliquia +5 (1% de probabilidad)." },
            new AchievementMeta { Id = "overcome_fear", Title = "Superando el Miedo", Description = "Vence en combate a un Pokémon de tu Fobia." },
            new AchievementMeta { Id = "awakened_evo", Title = "Evolución Despertada", Description = "Alcanza 100 XP y evoluciona a un aliado." },
            new AchievementMeta { Id = "demon_scourge", Title = "Azote del Rey Demonio", Description = "Derrota al Rey Demonio y desbloquea el Códice." },
            new AchievementMeta { Id = "dangerous_heart", Title = "Corazón Peligroso", Description = "Recluta a un Pokémon con enamoramiento obsesivo." },
            new AchievementMeta { Id = "shiny_hunter", Title = "Cazador Brillante", Description = "Recluta a una variante Shiny (15%)." },
            new AchievementMeta { Id = "forbidden_chronicler", Title = "Cronista Prohibido", Description = "Lee los secretos del Libro de Crónicas Prohibidas." }
        };

        public static AchievementMeta Get(string id) => All.Find(a => a.Id == id);
    }
}
