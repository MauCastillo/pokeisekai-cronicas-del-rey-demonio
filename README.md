# PokeIsekai: Crónicas del Rey Demonio

**RPG Narrativo Dark Isekai Roguelite 3D Mobile-First (Landscape)** construido en **Unity 6 (`6000.6.10f1`) URP** con **Clean Architecture**.

- **Portal Web & Descarga:** https://maucastillo.github.io/pokeisekai-cronicas-del-rey-demonio/
- **Último Release Android (`.apk`):** https://github.com/MauCastillo/pokeisekai-cronicas-del-rey-demonio/releases/tag/v1.0.0
- **Especificación Completa:** [`PROMPT.md`](./PROMPT.md)

---

## Características Principales

- **4 Reinos Nombrados en Diorama 3D:** *Reino Escondido en las Profundidades*, *Bosque de los Susurros Marchitos*, *Páramo de Escarcha Silenciosa* y *Ciudadela de Ceniza y Obsidiana*.
- **Catálogo Offline de 280 Pokémon (3D + 2D):** 560 modelos `.glb` (Regular + Shiny) transcodificados offline a glTF 2.0 puro y convertidos a `Universal Render Pipeline/Lit`, junto con 560 retratos 2D HD para tarjetas estilo *Pokédex Grid*.
- **10 Reyes Demonio Legendarios:** Al menos 5 Hembra (*Yandere*), 2 Macho (tiranos crueles sin afecto materno) y 3 Sin Género (sociópatas fríos), que reescriben 120 carteles-epitafio (`<= 256` caracteres) y las Crónicas Prohibidas.
- **Novela Visual Cómic & Dado d20 3D:** 840+ secuencias narrativas oscuras (`>= 3` por especie), 8 categorías de diálogo del jugador (`>= 10` variantes), tiradas d20 en 3D (Persuasión, Engaño, Intimidación y Huida) y reliquias exclusivas `+1` (15%), `+2` (5%) y `+5` (1%).
- **Combate Baldur's Gate + Fobias:** 3 Fobias (`Darkness`, `Insects`, `Death`, `+10%` de daño), varianza `10% Fallo / 20% Roce 0.45× / 60% Impacto / 10% Crítico 1.45×`, partículas elementales y evolución a `100 XP` (`+35` victoria / `+15` derrota).

## Capturas en PlayMode

| Overworld 3D | Novela Visual Cómic |
| :---: | :---: |
| ![Overworld 3D](./docs/assets/screenshots/01_overworld_3d.png) | ![Novela Visual](./docs/assets/screenshots/02_visual_novel_comic.png) |
| **Dado d20 3D** | **Combate 3D URP Lit** |
| ![Dado d20](./docs/assets/screenshots/03_dice_3d_d20.png) | ![Combate 3D](./docs/assets/screenshots/04_combat_3d_battle.png) |

## Clean Architecture (`Assets/_Project/`)

- `Assets/_Project/Domain/` (`PokeIsekai.Domain.asmdef`, `noEngineReferences: true`): Entidades puras C#, tabla elemental, reglas de fobia, motor d20, loot, progresión XP/evolución, simulador Monte Carlo, checkpoints y validación de catálogo.
- `Assets/_Project/Data/` (`PokeIsekai.Data.asmdef`): `EmbeddedGameDatabase`, `PokemonAssetCacheService` (Desktop/Android/WebGL) y `SaveRepository`.
- `Assets/_Project/Presentation/` (`PokeIsekai.Presentation.asmdef`): UI responsive en Horizontal (`LandscapeLeft`/`LandscapeRight` + `Screen.safeArea` + TextMeshPro adaptativo), Overworld 3D, Dado d20 3D, Novela Visual Cómic, Combate 3D con partículas URP y `AudioManager` con `AudioMixer`.
- `Assets/_Project/Tests/`:
  - **EditMode:** `14 / 14` pruebas pasadas (0 fallos, 0 omitidos).
  - **PlayMode:** `3 / 3` pruebas pasadas (0 fallos, 0 omitidos).
  - **Monte Carlo (2,000 iteraciones/reino):** Reino 1 = `0.576`, Reino 2 = `1.610` (&ge;1.5), Reino 3 = `2.038` (~2.0), Reino 4 = `2.337` (~2.33).

## Compilación y Pruebas vía CLI

```bash
unity command test run --project-path "." -- --mode editmode
unity command test run --project-path "." -- --mode playmode
unity build "." --target Android --execute-method PokeIsekai.Editor.Build.GameBuilder.BuildAndroidRelease --output Builds/Android/PokeIsekai-Release.apk
```

> **Nota sobre GitHub Actions CI/CD:** La plantilla completa de CI/CD está versionada en [`ci/workflows/unity-ci-cd.yml`](./ci/workflows/unity-ci-cd.yml). Para activarla bajo `.github/workflows/unity-ci-cd.yml`, habilita el alcance `workflow` en tu token (`gh auth refresh -h github.com -s workflow`) y configura `UNITY_LICENSE` en Secrets del repositorio.

---

## Sobre Mí / Autor

- **Mao Castillo** — Creador de contenido sobre desarrollo de software e inteligencia artificial
- **YouTube:** https://www.youtube.com/@MaoCastilloIA (`@MaoCastilloIA`)
- **TikTok:** https://www.tiktok.com/@mabrydev (`@mabrydev`)
