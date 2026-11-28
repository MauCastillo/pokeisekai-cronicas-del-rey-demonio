import fs from 'fs';
import path from 'path';

const PROJECT_ROOT = path.resolve('../..');
const CACHE_DIR = '/Users/mao/.gemini/antigravity/brain/22919bac-0e66-4543-99fd-52b6cf4fa7ca/scratch/asset_cache';
const TREE_PATH = '/Users/mao/.gemini/antigravity/brain/22919bac-0e66-4543-99fd-52b6cf4fa7ca/scratch/pokemon3d_tree_raw.json';
const POKEAPI_CACHE = path.join(CACHE_DIR, 'pokeapi');
fs.mkdirSync(POKEAPI_CACHE, { recursive: true });
fs.mkdirSync(path.join(PROJECT_ROOT, 'Assets/Resources/Data'), { recursive: true });

const tree = JSON.parse(fs.readFileSync(TREE_PATH, 'utf8'));
const regGlbSet = new Set(
  tree.tree
    .filter(x => x.path.startsWith('models/opt/regular/') && x.path.endsWith('.glb'))
    .map(x => parseInt(path.basename(x.path, '.glb'), 10))
    .filter(n => !Number.isNaN(n))
);
const shinyGlbSet = new Set(
  tree.tree
    .filter(x => x.path.startsWith('models/opt/shiny/') && x.path.endsWith('.glb'))
    .map(x => parseInt(path.basename(x.path, '.glb'), 10))
    .filter(n => !Number.isNaN(n))
);

// Curated families (all verified evolutionary chains, total > 280 so we slice cleanly by family to EXACT 280)
const STARTER_IDS = new Set([4, 656, 722]); // Charmander, Froakie, Rowlet
const DEMON_KING_IDS = [380, 488, 485, 905, 1017, 642, 645, 382, 144, 491];
// 5 Female: Latias(380 Dragon), Cresselia(488 Psychic), Heatran(485 Fire), Enamorus(905 Fairy), Ogerpon(1017 Grass)
// 2 Male: Thundurus(642 Electric), Landorus(645 Ground)
// 3 Genderless: Kyogre(382 Water), Articuno(144 Ice), Darkrai(491 Dark)

const FAMILIES = [
  // Starters (9)
  [4, 5, 6],
  [656, 657, 658],
  [722, 723, 724],

  // Demon Kings (10)
  [380], [488], [485], [905], [1017], [642], [645], [382], [144], [491],

  // Realm 1: Water / Coastal & Depths (53)
  [7, 8, 9],       // Squirtle
  [60, 61, 62],    // Poliwag
  [129, 130],      // Magikarp
  [116, 117, 230], // Horsea -> Seadra -> Kingdra
  [158, 159, 160], // Totodile
  [183, 184],      // Marill
  [194, 195],      // Wooper
  [258, 259, 260], // Mudkip
  [270, 271, 272], // Lotad
  [318, 319],      // Carvanha (Water/Dark)
  [341, 342],      // Corphish
  [349, 350],      // Feebas -> Milotic
  [363, 364, 365], // Spheal -> Sealeo -> Walrein
  [393, 394, 395], // Piplup -> Empoleon
  [418, 419],      // Buizel
  [501, 502, 503], // Oshawott
  [592, 593],      // Frillish (Water/Ghost)
  [690, 691],      // Skrelp -> Dragalge
  [746],           // Wishiwashi
  [747, 748],      // Mareanie -> Toxapex
  [751, 752],      // Dewpider -> Araquanid (Water/Bug)
  [846, 847],      // Arrokuda
  [912, 913, 914], // Quaxly
  [120, 121],      // Staryu -> Starmie
  [131],           // Lapras

  // Realm 2: Withered Whispering Forest — Grass, Bug, Poison, Ground (79)
  [1, 2, 3],       // Bulbasaur
  [10, 11, 12],    // Caterpie
  [13, 14, 15],    // Weedle
  [23, 24],        // Ekans (Poison)
  [43, 44, 45],    // Oddish
  [46, 47],        // Paras (Bug/Grass)
  [48, 49],        // Venonat (Bug/Poison)
  [50, 51],        // Diglett (Ground)
  [69, 70, 71],    // Bellsprout
  [104, 105],      // Cubone (Ground)
  [123, 212],      // Scyther -> Scizor
  [127],           // Pinsir (Bug)
  [167, 168],      // Spinarak -> Ariados
  [193, 469],      // Yanma -> Yanmega
  [207, 472],      // Gligar -> Gliscor
  [214],           // Heracross
  [252, 253, 254], // Treecko
  [265, 266, 267], // Wurmple -> Silcoon -> Beautifly
  [285, 286],      // Shroomish -> Breloom
  [328, 329, 330], // Trapinch -> Vibrava -> Flygon
  [331, 332],      // Cacnea -> Cacturne (Grass/Dark)
  [387, 388, 389], // Turtwig
  [406, 315, 407], // Budew -> Roselia -> Roserade
  [449, 450],      // Hippopotas -> Hippowdon
  [451, 452],      // Skorupi -> Drapion (Poison/Dark)
  [453, 454],      // Croagunk -> Toxicroak
  [540, 541, 542], // Sewaddle
  [543, 544, 545], // Venipede -> Whirlipede -> Scolipede
  [551, 552, 553], // Sandile -> Krokorok -> Krookodile
  [595, 596],      // Joltik -> Galvantula
  [708, 709],      // Phantump -> Trevenant (Ghost/Grass)
  [757, 758],      // Salandit -> Salazzle (Poison/Fire)
  [767, 768],      // Wimpod -> Golisopod (Bug/Water)
  [821, 822, 823], // Rookidee -> Corvisquire -> Corviknight (Flying/Steel)
  [848, 849],      // Toxel -> Toxtricity

  // Realm 3: Silent Frost Wastes — Ice, Rock, Psychic, Electric (68)
  [25, 26],        // Pikachu -> Raichu
  [63, 64, 65],    // Abra -> Kadabra -> Alakazam
  [74, 75, 76],    // Geodude -> Graveler -> Golem
  [81, 82, 462],   // Magnemite -> Magneton -> Magnezone
  [95, 208],       // Onix -> Steelix
  [100, 101],      // Voltorb -> Electrode
  [125, 466],      // Electabuzz -> Electivire
  [179, 180, 181], // Mareep -> Flaaffy -> Ampharos
  [215, 461],      // Sneasel -> Weavile (Dark/Ice)
  [220, 221, 473], // Swinub -> Piloswine -> Mamoswine
  [246, 247, 248], // Larvitar -> Pupitar -> Tyranitar
  [280, 281, 282], // Ralts -> Kirlia -> Gardevoir
  [304, 305, 306], // Aron -> Lairon -> Aggron
  [309, 310],      // Electrike -> Manectric
  [361, 362],      // Snorunt -> Glalie
  [374, 375, 376], // Beldum -> Metang -> Metagross
  [403, 404, 405], // Shinx -> Luxio -> Luxray
  [436, 437],      // Bronzor -> Bronzong
  [459, 460],      // Snover -> Abomasnow
  [478],           // Froslass (Ice/Ghost)
  [524, 525, 526], // Roggenrola -> Boldore -> Gigalith
  [577, 578, 579], // Solosis -> Duosion -> Reuniclus
  [582, 583, 584], // Vanillite -> Vanillish -> Vanilluxe
  [613, 614],      // Cubchoo -> Beartic
  [698, 699],      // Amaura -> Aurorus
  [712, 713],      // Bergmite -> Avalugg
  [858],           // Hatterene (Psychic/Fairy)
  [996, 997, 998], // Frigibax -> Arctibax -> Baxcalibur

  // Realm 4: Citadel of Ash & Obsidian — Fire, Dark, Dragon, Ghost, Steel (65+)
  [37, 38],        // Vulpix -> Ninetales
  [58, 59],        // Growlithe -> Arcanine
  [77, 78],        // Ponyta -> Rapidash
  [92, 93, 94],    // Gastly -> Haunter -> Gengar
  [147, 148, 149], // Dratini -> Dragonair -> Dragonite
  [155, 156, 157], // Cyndaquil -> Quilava -> Typhlosion
  [198, 430],      // Murkrow -> Honchkrow
  [200, 429],      // Misdreavus -> Mismagius
  [228, 229],      // Houndour -> Houndoom
  [255, 256, 257], // Torchic -> Combusken -> Blaziken
  [302],           // Sableye (Dark/Ghost)
  [353, 354],      // Shuppet -> Banette
  [355, 356, 477], // Duskull -> Dusclops -> Dusknoir
  [359],           // Absol
  [371, 372, 373], // Bagon -> Shelgon -> Salamence
  [443, 444, 445], // Gible -> Gabite -> Garchomp
  [447, 448],      // Riolu -> Lucario
  [570, 571],      // Zorua -> Zoroark
  [607, 608, 609], // Litwick -> Lampent -> Chandelure
  [610, 611, 612], // Axew -> Fraxure -> Haxorus
  [624, 625, 983], // Pawniard -> Bisharp -> Kingambit
  [633, 634, 635], // Deino -> Zweilous -> Hydreigon
  [714, 715],      // Noibat -> Noivern
  [778],           // Mimikyu (Ghost/Fairy)
  [859, 860, 861], // Impidimp -> Morgrem -> Grimmsnarl
  [885, 886, 887], // Dreepy -> Drakloak -> Dragapult
  [935, 936],      // Charcadet -> Armarouge
  [937],           // Ceruledge (Fire/Ghost)
];

async function fetchJsonCached(url, cacheName) {
  const file = path.join(POKEAPI_CACHE, cacheName);
  if (fs.existsSync(file)) {
    return JSON.parse(fs.readFileSync(file, 'utf8'));
  }
  const res = await fetch(url);
  if (!res.ok) throw new Error(`HTTP ${res.status} for ${url}`);
  const data = await res.json();
  fs.writeFileSync(file, JSON.stringify(data));
  return data;
}

function capitalize(s) {
  return s.charAt(0).toUpperCase() + s.slice(1);
}

function normalizeType(t) {
  return capitalize(t.toLowerCase());
}

function cleanDisplayName(raw) {
  const map = {
    'mr-mime': 'Mr. Mime',
    'ho-oh': 'Ho-Oh',
    'porygon-z': 'Porygon-Z',
    'jangmo-o': 'Jangmo-o',
    'hakamo-o': 'Hakamo-o',
    'kommo-o': 'Kommo-o',
  };
  if (map[raw]) return map[raw];
  return raw.split('-').map(capitalize).join(' ');
}

// Build exact 280 IDs preserving full families!
const selectedFamilies = [];
const usedIds = new Set();
for (const fam of FAMILIES) {
  if (fam.some(id => !regGlbSet.has(id))) {
    console.warn('Skipping family missing GLB:', fam);
    continue;
  }
  const newMembers = fam.filter(id => !usedIds.has(id));
  if (usedIds.size + newMembers.length <= 280) {
    selectedFamilies.push(fam);
    newMembers.forEach(id => usedIds.add(id));
  }
}

// Fill exact remainder to 280 using verified singletons / complete 2-stage families from regGlbSet
const FILLERS = [
  [133, 134, 135, 136, 196, 197, 470, 471, 700], // Eevee + all 8 Eeveelutions (9)
  [137, 233, 474], // Porygon line (3)
  [142], // Aerodactyl
  [143], // Snorlax
  [216, 217, 901], // Teddiursa -> Ursaring -> Ursaluna
  [225], // Delibird
  [227], // Skarmory
  [303], // Mawile
  [335], // Zangoose
  [336], // Seviper
  [347, 348], // Anorith -> Armaldo
  [345, 346], // Lileep -> Cradily
  [442], // Spiritomb
  [479], // Rotom
  [559, 560], // Scraggy -> Scrafty
  [562, 563], // Yamask -> Cofagrigus
  [566, 567], // Archen -> Archeops
  [574, 575, 576], // Gothita line
  [597, 598], // Ferroseed -> Ferrothorn
  [605, 606], // Elgyem -> Beheeyem
  [622, 623], // Golett -> Golurk
  [636, 637], // Larvesta -> Volcarona
  [679, 680, 681], // Honedge -> Doublade -> Aegislash
  [686, 687], // Inkay -> Malamar
  [704, 705, 706], // Goomy -> Sliggoo -> Goodra
  [753, 754], // Fomantis -> Lurantis
  [761, 762, 763], // Bounsweet -> Steenee -> Tsareena
  [771], // Pyukumuku
  [780], // Drampa
  [781], // Dhelmise
  [840, 841], // Applin -> Flapple
  [854, 855], // Sinistea -> Polteageist
  [872, 873], // Snom -> Frosmoth
  [884], // Duraludon
  [924, 925], // Tandemaus -> Maushold
  [957, 958, 959], // Tinkatink -> Tinkatuff -> Tinkaton
  [977], // Dondozo
];

for (const fam of FILLERS) {
  if (usedIds.size === 280) break;
  if (fam.some(id => !regGlbSet.has(id))) continue;
  const newMembers = fam.filter(id => !usedIds.has(id));
  if (usedIds.size + newMembers.length <= 280) {
    selectedFamilies.push(fam);
    newMembers.forEach(id => usedIds.add(id));
  }
}

// If still < 280, add verified single-stage Pokemon from regGlbSet
const EXTRA_SINGLETONS = [115, 122, 128, 132, 206, 211, 222, 234, 241, 298, 311, 312, 327, 352, 357, 358, 441, 531, 539, 550, 561, 618, 621, 626, 676, 701, 707, 741, 764, 775, 776, 777, 779, 870, 871, 876, 877, 880, 948, 962, 976, 978];
for (const id of EXTRA_SINGLETONS) {
  if (usedIds.size === 280) break;
  if (regGlbSet.has(id) && !usedIds.has(id)) {
    selectedFamilies.push([id]);
    usedIds.add(id);
  }
}

console.log('Total curated IDs:', usedIds.size);
if (usedIds.size !== 280) {
  throw new Error(`Expected 280 IDs, got ${usedIds.size}`);
}

// Build evolution map from selectedFamilies
const evoNextMap = new Map();
const stageMap = new Map();
for (const fam of selectedFamilies) {
  if (fam[0] === 133) {
    // Eevee -> Umbreon (197) as primary dark evolution in game
    stageMap.set(133, 1);
    evoNextMap.set(133, 197);
    for (let i = 1; i < fam.length; i++) stageMap.set(fam[i], 2);
  } else {
    for (let i = 0; i < fam.length; i++) {
      const id = fam[i];
      if (!stageMap.has(id)) stageMap.set(id, Math.min(i + 1, 3));
      if (i + 1 < fam.length) evoNextMap.set(id, fam[i + 1]);
    }
  }
}

const orderedIds = Array.from(usedIds).sort((a, b) => a - b);

// Fetch PokeAPI data in batches of 15
async function fetchBatch(ids) {
  const results = [];
  for (let i = 0; i < ids.length; i += 15) {
    const slice = ids.slice(i, i + 15);
    const batch = await Promise.all(slice.map(async id => {
      const p = await fetchJsonCached(`https://pokeapi.co/api/v2/pokemon/${id}`, `pokemon_${id}.json`);
      const s = await fetchJsonCached(`https://pokeapi.co/api/v2/pokemon-species/${id}`, `species_${id}.json`);
      return { id, p, s };
    }));
    results.push(...batch);
    process.stdout.write(`\rFetched PokeAPI ${Math.min(i + 15, ids.length)}/${ids.length}`);
  }
  console.log('');
  return results;
}

const MOVE_TEMPLATES = {
  Normal: [{ name: 'Tajo Desesperado', power: 55, acc: 100 }, { name: 'Furia Silente', power: 75, acc: 95 }],
  Fire: [{ name: 'Ascua Maldita', power: 55, acc: 100 }, { name: 'Pira Abisal', power: 85, acc: 95 }],
  Water: [{ name: 'Marea Turbia', power: 55, acc: 100 }, { name: 'Diluvio Sepulcral', power: 85, acc: 95 }],
  Grass: [{ name: 'Espina Lúgubre', power: 55, acc: 100 }, { name: 'Raíz Estranguladora', power: 85, acc: 95 }],
  Electric: [{ name: 'Chispa Nerviosa', power: 55, acc: 100 }, { name: 'Relámpago Profano', power: 85, acc: 95 }],
  Ice: [{ name: 'Aliento Glacial', power: 55, acc: 100 }, { name: 'Ventisca Muerta', power: 85, acc: 95 }],
  Fighting: [{ name: 'Puño Rencoroso', power: 60, acc: 100 }, { name: 'Quebranto Brutal', power: 90, acc: 90 }],
  Poison: [{ name: 'Dardo Séptico', power: 55, acc: 100 }, { name: 'Miasma Letal', power: 85, acc: 95 }],
  Ground: [{ name: 'Grieta Seca', power: 55, acc: 100 }, { name: 'Sepultura Tectónica', power: 90, acc: 95 }],
  Flying: [{ name: 'Ala Cortante', power: 55, acc: 100 }, { name: 'Vendaval Sombrío', power: 80, acc: 95 }],
  Psychic: [{ name: 'Eco Traumático', power: 60, acc: 100 }, { name: 'Fractura Mental', power: 85, acc: 95 }],
  Bug: [{ name: 'Picadura Quitina', power: 55, acc: 100 }, { name: 'Enjambre Voraz', power: 80, acc: 95 }],
  Rock: [{ name: 'Lápida Arrojada', power: 60, acc: 95 }, { name: 'Alud de Obsidiana', power: 85, acc: 90 }],
  Ghost: [{ name: 'Garra Espectral', power: 60, acc: 100 }, { name: 'Réquiem del Limbo', power: 85, acc: 95 }],
  Dragon: [{ name: 'Fauce Dracónica', power: 65, acc: 100 }, { name: 'Cataclismo Ancestral', power: 95, acc: 95 }],
  Dark: [{ name: 'Mordida Traidora', power: 60, acc: 100 }, { name: 'Ejecución Nocturna', power: 85, acc: 95 }],
  Steel: [{ name: 'Filo de Hierro', power: 60, acc: 100 }, { name: 'Guillotina Férrea', power: 85, acc: 95 }],
  Fairy: [{ name: 'Beso Venenoso', power: 55, acc: 100 }, { name: 'Éxtasis Cruel', power: 85, acc: 95 }],
};

const rawPokemon = await fetchBatch(orderedIds);
const catalog = rawPokemon.map(({ id, p, s }) => {
  const types = p.types.sort((a, b) => a.slot - b.slot).map(t => normalizeType(t.type.name));
  const stats = {};
  for (const st of p.stats) stats[st.stat.name] = st.base_stat;

  // Gender rule
  let genderRule = 'MaleOrFemale5050';
  if (s.gender_rate === -1) genderRule = 'Genderless';
  else if (s.gender_rate === 0) genderRule = 'FixedMale';
  else if (s.gender_rate === 8) genderRule = 'FixedFemale';

  // Demon King gender overrides per prompt specification
  if (id === 485) genderRule = 'FixedFemale'; // Heatran [Hembra]
  if (id === 380 || id === 488 || id === 905 || id === 1017) genderRule = 'FixedFemale';
  if (id === 642 || id === 645) genderRule = 'FixedMale';
  if (id === 382 || id === 144 || id === 491) genderRule = 'Genderless';

  const primaryType = types[0];
  const secondaryType = types.length > 1 ? types[1] : 'None';

  // Construct 4 distinct elemental/tactical moves per Pokemon
  const moves = [];
  const pMoves = MOVE_TEMPLATES[primaryType] || MOVE_TEMPLATES.Normal;
  moves.push({ id: `${id}_m1`, name: pMoves[0].name, type: primaryType, power: pMoves[0].power, accuracy: pMoves[0].acc });
  moves.push({ id: `${id}_m2`, name: pMoves[1].name, type: primaryType, power: pMoves[1].power, accuracy: pMoves[1].acc });

  const altType = secondaryType !== 'None' ? secondaryType : (primaryType === 'Dark' ? 'Ghost' : 'Dark');
  const sMoves = MOVE_TEMPLATES[altType] || MOVE_TEMPLATES.Normal;
  moves.push({ id: `${id}_m3`, name: sMoves[0].name, type: altType, power: sMoves[0].power, accuracy: sMoves[0].acc });

  const coverageType = primaryType === 'Normal' ? 'Fighting' : 'Normal';
  const cMoves = MOVE_TEMPLATES[coverageType];
  moves.push({ id: `${id}_m4`, name: cMoves[1].name, type: coverageType, power: cMoves[1].power, accuracy: cMoves[1].acc });

  const isDemonKing = DEMON_KING_IDS.includes(id);
  const stage = isDemonKing ? 3 : (stageMap.get(id) || 1);

  return {
    id,
    name: cleanDisplayName(p.name),
    primaryType,
    secondaryType,
    evolutionStage: stage,
    nextEvolutionId: evoNextMap.get(id) || 0,
    genderRule,
    isStarter: STARTER_IDS.has(id),
    isDemonKingCandidate: isDemonKing,
    baseHp: Math.max(45, stats['hp'] || 60),
    baseAttack: Math.max(45, Math.max(stats['attack'] || 60, stats['special-attack'] || 60)),
    baseDefense: Math.max(40, Math.round(((stats['defense'] || 55) + (stats['special-defense'] || 55)) / 2)),
    baseSpeed: Math.max(30, stats['speed'] || 55),
    modelRegularPath: `Models3D/regular/${id}.glb`,
    modelShinyPath: `Models3D/shiny/${id}.glb`,
    spriteRegularPath: `Sprites/Pokemon2D/regular/${id}`,
    spriteShinyPath: `Sprites/Pokemon2D/shiny/${id}`,
    hasUpstreamShinyGlb: shinyGlbSet.has(id),
    moves
  };
});

fs.writeFileSync(
  path.join(PROJECT_ROOT, 'Assets/Resources/Data/pokemon_catalog_280.json'),
  JSON.stringify({ items: catalog }, null, 2)
);

console.log('Saved Assets/Resources/Data/pokemon_catalog_280.json');
console.log('Total:', catalog.length);
console.log('Starters:', catalog.filter(x => x.isStarter).map(x => `${x.id}:${x.name}(S${x.evolutionStage}->${x.nextEvolutionId})`));
console.log('DemonKings:', catalog.filter(x => x.isDemonKingCandidate).map(x => `${x.id}:${x.name}[${x.primaryType},${x.genderRule}]`));
const biomeCounts = {
  Water: catalog.filter(x => !x.isDemonKingCandidate && (x.primaryType === 'Water' || x.secondaryType === 'Water')).length,
  Forest: catalog.filter(x => !x.isDemonKingCandidate && ['Grass','Bug','Poison','Ground'].some(t => x.primaryType === t || x.secondaryType === t)).length,
  Frost: catalog.filter(x => !x.isDemonKingCandidate && ['Ice','Rock','Psychic','Electric'].some(t => x.primaryType === t || x.secondaryType === t)).length,
  Citadel: catalog.filter(x => !x.isDemonKingCandidate && ['Fire','Dark','Dragon','Ghost','Steel'].some(t => x.primaryType === t || x.secondaryType === t)).length,
};
console.log('Biome candidate counts:', biomeCounts);
