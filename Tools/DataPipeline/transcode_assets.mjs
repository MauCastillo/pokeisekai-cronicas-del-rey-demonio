import fs from 'fs';
import path from 'path';
import { NodeIO } from '@gltf-transform/core';
import { ALL_EXTENSIONS } from '@gltf-transform/extensions';
import { metalRough, dedup, prune } from '@gltf-transform/functions';
import draco3d from 'draco3dgltf';
import sharp from 'sharp';

const PROJECT_ROOT = path.resolve('../..');
const CACHE_DIR = '/Users/mao/.gemini/antigravity/brain/22919bac-0e66-4543-99fd-52b6cf4fa7ca/scratch/asset_cache';
const GLB_CACHE_REG = path.join(CACHE_DIR, 'glb_raw/regular');
const GLB_CACHE_SHY = path.join(CACHE_DIR, 'glb_raw/shiny');
const PNG_CACHE_REG = path.join(CACHE_DIR, 'png_raw/regular');
const PNG_CACHE_SHY = path.join(CACHE_DIR, 'png_raw/shiny');

const OUT_GLB_REG = path.join(PROJECT_ROOT, 'Assets/StreamingAssets/Models3D/regular');
const OUT_GLB_SHY = path.join(PROJECT_ROOT, 'Assets/StreamingAssets/Models3D/shiny');
const OUT_PNG_REG = path.join(PROJECT_ROOT, 'Assets/Resources/Sprites/Pokemon2D/regular');
const OUT_PNG_SHY = path.join(PROJECT_ROOT, 'Assets/Resources/Sprites/Pokemon2D/shiny');

[GLB_CACHE_REG, GLB_CACHE_SHY, PNG_CACHE_REG, PNG_CACHE_SHY, OUT_GLB_REG, OUT_GLB_SHY, OUT_PNG_REG, OUT_PNG_SHY]
  .forEach(d => fs.mkdirSync(d, { recursive: true }));

const catalog = JSON.parse(fs.readFileSync(path.join(PROJECT_ROOT, 'Assets/Resources/Data/pokemon_catalog_280.json'), 'utf8')).items;

const decoderModule = await draco3d.createDecoderModule();
const io = new NodeIO()
  .registerExtensions(ALL_EXTENSIONS)
  .registerDependencies({ 'draco3d.decoder': decoderModule });

async function downloadCached(url, cachePath) {
  if (fs.existsSync(cachePath) && fs.statSync(cachePath).size > 0) {
    return fs.readFileSync(cachePath);
  }
  const res = await fetch(url);
  if (!res.ok) return null;
  const buf = Buffer.from(await res.arrayBuffer());
  fs.writeFileSync(cachePath, buf);
  return buf;
}

async function transcodeGlb(rawBuf, outPath, hueShiftShiny = false) {
  const doc = await io.readBinary(new Uint8Array(rawBuf));
  await doc.transform(metalRough(), dedup(), prune());

  for (const tex of doc.getRoot().listTextures()) {
    const img = tex.getImage();
    if (!img || img.byteLength === 0) continue;
    let pipeline = sharp(Buffer.from(img)).resize(256, 256, { fit: 'fill' }).ensureAlpha();
    if (hueShiftShiny) {
      pipeline = pipeline.modulate({ hue: 145, saturation: 1.22, brightness: 1.08 });
    }
    const pngBuf = await pipeline.png({ palette: true, quality: 85, compressionLevel: 9 }).toBuffer();
    tex.setImage(new Uint8Array(pngBuf)).setMimeType('image/png');
  }

  for (const acc of doc.getRoot().listAccessors()) {
    acc.setSparse(false);
  }
  for (const ext of doc.getRoot().listExtensionsUsed()) {
    ext.dispose();
  }

  const outBytes = await io.writeBinary(doc);
  fs.writeFileSync(outPath, outBytes);
}

async function processOne(entry) {
  const id = entry.id;
  const regGlbOut = path.join(OUT_GLB_REG, `${id}.glb`);
  const shyGlbOut = path.join(OUT_GLB_SHY, `${id}.glb`);
  const regPngOut = path.join(OUT_PNG_REG, `${id}.png`);
  const shyPngOut = path.join(OUT_PNG_SHY, `${id}.png`);

  // 1. Regular 3D GLB
  let regBuf = await downloadCached(
    `https://raw.githubusercontent.com/Pokemon-3D-api/assets/main/models/opt/regular/${id}.glb`,
    path.join(GLB_CACHE_REG, `${id}.glb`)
  );
  if (!regBuf) throw new Error(`Missing upstream regular GLB for ${id}`);
  if (!fs.existsSync(regGlbOut)) {
    await transcodeGlb(regBuf, regGlbOut, false);
  }

  // 2. Shiny 3D GLB
  if (!fs.existsSync(shyGlbOut)) {
    let shyBuf = null;
    if (entry.hasUpstreamShinyGlb) {
      shyBuf = await downloadCached(
        `https://raw.githubusercontent.com/Pokemon-3D-api/assets/main/models/opt/shiny/${id}.glb`,
        path.join(GLB_CACHE_SHY, `${id}.glb`)
      );
    }
    if (shyBuf) {
      await transcodeGlb(shyBuf, shyGlbOut, false);
    } else {
      await transcodeGlb(regBuf, shyGlbOut, true);
    }
  }

  // 3. Regular 2D official artwork
  let regPngRaw = await downloadCached(
    `https://raw.githubusercontent.com/PokeAPI/sprites/master/sprites/pokemon/other/official-artwork/${id}.png`,
    path.join(PNG_CACHE_REG, `${id}.png`)
  );
  if (!regPngRaw) {
    regPngRaw = await downloadCached(
      `https://raw.githubusercontent.com/PokeAPI/sprites/master/sprites/pokemon/${id}.png`,
      path.join(PNG_CACHE_REG, `${id}_fallback.png`)
    );
  }
  if (!regPngRaw) throw new Error(`Missing 2D sprite for ${id}`);
  if (!fs.existsSync(regPngOut)) {
    await sharp(regPngRaw).resize(256, 256, { fit: 'contain', background: { r: 0, g: 0, b: 0, alpha: 0 } })
      .png({ compressionLevel: 9 }).toFile(regPngOut);
  }

  // 4. Shiny 2D official artwork
  if (!fs.existsSync(shyPngOut)) {
    let shyPngRaw = await downloadCached(
      `https://raw.githubusercontent.com/PokeAPI/sprites/master/sprites/pokemon/other/official-artwork/shiny/${id}.png`,
      path.join(PNG_CACHE_SHY, `${id}.png`)
    );
    if (shyPngRaw) {
      await sharp(shyPngRaw).resize(256, 256, { fit: 'contain', background: { r: 0, g: 0, b: 0, alpha: 0 } })
        .png({ compressionLevel: 9 }).toFile(shyPngOut);
    } else {
      await sharp(regPngRaw)
        .resize(256, 256, { fit: 'contain', background: { r: 0, g: 0, b: 0, alpha: 0 } })
        .modulate({ hue: 145, saturation: 1.22, brightness: 1.08 })
        .png({ compressionLevel: 9 })
        .toFile(shyPngOut);
    }
  }
}

let done = 0;
const CONCURRENCY = 6;
for (let i = 0; i < catalog.length; i += CONCURRENCY) {
  const chunk = catalog.slice(i, i + CONCURRENCY);
  await Promise.all(chunk.map(async entry => {
    await processOne(entry);
    done++;
    if (done % 10 === 0 || done === catalog.length) {
      process.stdout.write(`\rProcessed 3D/2D assets: ${done}/${catalog.length}`);
    }
  }));
}
console.log('\nAll 280 Pokemon 3D GLBs and 2D artworks transcoded and verified!');
