import fs from 'fs';
import path from 'path';
import sharp from 'sharp';

const PROJECT_ROOT = path.resolve('../..');
const ICONS_DIR = path.join(PROJECT_ROOT, 'Assets/Resources/Sprites/Icons');
const COMIC_DIR = path.join(PROJECT_ROOT, 'Assets/Resources/Sprites/Comic');
fs.mkdirSync(ICONS_DIR, { recursive: true });
fs.mkdirSync(COMIC_DIR, { recursive: true });

async function svgToPng(svg, outPath, w = 128, h = 128) {
  await sharp(Buffer.from(svg)).resize(w, h).png({ compressionLevel: 9 }).toFile(outPath);
}

// 1. 18 Elemental Type Icons
const TYPE_COLORS = {
  Normal: ['#A8A77A', '●'],
  Fire: ['#EE8130', '▲'],
  Water: ['#6390F0', '◆'],
  Grass: ['#7AC74C', '✦'],
  Electric: ['#F7D02C', '⚡'],
  Ice: ['#96D9D6', '❄'],
  Fighting: ['#C22E28', '✚'],
  Poison: ['#A33EA1', '☠'],
  Ground: ['#E2BF65', '■'],
  Flying: ['#A98FF3', '➤'],
  Psychic: ['#F95587', '◎'],
  Bug: ['#A6B91A', '❖'],
  Rock: ['#B6A136', '⬟'],
  Ghost: ['#735797', '☾'],
  Dragon: ['#6F35FC', '★'],
  Dark: ['#4B3B54', '☽'],
  Steel: ['#B7B7CE', '⬢'],
  Fairy: ['#D685AD', '✧']
};

for (const [type, [hex]] of Object.entries(TYPE_COLORS)) {
  const glyphMap = {
    Normal: '<circle cx="64" cy="64" r="24" fill="#F2ECE1"/>',
    Fire: '<path d="M64 20 C82 46 92 60 88 82 C85 98 72 106 64 106 C52 106 38 96 40 76 C42 58 56 44 64 20 Z" fill="#FFF2DC"/>',
    Water: '<path d="M64 22 C82 52 92 70 92 84 C92 98 80 108 64 108 C48 108 36 98 36 84 C36 70 46 52 64 22 Z" fill="#E8F6FF"/>',
    Grass: '<path d="M32 94 C34 52 62 28 96 30 C94 68 70 94 32 94 Z M38 90 L78 50" stroke="#0B1D0F" stroke-width="5" fill="#E9FFE0"/>',
    Electric: '<polygon points="72,18 38,68 62,68 52,110 92,58 66,58" fill="#181205"/>',
    Ice: '<path d="M64 18 L64 110 M24 41 L104 87 M104 41 L24 87" stroke="#F0FCFF" stroke-width="9" stroke-linecap="round"/><circle cx="64" cy="64" r="10" fill="#F0FCFF"/>',
    Fighting: '<rect x="34" y="42" width="60" height="44" rx="14" fill="#FFF2DC"/><rect x="44" y="28" width="40" height="20" rx="8" fill="#FFF2DC"/>',
    Poison: '<circle cx="64" cy="54" r="24" fill="#F4DCFF"/><circle cx="54" cy="52" r="5" fill="#2A0B30"/><circle cx="74" cy="52" r="5" fill="#2A0B30"/><rect x="52" y="76" width="24" height="16" rx="4" fill="#F4DCFF"/>',
    Ground: '<polygon points="20,94 50,38 78,66 108,94" fill="#2B1E0E"/><polygon points="56,94 78,52 104,94" fill="#FFF2DC" opacity="0.85"/>',
    Flying: '<path d="M22 76 C44 36 88 26 106 34 C90 54 90 74 102 88 C74 86 50 96 22 76 Z" fill="#F2ECE1"/>',
    Psychic: '<circle cx="64" cy="64" r="28" fill="none" stroke="#FFF2DC" stroke-width="7"/><circle cx="64" cy="64" r="11" fill="#FFF2DC"/>',
    Bug: '<ellipse cx="64" cy="68" rx="22" ry="28" fill="#182008"/><circle cx="64" cy="36" r="12" fill="#182008"/><path d="M40 50 L22 38 M88 50 L106 38 M38 72 L20 76 M90 72 L108 76" stroke="#182008" stroke-width="6" stroke-linecap="round"/>',
    Rock: '<polygon points="64,20 98,42 104,84 64,108 24,84 30,42" fill="#261F0D" stroke="#FFF2DC" stroke-width="4"/>',
    Ghost: '<path d="M36 96 L36 58 C36 36 92 36 92 58 L92 96 L78 86 L64 98 L50 86 Z" fill="#F2ECE1"/><circle cx="54" cy="56" r="5" fill="#190E2B"/><circle cx="74" cy="56" r="5" fill="#190E2B"/>',
    Dragon: '<path d="M28 84 L48 28 L66 56 L98 28 L88 86 L64 102 Z" fill="#F2ECE1"/>',
    Dark: '<path d="M78 24 C48 24 28 46 28 66 C28 92 50 106 78 104 C56 96 52 78 52 64 C52 46 60 32 78 24 Z" fill="#F2ECE1"/>',
    Steel: '<polygon points="64,20 102,42 102,86 64,108 26,86 26,42" fill="#222634" stroke="#F2ECE1" stroke-width="5"/><circle cx="64" cy="64" r="12" fill="#F2ECE1"/>',
    Fairy: '<polygon points="64,16 74,50 108,64 74,78 64,112 54,78 20,64 54,50" fill="#FFF4FA"/>'
  };
  const svg = `<svg xmlns="http://www.w3.org/2000/svg" width="128" height="128" viewBox="0 0 128 128">
    <circle cx="64" cy="64" r="58" fill="${hex}" stroke="#06070B" stroke-width="7"/>
    <circle cx="64" cy="64" r="50" fill="none" stroke="rgba(255,255,255,0.28)" stroke-width="3"/>
    ${glyphMap[type]}
  </svg>`;
  await svgToPng(svg, path.join(ICONS_DIR, `type_${type.toLowerCase()}.png`));
}

// 2. Phobia Icons (3)
await svgToPng(`<svg xmlns="http://www.w3.org/2000/svg" width="128" height="128" viewBox="0 0 128 128">
  <rect x="6" y="6" width="116" height="116" rx="24" fill="#171024" stroke="#9B30FF" stroke-width="6"/>
  <path d="M22 64 Q64 26 106 64 Q64 102 22 64 Z" fill="#0B0D14" stroke="#E2B8FF" stroke-width="5"/>
  <circle cx="64" cy="64" r="16" fill="#9B30FF"/><ellipse cx="64" cy="64" rx="5" ry="13" fill="#06070B"/>
</svg>`, path.join(ICONS_DIR, 'phobia_darkness.png'));

await svgToPng(`<svg xmlns="http://www.w3.org/2000/svg" width="128" height="128" viewBox="0 0 128 128">
  <rect x="6" y="6" width="116" height="116" rx="24" fill="#1A2210" stroke="#A6B91A" stroke-width="6"/>
  <ellipse cx="64" cy="70" rx="22" ry="30" fill="#A6B91A" stroke="#06070B" stroke-width="5"/>
  <circle cx="64" cy="36" r="13" fill="#D4E838" stroke="#06070B" stroke-width="5"/>
  <path d="M40 50 L18 36 M88 50 L110 36 M36 72 L16 74 M92 72 L112 74 M42 92 L22 106 M86 92 L106 106" stroke="#D4E838" stroke-width="6" stroke-linecap="round"/>
</svg>`, path.join(ICONS_DIR, 'phobia_insects.png'));

await svgToPng(`<svg xmlns="http://www.w3.org/2000/svg" width="128" height="128" viewBox="0 0 128 128">
  <rect x="6" y="6" width="116" height="116" rx="24" fill="#220D14" stroke="#D92B4B" stroke-width="6"/>
  <path d="M36 56 C36 30 92 30 92 56 C92 74 82 82 82 96 L46 96 C46 82 36 74 36 56 Z" fill="#F2ECE1" stroke="#06070B" stroke-width="5"/>
  <circle cx="52" cy="58" r="8" fill="#06070B"/><circle cx="76" cy="58" r="8" fill="#06070B"/><polygon points="64,68 58,78 70,78" fill="#D92B4B"/>
  <path d="M54 96 L54 86 M64 96 L64 86 M74 96 L74 86" stroke="#06070B" stroke-width="4"/>
</svg>`, path.join(ICONS_DIR, 'phobia_death.png'));

// 3. Gender & Shiny Icons
await svgToPng(`<svg xmlns="http://www.w3.org/2000/svg" width="128" height="128" viewBox="0 0 128 128">
  <circle cx="64" cy="64" r="56" fill="#183254" stroke="#5CA8FF" stroke-width="6"/>
  <circle cx="56" cy="72" r="22" fill="none" stroke="#8AC4FF" stroke-width="9"/>
  <path d="M72 56 L96 32 M74 32 L96 32 L96 54" fill="none" stroke="#8AC4FF" stroke-width="9" stroke-linecap="round" stroke-linejoin="round"/>
</svg>`, path.join(ICONS_DIR, 'gender_male.png'));

await svgToPng(`<svg xmlns="http://www.w3.org/2000/svg" width="128" height="128" viewBox="0 0 128 128">
  <circle cx="64" cy="64" r="56" fill="#4A1734" stroke="#FF75B5" stroke-width="6"/>
  <circle cx="64" cy="48" r="22" fill="none" stroke="#FFA3CE" stroke-width="9"/>
  <path d="M64 70 L64 104 M48 88 L80 88" fill="none" stroke="#FFA3CE" stroke-width="9" stroke-linecap="round"/>
</svg>`, path.join(ICONS_DIR, 'gender_female.png'));

await svgToPng(`<svg xmlns="http://www.w3.org/2000/svg" width="128" height="128" viewBox="0 0 128 128">
  <circle cx="64" cy="64" r="56" fill="#2A2E3D" stroke="#9AA3B5" stroke-width="6"/>
  <circle cx="64" cy="64" r="20" fill="none" stroke="#D5DCE8" stroke-width="8"/>
  <line x1="36" y1="92" x2="92" y2="36" stroke="#D5DCE8" stroke-width="8" stroke-linecap="round"/>
</svg>`, path.join(ICONS_DIR, 'gender_genderless.png'));

await svgToPng(`<svg xmlns="http://www.w3.org/2000/svg" width="128" height="128" viewBox="0 0 128 128">
  <polygon points="64,10 77,48 116,64 77,80 64,118 51,80 12,64 51,48" fill="#FFD859" stroke="#06070B" stroke-width="5"/>
  <polygon points="98,18 102,28 112,32 102,36 98,46 94,36 84,32 94,28" fill="#FFF7D6"/>
</svg>`, path.join(ICONS_DIR, 'icon_shiny.png'));

// 4. 4 Social / Combat Actions
await svgToPng(`<svg xmlns="http://www.w3.org/2000/svg" width="128" height="128" viewBox="0 0 128 128">
  <circle cx="64" cy="64" r="56" fill="#1C332B" stroke="#4ADE80" stroke-width="6"/>
  <path d="M34 40 L94 40 Q102 40 102 48 L102 74 Q102 82 94 82 L60 82 L42 98 L46 82 L34 82 Q26 82 26 74 L26 48 Q26 40 34 40 Z" fill="#86EFAC"/>
</svg>`, path.join(ICONS_DIR, 'action_persuasion.png'));

await svgToPng(`<svg xmlns="http://www.w3.org/2000/svg" width="128" height="128" viewBox="0 0 128 128">
  <circle cx="64" cy="64" r="56" fill="#2A1D3D" stroke="#C084FC" stroke-width="6"/>
  <path d="M32 38 Q64 28 96 38 L92 74 Q64 98 36 74 Z" fill="#E9D5FF"/>
  <ellipse cx="49" cy="58" rx="8" ry="5" fill="#1F1233"/><ellipse cx="79" cy="58" rx="8" ry="5" fill="#1F1233"/>
  <path d="M48 74 Q64 84 80 74" fill="none" stroke="#1F1233" stroke-width="5" stroke-linecap="round"/>
</svg>`, path.join(ICONS_DIR, 'action_deception.png'));

await svgToPng(`<svg xmlns="http://www.w3.org/2000/svg" width="128" height="128" viewBox="0 0 128 128">
  <circle cx="64" cy="64" r="56" fill="#3D161E" stroke="#F87171" stroke-width="6"/>
  <polygon points="64,18 96,42 84,84 64,108 44,84 32,42" fill="#FCA5A5"/>
  <polygon points="44,54 58,64 46,68" fill="#2A090F"/><polygon points="84,54 70,64 82,68" fill="#2A090F"/>
</svg>`, path.join(ICONS_DIR, 'action_intimidation.png'));

await svgToPng(`<svg xmlns="http://www.w3.org/2000/svg" width="128" height="128" viewBox="0 0 128 128">
  <circle cx="64" cy="64" r="56" fill="#3B1A0D" stroke="#FB923C" stroke-width="6"/>
  <path d="M34 94 L88 30 L96 38 L42 102 Z" fill="#F2ECE1"/><path d="M94 94 L40 30 L32 38 L86 102 Z" fill="#FDBA74"/>
</svg>`, path.join(ICONS_DIR, 'action_fight.png'));

// 5. Distinct d20 Bonus Relics (+1 Bronze Rune, +2 Silver Seal, +5 Crimson-Gold Relic)
await svgToPng(`<svg xmlns="http://www.w3.org/2000/svg" width="128" height="128" viewBox="0 0 128 128">
  <polygon points="64,10 106,36 106,92 64,118 22,92 22,36" fill="#6E4427" stroke="#E2A472" stroke-width="6"/>
  <polygon points="64,22 94,42 94,86 64,106 34,86 34,42" fill="#3E2514"/>
  <text x="64" y="79" text-anchor="middle" font-family="Arial Black, sans-serif" font-size="42" font-weight="900" fill="#F4C79B">+1</text>
</svg>`, path.join(ICONS_DIR, 'bonus_1_bronze_rune.png'));

await svgToPng(`<svg xmlns="http://www.w3.org/2000/svg" width="128" height="128" viewBox="0 0 128 128">
  <circle cx="64" cy="64" r="54" fill="#354457" stroke="#D8E6F5" stroke-width="7"/>
  <polygon points="64,16 104,40 104,88 64,112 24,88 24,40" fill="none" stroke="#9FC5EB" stroke-width="4"/>
  <text x="64" y="79" text-anchor="middle" font-family="Arial Black, sans-serif" font-size="42" font-weight="900" fill="#FFFFFF">+2</text>
</svg>`, path.join(ICONS_DIR, 'bonus_2_silver_seal.png'));

await svgToPng(`<svg xmlns="http://www.w3.org/2000/svg" width="128" height="128" viewBox="0 0 128 128">
  <polygon points="64,6 82,24 108,20 104,46 122,64 104,82 108,108 82,104 64,122 46,104 20,108 24,82 6,64 24,46 20,20 46,24" fill="#7D1429" stroke="#FFD859" stroke-width="5"/>
  <circle cx="64" cy="64" r="36" fill="#2A0912" stroke="#FFD859" stroke-width="4"/>
  <text x="64" y="79" text-anchor="middle" font-family="Arial Black, sans-serif" font-size="42" font-weight="900" fill="#FFD859">+5</text>
</svg>`, path.join(ICONS_DIR, 'bonus_5_crimson_gold_relic.png'));

// 6. HUD & Codex Icons
await svgToPng(`<svg xmlns="http://www.w3.org/2000/svg" width="128" height="128" viewBox="0 0 128 128">
  <circle cx="64" cy="64" r="56" fill="#2B0912" stroke="#D92B4B" stroke-width="7"/>
  <path d="M36 58 C36 30 92 30 92 58 L84 88 L44 88 Z" fill="#F2ECE1"/>
  <polygon points="44,34 32,16 54,28" fill="#D92B4B"/><polygon points="84,34 96,16 74,28" fill="#D92B4B"/>
  <circle cx="52" cy="58" r="8" fill="#06070B"/><circle cx="76" cy="58" r="8" fill="#06070B"/>
</svg>`, path.join(ICONS_DIR, 'icon_demon_skull.png'));

await svgToPng(`<svg xmlns="http://www.w3.org/2000/svg" width="128" height="128" viewBox="0 0 128 128">
  <rect x="28" y="18" width="10" height="92" rx="4" fill="#E6B34B"/>
  <polygon points="38,22 104,38 38,62" fill="#D92B4B" stroke="#06070B" stroke-width="4"/>
</svg>`, path.join(ICONS_DIR, 'icon_flag.png'));

await svgToPng(`<svg xmlns="http://www.w3.org/2000/svg" width="128" height="128" viewBox="0 0 128 128">
  <rect x="58" y="64" width="12" height="46" fill="#6E4E37"/>
  <rect x="20" y="22" width="88" height="48" rx="6" fill="#3B2C22" stroke="#E6B34B" stroke-width="5"/>
  <line x1="34" y1="38" x2="94" y2="38" stroke="#F2ECE1" stroke-width="5"/>
  <line x1="34" y1="52" x2="78" y2="52" stroke="#9AA3B5" stroke-width="5"/>
</svg>`, path.join(ICONS_DIR, 'icon_signpost.png'));

await svgToPng(`<svg xmlns="http://www.w3.org/2000/svg" width="128" height="128" viewBox="0 0 128 128">
  <rect x="24" y="18" width="80" height="92" rx="8" fill="#2A1D28" stroke="#6E667A" stroke-width="6"/>
  <path d="M52 54 L52 44 C52 34 76 34 76 44 L76 54" fill="none" stroke="#9AA3B5" stroke-width="6"/>
  <rect x="44" y="54" width="40" height="32" rx="6" fill="#9AA3B5"/>
</svg>`, path.join(ICONS_DIR, 'icon_book_locked.png'));

await svgToPng(`<svg xmlns="http://www.w3.org/2000/svg" width="128" height="128" viewBox="0 0 128 128">
  <path d="M18 32 Q42 22 64 34 Q86 22 110 32 L110 98 Q86 88 64 100 Q42 88 18 98 Z" fill="#521226" stroke="#FFD859" stroke-width="6"/>
  <line x1="64" y1="34" x2="64" y2="100" stroke="#FFD859" stroke-width="5"/>
  <polygon points="64,46 70,58 82,62 70,66 64,78 58,66 46,62 58,58" fill="#FFD859"/>
</svg>`, path.join(ICONS_DIR, 'icon_book_open.png'));

await svgToPng(`<svg xmlns="http://www.w3.org/2000/svg" width="128" height="128" viewBox="0 0 128 128">
  <circle cx="64" cy="54" r="36" fill="#3B2A10" stroke="#E6B34B" stroke-width="6"/>
  <polygon points="64,28 72,46 90,48 76,60 80,78 64,68 48,78 52,60 38,48 56,46" fill="#FFD859"/>
  <polygon points="44,86 64,116 84,86" fill="#D92B4B"/>
</svg>`, path.join(ICONS_DIR, 'icon_achievement.png'));

await svgToPng(`<svg xmlns="http://www.w3.org/2000/svg" width="128" height="128" viewBox="0 0 128 128">
  <circle cx="64" cy="64" r="54" fill="#151926" stroke="#9AA3B5" stroke-width="6"/>
  <rect x="44" y="38" width="14" height="52" rx="4" fill="#F2ECE1"/><rect x="70" y="38" width="14" height="52" rx="4" fill="#F2ECE1"/>
</svg>`, path.join(ICONS_DIR, 'icon_pause.png'));

await svgToPng(`<svg xmlns="http://www.w3.org/2000/svg" width="128" height="128" viewBox="0 0 128 128">
  <circle cx="64" cy="64" r="54" fill="#151926" stroke="#E6B34B" stroke-width="6"/>
  <polygon points="32,52 50,52 74,32 74,96 50,76 32,76" fill="#F2ECE1"/>
  <path d="M84 48 Q96 64 84 80 M94 38 Q112 64 94 90" fill="none" stroke="#E6B34B" stroke-width="6" stroke-linecap="round"/>
</svg>`, path.join(ICONS_DIR, 'icon_audio.png'));

// 7. Comic Speech Bubbles & Halftone Panels (512x256)
await svgToPng(`<svg xmlns="http://www.w3.org/2000/svg" width="512" height="256" viewBox="0 0 512 256">
  <defs><pattern id="dots" width="14" height="14" patternUnits="userSpaceOnUse"><circle cx="4" cy="4" r="2" fill="rgba(217,43,75,0.14)"/></pattern></defs>
  <rect x="12" y="12" width="488" height="232" rx="28" fill="#181C2B" stroke="#06070B" stroke-width="10"/>
  <rect x="17" y="17" width="478" height="222" rx="23" fill="url(#dots)" stroke="#F2ECE1" stroke-width="4"/>
</svg>`, path.join(COMIC_DIR, 'bubble_standard.png'), 512, 256);

await svgToPng(`<svg xmlns="http://www.w3.org/2000/svg" width="512" height="256" viewBox="0 0 512 256">
  <polygon points="18,22 70,8 128,26 196,6 256,24 316,6 384,26 442,8 494,22 480,84 504,128 480,172 494,234 442,248 384,230 316,250 256,232 196,250 128,230 70,248 18,234 32,172 8,128 32,84" fill="#2A0B14" stroke="#06070B" stroke-width="9"/>
  <polygon points="28,32 74,18 130,34 196,16 256,32 316,16 382,34 438,18 484,32 472,86 492,128 472,170 484,224 438,238 382,222 316,240 256,224 196,240 130,222 74,238 28,224 40,170 20,128 40,86" fill="none" stroke="#FF4A6E" stroke-width="4"/>
</svg>`, path.join(COMIC_DIR, 'bubble_jagged.png'), 512, 256);

await svgToPng(`<svg xmlns="http://www.w3.org/2000/svg" width="512" height="256" viewBox="0 0 512 256">
  <path d="M36 28 Q96 8 156 26 Q226 10 286 26 Q356 8 416 26 Q478 16 488 64 Q504 128 486 190 Q478 238 416 230 Q356 248 286 230 Q226 246 156 230 Q96 248 36 228 Q10 190 22 128 Q10 64 36 28 Z" fill="#2B122B" stroke="#06070B" stroke-width="9"/>
  <path d="M44 36 Q98 18 156 34 Q226 18 286 34 Q356 18 416 34 Q468 26 478 68 Q492 128 476 186 Q468 228 416 220 Q356 236 286 220 Q226 234 156 220 Q98 236 44 218 Q20 186 32 128 Q20 68 44 36 Z" fill="none" stroke="#F472B6" stroke-width="4"/>
</svg>`, path.join(COMIC_DIR, 'bubble_wavy.png'), 512, 256);

await svgToPng(`<svg xmlns="http://www.w3.org/2000/svg" width="512" height="160" viewBox="0 0 512 160">
  <polygon points="18,10 502,10 492,150 8,150" fill="#0B0D14" stroke="#E6B34B" stroke-width="6"/>
</svg>`, path.join(COMIC_DIR, 'caption_narrator.png'), 512, 160);

console.log('Generated all custom icons and comic UI sprites!');
