import os
import math
import wave
import struct
import random

PROJECT_ROOT = os.path.abspath(os.path.join(os.path.dirname(__file__), '../..'))
BGM_DIR = os.path.join(PROJECT_ROOT, 'Assets/Resources/Audio/BGM')
SFX_DIR = os.path.join(PROJECT_ROOT, 'Assets/Resources/Audio/SFX')
os.makedirs(BGM_DIR, exist_ok=True)
os.makedirs(SFX_DIR, exist_ok=True)

SR = 22050

def write_wav(path, samples):
    n = len(samples)
    fade = min(int(SR * 0.008), n // 4)
    out = bytearray()
    for i, s in enumerate(samples):
        env = 1.0
        if i < fade:
            env = i / float(max(1, fade))
        elif i >= n - fade:
            env = (n - 1 - i) / float(max(1, fade))
        val = max(-0.95, min(0.95, s * env))
        out += struct.pack('<h', int(val * 32767))
    with wave.open(path, 'wb') as wf:
        wf.setnchannels(1)
        wf.setsampwidth(2)
        wf.setframerate(SR)
        wf.writeframes(bytes(out))

def synth_bgm(name, root_hz, progression_semis, tempo_bpm, tension=0.3):
    # 8-bar seamless loop (~12-16s)
    beat_sec = 60.0 / tempo_bpm
    total_beats = 16
    dur = total_beats * beat_sec
    n = int(dur * SR)
    samples = [0.0] * n
    rng = random.Random(hash(name) & 0xFFFFFFFF)

    # Smooth drone + minor pad + arpeggio + subtle heartbeat pulse
    for i in range(n):
        t = i / float(SR)
        beat_pos = t / beat_sec
        bar_idx = int(beat_pos // 4) % len(progression_semis)
        chord_root = root_hz * (2.0 ** (progression_semis[bar_idx] / 12.0))

        # Deep sub-bass + fifth
        bass = 0.28 * math.sin(2.0 * math.pi * (chord_root * 0.5) * t)
        fifth = 0.14 * math.sin(2.0 * math.pi * (chord_root * 0.75) * t)

        # Minor triad pad
        m3 = chord_root * (2.0 ** (3.0 / 12.0))
        p5 = chord_root * (2.0 ** (7.0 / 12.0))
        pad = 0.12 * math.sin(2.0 * math.pi * chord_root * t) \
            + 0.10 * math.sin(2.0 * math.pi * m3 * t) \
            + 0.09 * math.sin(2.0 * math.pi * p5 * t)

        # Arpeggio eighth-notes
        step = int(beat_pos * 2) % 4
        arp_mult = [1.0, 2.0 ** (3.0/12.0), 2.0 ** (7.0/12.0), 2.0 ** (10.0/12.0)][step]
        arp_env = math.exp(-((beat_pos * 2) % 1.0) * (3.5 + tension * 2.5))
        arp = (0.14 + 0.10 * tension) * arp_env * math.sin(2.0 * math.pi * (chord_root * 2.0 * arp_mult) * t)

        # Tension pulse / dark thud on beats
        beat_frac = beat_pos % 1.0
        thud = 0.0
        if tension > 0.35:
            thud = (0.18 * tension) * math.exp(-beat_frac * 18.0) * math.sin(2.0 * math.pi * (55.0 * math.exp(-beat_frac * 5.0)) * t)

        noise = (rng.uniform(-1, 1) * 0.012 * (0.5 + tension))
        samples[i] = bass + fifth + pad + arp + thud + noise

    write_wav(os.path.join(BGM_DIR, f"{name}.wav"), samples)

def synth_sfx(name, mode):
    rng = random.Random(hash(name) & 0xFFFFFFFF)
    if mode == 'click':
        n = int(SR * 0.045)
        samples = [0.45 * math.exp(-i / (SR * 0.01)) * (math.sin(2*math.pi*1200*(i/SR)) + 0.4*rng.uniform(-1,1)) for i in range(n)]
    elif mode == 'whoosh':
        n = int(SR * 0.22)
        lp = 0.0
        samples = []
        for i in range(n):
            t = i / float(SR)
            lp = lp * 0.85 + rng.uniform(-1, 1) * 0.15
            samples.append(0.55 * math.sin(math.pi * i / n) * (lp * 2.2 + 0.15 * math.sin(2*math.pi*(300 - 180*t/0.22)*t)))
    elif mode == 'dice_roll':
        n = int(SR * 0.42)
        samples = [0.0] * n
        for click_t in [0.02, 0.09, 0.17, 0.26, 0.35]:
            start = int(click_t * SR)
            for j in range(min(int(SR*0.035), n - start)):
                samples[start + j] += 0.45 * math.exp(-j/(SR*0.008)) * (math.sin(2*math.pi*(520 + j*0.2)*(j/SR)) + 0.5*rng.uniform(-1,1))
    elif mode == 'dice_land':
        n = int(SR * 0.18)
        samples = [0.6 * math.exp(-i/(SR*0.04)) * (math.sin(2*math.pi*280*(i/SR)) + 0.3*math.sin(2*math.pi*640*(i/SR))) for i in range(n)]
    elif mode == 'success':
        notes = [440.0, 554.37, 659.25, 880.0]
        n = int(SR * 0.55)
        samples = [0.0] * n
        for idx, hz in enumerate(notes):
            s0 = int(idx * 0.09 * SR)
            for j in range(min(int(0.28 * SR), n - s0)):
                t = j / float(SR)
                samples[s0 + j] += 0.30 * math.exp(-t * 8.0) * math.sin(2 * math.pi * hz * t)
    elif mode == 'fail':
        notes = [220.0, 207.65, 164.81]
        n = int(SR * 0.65)
        samples = [0.0] * n
        for idx, hz in enumerate(notes):
            s0 = int(idx * 0.15 * SR)
            for j in range(min(int(0.32 * SR), n - s0)):
                t = j / float(SR)
                samples[s0 + j] += 0.35 * math.exp(-t * 5.0) * (math.sin(2 * math.pi * hz * t) + 0.3 * math.sin(2 * math.pi * hz * 1.5 * t))
    elif mode == 'phobia':
        n = int(SR * 0.48)
        samples = []
        for i in range(n):
            t = i / float(SR)
            pulse = math.exp(-((t % 0.22) * 18.0))
            samples.append(0.60 * pulse * math.sin(2 * math.pi * 68.0 * t) + 0.12 * math.sin(2 * math.pi * 103.0 * t) * math.exp(-t*3))
    elif mode == 'crit':
        n = int(SR * 0.35)
        samples = [0.65 * math.exp(-i/(SR*0.09)) * (math.sin(2*math.pi*(900 - 650*(i/n))*(i/SR)) + 0.5*rng.uniform(-1,1)) for i in range(n)]
    elif mode == 'xp':
        n = int(SR * 0.14)
        samples = [0.35 * math.exp(-i/(SR*0.04)) * math.sin(2*math.pi*(880 + 440*(i/n))*(i/SR)) for i in range(n)]
    elif mode == 'evolve':
        notes = [392.0, 493.88, 587.33, 783.99, 987.77]
        n = int(SR * 0.85)
        samples = [0.0] * n
        for idx, hz in enumerate(notes):
            s0 = int(idx * 0.12 * SR)
            for j in range(min(int(0.40 * SR), n - s0)):
                t = j / float(SR)
                samples[s0 + j] += 0.28 * math.exp(-t * 5.5) * math.sin(2 * math.pi * hz * t)
    else:
        # Elemental attack synth parameterized by mode hash
        h = sum(ord(c) for c in mode)
        base = 180.0 + (h % 9) * 55.0
        n = int(SR * 0.32)
        samples = []
        for i in range(n):
            t = i / float(SR)
            env = math.exp(-t * 7.5)
            freq = base * (1.2 - 0.55 * (t / 0.32))
            tone = math.sin(2 * math.pi * freq * t) + 0.35 * math.sin(2 * math.pi * freq * 2.0 * t)
            samples.append(0.45 * env * (tone + 0.25 * rng.uniform(-1, 1)))
    write_wav(os.path.join(SFX_DIR, f"{name}.wav"), samples)

# Generate 7 BGM tracks escalating toward Citadel
synth_bgm('bgm_title', 110.0, [0, 3, -2, -4], 76, 0.25)
synth_bgm('bgm_realm1_depths', 130.81, [0, 5, 3, -2], 84, 0.30)
synth_bgm('bgm_realm2_forest', 116.54, [0, 1, 5, -2], 90, 0.48)
synth_bgm('bgm_realm3_frost', 146.83, [0, 3, 7, 1], 96, 0.65)
synth_bgm('bgm_realm4_obsidian', 98.0, [0, 1, 6, -1], 108, 0.85)
synth_bgm('bgm_demon_king', 87.31, [0, 1, 4, 6], 122, 1.00)
synth_bgm('bgm_vn_tension', 123.47, [0, 3, 1, -1], 72, 0.42)

# Generate SFX
sfx_specs = [
    ('sfx_ui_click', 'click'),
    ('sfx_comic_whoosh', 'whoosh'),
    ('sfx_dice_roll', 'dice_roll'),
    ('sfx_dice_land', 'dice_land'),
    ('sfx_dice_success', 'success'),
    ('sfx_dice_fail', 'fail'),
    ('sfx_phobia_dread', 'phobia'),
    ('sfx_crit_shatter', 'crit'),
    ('sfx_xp_tick', 'xp'),
    ('sfx_evolve_fanfare', 'evolve'),
    ('sfx_achievement', 'success'),
    ('sfx_victory', 'evolve'),
    ('sfx_defeat', 'fail'),
]
for name, mode in sfx_specs:
    synth_sfx(name, mode)

TYPES = ['normal','fire','water','grass','electric','ice','fighting','poison','ground','flying','psychic','bug','rock','ghost','dragon','dark','steel','fairy']
for t in TYPES:
    synth_sfx(f'sfx_elem_{t}', f'elem_{t}')

print(f"Synthesized {len(os.listdir(BGM_DIR))} BGM tracks and {len(os.listdir(SFX_DIR))} SFX clips.")
