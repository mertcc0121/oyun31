"""Ham AI görsellerini oyunun kullandığı sprite'lara çevirir.

    python tools/art/process.py --all
    python tools/art/process.py ArtSource/raw/enm_leech.png
    python tools/art/process.py --all --pick enm_leech=2     # _v2'yi seç (yoksa en yüksek sürüm)
    python tools/art/process.py --palette                    # paleti ham görsellerden yeniden çıkar

Adımlar: magenta arka planı sil, kırp, hedef boyuta küçült (nearest neighbor), palete indir, önekine göre
klasöre yaz, docs/asset-log.md'ye işle. Palet bir kez çıkarılır ve sabit kalır: her yeni görselde
değişseydi eski sprite'ların renkleri de değişirdi.
"""
import argparse
import datetime
import re
import sys
from pathlib import Path

import numpy as np
from PIL import Image

from palette import PALETTE_FILE, extract_palette, nearest_colors, read_palette

ROOT = Path(__file__).resolve().parents[2]
RAW = ROOT / "ArtSource" / "raw"
ART = ROOT / "Assets" / "_Game" / "Art"
LOG_FILE = ROOT / "docs" / "asset-log.md"
EXTENSIONS = (".png", ".webp")

# ---- Ayarlar ----
KEY_MIN_CHANNEL = 110         # magenta: R ve B en az bu kadar
KEY_EXCESS = 90               # ve yeşilden en az bu kadar fazla
KEY_RB_DIFF = 70              # R ile B arasındaki en çok fark
FRINGE_EXCESS = 25            # kenarda bu kadar pembelik de arka plandan sayılır
FRINGE_PIXELS = 4             # kenar temizliği ham görselde kaç piksel içeri girer

ENEMY, BOSS, ICON, HAND, OBJECT, BACKGROUND = (64, 64), (128, 128), (32, 32), (128, 128), (64, 64), (270, 480)
SIZE_OVERRIDES = {"env_ore_vein": ICON}
OBJECT_NAMES = ("env_chest", "env_ore")                    # env_ altında magenta arka planlı objeler
# Aynı ölçek ve ayak çizgisiyle kesilen pozlar: oyunda sprite değişince görsel zıplamaz.
POSE_GROUPS = (("enm_golem", "enm_golem_telegraph"), ("enm_boss_warden", "enm_boss_warden_telegraph"),
               ("env_chest_closed", "env_chest_open"))

SHEETS = {   # ad: (sütun, satır, soldan sağa ve yukarıdan aşağı parça adları)
    "ui_card_sheet": (5, 1, ["ui_card_" + n for n in "combat mine chest camp boss".split()]),
    "ui_hud_sheet": (4, 2, ["ui_hud_" + n for n in "sword armor gold ore potion pause smith lantern".split()]),
    "ui_tree_sheet": (4, 3, ["ui_tree_" + n for n in
                             "tap_damage crit auto_attack tap_cooldown max_hp drain regen armor gold pick ore potion".split()]),
}
LOG_TOOL = "ChatGPT"
LOG_LICENSE = "AI üretimi; OpenAI kullanım şartları geçerli"


# ---- Ham dosyalar ----

def split_version(stem):
    match = re.fullmatch(r"(.+?)_v(\d+)", stem)
    return (match[1], int(match[2])) if match else (stem, 1)


def find_sources(picks):
    """Asset adı -> ham dosya: seçilen sürüm, yoksa en yüksek sürüm."""
    versions = {}
    for path in sorted(RAW.iterdir()):
        if path.suffix.lower() in EXTENSIONS:
            name, version = split_version(path.stem)
            if version in versions.setdefault(name, {}):
                raise SystemExit(f"{name}: v{version} iki kez var ({versions[name][version].name}, {path.name})")
            versions[name][version] = path
    for name, version in picks.items():
        if version not in versions.get(name, {}):
            raise SystemExit(f"--pick {name}={version}: böyle bir sürüm yok")
    return {name: found[picks.get(name, max(found))] for name, found in versions.items()}


def load(path):
    image = Image.open(path).convert("RGBA")
    pixels = np.asarray(image).astype(np.int32)
    return pixels[..., :3], pixels[..., 3] < 128


# ---- Arka plan silme ----

def background_mask(rgb, transparent):
    low = np.minimum(rgb[..., 0], rgb[..., 2])
    excess = low - rgb[..., 1]
    mask = (low > KEY_MIN_CHANNEL) & (excess > KEY_EXCESS) & (abs(rgb[..., 0] - rgb[..., 2]) < KEY_RB_DIFF) | transparent
    pinkish = excess > FRINGE_EXCESS
    for _ in range(FRINGE_PIXELS):   # yalnızca arka plana değen pembemsi pikseller silinir
        near = mask.copy()
        near[1:] |= mask[:-1]
        near[:-1] |= mask[1:]
        near[:, 1:] |= mask[:, :-1]
        near[:, :-1] |= mask[:, 1:]
        mask = mask | (near & pinkish)
    return mask


def bounds(mask):
    ys, xs = np.where(~mask)
    if len(ys) == 0:
        raise ValueError("arka plan silinince görsel boş kaldı")
    return xs.min(), ys.min(), xs.max() + 1, ys.max() + 1


# ---- Küçültme ----

def fit(rgb, mask, size, palette, align):
    """Görseli size içine sığdırır. align: (x, y) 0 sol/üst, 0.5 orta, 1 sağ/alt."""
    height, width = mask.shape
    scale = min(size[0] / width, size[1] / height)
    w, h = max(1, round(width * scale)), max(1, round(height * scale))
    xs = np.minimum(((np.arange(w) + 0.5) * width / w).astype(int), width - 1)
    ys = np.minimum(((np.arange(h) + 0.5) * height / h).astype(int), height - 1)
    index = nearest_colors(rgb[ys][:, xs], palette)
    out = np.zeros((size[1], size[0], 4), np.uint8)
    x, y = round((size[0] - w) * align[0]), round((size[1] - h) * align[1])
    visible = ~mask[ys][:, xs]
    out[y:y + h, x:x + w, :3] = palette[index] * visible[..., None]
    out[y:y + h, x:x + w, 3] = visible * 255
    return Image.fromarray(out)


def cover(rgb, size, palette):
    """Arka plan: oranı bozmadan kaplar, taşan kenarı kırpar."""
    height, width = rgb.shape[:2]
    scale = max(size[0] / width, size[1] / height)
    w, h = size[0] / scale, size[1] / scale
    xs = ((width - w) / 2 + (np.arange(size[0]) + 0.5) / scale).astype(int).clip(0, width - 1)
    ys = ((height - h) / 2 + (np.arange(size[1]) + 0.5) / scale).astype(int).clip(0, height - 1)
    index = nearest_colors(rgb[ys][:, xs], palette)
    return Image.fromarray(palette[index].astype(np.uint8))


def palette_inputs(sources):
    """Paletin çıkarılacağı pikseller: (görünen pikseller, arka plan mı)."""
    for name, path in sources.items():
        rgb, transparent = load(path)
        yield (rgb.reshape(-1, 3) if is_background(name) else rgb[~background_mask(rgb, transparent)]), is_background(name)


# ---- Asset işleme ----

def is_object(name):
    return name.startswith(OBJECT_NAMES)


def is_background(name):
    return name.startswith("env_") and not is_object(name)


def output_folder(name):
    if name.startswith("chr_"):
        return ART / "Sprites" / "Characters"
    if name.startswith("enm_"):
        return ART / "Sprites" / "Enemies"
    if name.startswith("env_"):
        return ART / "Sprites" / "Objects" if is_object(name) else ART / "Textures"
    if name.startswith("ui_"):
        return ART / "UI"
    raise ValueError(f"{name}: bilinmeyen önek (chr_, enm_, env_, ui_ olmalı)")


def target(name):
    """Hedef boyut ve hizalama."""
    if name.startswith("chr_"):
        return HAND, (1, 1)                 # kol sağ alt kenardan çıkar
    if name.startswith("ui_"):
        return ICON, (0.5, 0.5)
    size = SIZE_OVERRIDES.get(name, OBJECT if is_object(name) else BOSS if "_boss_" in name else ENEMY)
    return size, (0.5, 0.5 if name in SIZE_OVERRIDES else 1)   # ayaklar alt kenarda


def crop_box(name, mask, sources):
    box = bounds(mask)
    for group in POSE_GROUPS:
        if name not in group:
            continue
        for other in group:
            if other == name or other not in sources:
                continue
            other_mask = background_mask(*load(sources[other]))
            if other_mask.shape != mask.shape:
                raise ValueError(f"{name} ile {other} aynı boyutta olmalı (ortak kırpma)")
            o = bounds(other_mask)
            box = min(box[0], o[0]), min(box[1], o[1]), max(box[2], o[2]), max(box[3], o[3])
    return box


def process(name, sources, palette):
    """Görseli işler; yazılan (ad, resim) çiftlerini döndürür."""
    output_folder(name)
    rgb, transparent = load(sources[name])
    if is_background(name):
        return [(name, cover(rgb, BACKGROUND, palette))]

    mask = background_mask(rgb, transparent)
    if name in SHEETS:
        columns, rows, parts = SHEETS[name]
        height, width = mask.shape
        result = []
        for i, part in enumerate(parts):
            column, row = i % columns, i // columns
            cell = (slice(row * height // rows, (row + 1) * height // rows),
                    slice(column * width // columns, (column + 1) * width // columns))
            x0, y0, x1, y1 = bounds(mask[cell])
            result.append((part, fit(rgb[cell][y0:y1, x0:x1], mask[cell][y0:y1, x0:x1], ICON, palette, (0.5, 0.5))))
        return result

    x0, y0, x1, y1 = crop_box(name, mask, sources)
    size, align = target(name)
    return [(name, fit(rgb[y0:y1, x0:x1], mask[y0:y1, x0:x1], size, palette, align))]


def update_log(entries):
    """asset-log.md: asset başına bir satır; yeniden işlenen asset'in satırı yenilenir."""
    text = LOG_FILE.read_text(encoding="utf-8")
    head = text[:text.index("|")]
    rows = {}
    for line in text.splitlines():
        cells = [c.strip() for c in line.strip().strip("|").split("|")]
        if line.startswith("|") and cells[0] and cells[0] != "Asset" and not cells[0].startswith("---"):
            rows[cells[0]] = line
    today = datetime.date.today().isoformat()
    for name, source in entries:
        rows[f"`{name}`"] = f"| `{name}` | `{source}` | {LOG_TOOL} | {today} | {LOG_LICENSE} |"
    lines = ["| Asset | Ham dosya | Kaynak araç | Tarih | Lisans notu |", "|---|---|---|---|---|"]
    LOG_FILE.write_text(head + "\n".join(lines + [rows[k] for k in sorted(rows)]) + "\n", encoding="utf-8", newline="\n")


def main():
    parser = argparse.ArgumentParser(description="Ham görselleri oyun asset'lerine çevirir.")
    parser.add_argument("files", nargs="*", type=Path, help="işlenecek ham dosyalar")
    parser.add_argument("--all", action="store_true", help="ArtSource/raw içindeki her şey")
    parser.add_argument("--palette", action="store_true", help="paleti yeniden çıkar")
    parser.add_argument("--pick", action="append", default=[], metavar="AD=SÜRÜM", help="belirli bir sürümü seç")
    args = parser.parse_args()
    if not (args.files or args.all or args.palette):
        parser.error("dosya ver ya da --all / --palette kullan")

    picks = {}
    for item in args.pick:
        match = re.fullmatch(r"(\w+)=v?(\d+)", item)
        if not match:
            parser.error(f"--pick biçimi AD=SÜRÜM olmalı: {item}")
        picks[match[1]] = int(match[2])
    for path in args.files:   # adı verilen dosya, o sürümü seçmek demektir
        name, version = split_version(path.stem)
        if path.resolve().parent != RAW or not path.exists():
            parser.error(f"{path}: ArtSource/raw içinde böyle bir dosya yok")
        picks[name] = version

    sources = find_sources(picks)
    palette = extract_palette(palette_inputs(sources)) if args.palette or not PALETTE_FILE.exists() else read_palette()
    if args.palette:
        print("Palet:", " ".join("#%02x%02x%02x" % tuple(c) for c in palette))

    names = sorted(sources) if args.all else sorted({split_version(p.stem)[0] for p in args.files})
    entries, failed = [], 0
    for name in names:
        try:
            for part, image in process(name, sources, palette):
                folder = output_folder(part)
                folder.mkdir(parents=True, exist_ok=True)
                image.save(folder / f"{part}.png")
                entries.append((part, sources[name].name))
                print(f"{sources[name].name} -> {(folder / part).relative_to(ROOT).as_posix()}.png {image.size[0]}x{image.size[1]}")
        except ValueError as error:
            failed += 1
            print(f"HATA {name}: {error}", file=sys.stderr)
    if entries:
        update_log(entries)
    print(f"{len(entries)} asset yazıldı, {failed} hata")
    return 1 if failed else 0


if __name__ == "__main__":
    sys.exit(main())
