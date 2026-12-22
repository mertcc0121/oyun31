"""24 renklik ortak palet: ham görsellerden çıkarma, okuma ve en yakın rengi bulma. process.py kullanır."""
from pathlib import Path

import numpy as np
from PIL import Image

PALETTE_FILE = Path(__file__).resolve().parents[2] / "Assets" / "_Game" / "Art" / "palette.png"

# ---- Ayarlar ----
PALETTE_SIZE = 24
COLORS_PER_IMAGE = 14         # palet çıkarırken görsel başına ana renk
BACKGROUND_COLORS = 9         # paletin bu kadarı arka planların koyu tonlarına ayrılır
PALETTE_SWATCH = 8            # palette.png'de bir rengin kenarı (piksel)
BACKGROUND_BALANCE, SPRITE_BALANCE = 0.8, 0.4   # 1: kapladığı alana göre, 0: az yer kaplayan renk de eşit sayılır
PINNED = ("#47315c", "#5c7a24")   # her zaman palette: Hırsız'ın moru, yosun yeşili


def read_palette():
    if not PALETTE_FILE.exists():
        raise SystemExit("Palet yok: önce --palette ile çıkar")
    half = PALETTE_SWATCH // 2
    return np.asarray(Image.open(PALETTE_FILE).convert("RGB"))[half, half::PALETTE_SWATCH].astype(np.int32)


def to_lab(rgb):
    """sRGB (0-255) -> CIE Lab: renk uzaklığı göze göre ölçülür."""
    c = np.asarray(rgb, float) / 255
    c = np.where(c > 0.04045, ((c + 0.055) / 1.055) ** 2.4, c / 12.92)
    xyz = c @ np.array([[0.4124, 0.2126, 0.0193], [0.3576, 0.7152, 0.1192], [0.1805, 0.0722, 0.9505]])
    f = xyz / np.array([0.9505, 1.0, 1.089])
    f = np.where(f > 0.008856, np.cbrt(f), 7.787 * f + 16 / 116)
    return np.stack([116 * f[..., 1] - 16, 500 * (f[..., 0] - f[..., 1]), 200 * (f[..., 1] - f[..., 2])], -1)


def nearest_colors(rgb, palette):
    return ((to_lab(rgb)[..., None, :] - to_lab(palette)) ** 2).sum(-1).argmin(-1)


def main_colors(pixels):
    """Görselin ana renkleri ve kapladıkları alanın payı."""
    pixels = pixels[:len(pixels) // 64 * 64].reshape(-1, 64, 3).astype(np.uint8)
    image = Image.fromarray(pixels).quantize(COLORS_PER_IMAGE, method=Image.Quantize.MEDIANCUT, kmeans=4)
    table = np.array(image.getpalette()[:COLORS_PER_IMAGE * 3], float).reshape(-1, 3)
    return [(table[index], count * 3 / pixels.size) for count, index in image.getcolors()]


def cluster(colors, weights, count, fixed):
    """Ağırlıklı k-means (Lab): fixed renkleri yerinde kalır, count yeni renk seçilir."""
    lab, locked = to_lab(colors), to_lab(fixed)
    centers = locked if len(locked) else lab[[weights.argmax()]]
    while len(centers) < len(locked) + count:
        distance = ((lab[:, None] - centers) ** 2).sum(-1).min(1)
        centers = np.vstack([centers, lab[(distance * weights).argmax()]])
    for _ in range(30):
        owner = ((lab[:, None] - centers) ** 2).sum(-1).argmin(1)
        for i in range(len(locked), len(centers)):
            if (owner == i).any():
                centers[i] = np.average(lab[owner == i], axis=0, weights=weights[owner == i])
    # Merkeze en yakın gerçek renk alınır; ortalama renkler matlaşır.
    chosen = ((lab[:, None] - centers[len(locked):]) ** 2).sum(-1).argmin(0)
    return np.vstack([fixed, colors[chosen]])


def extract_palette(images):
    """images: (pikseller, arka plan mı) çiftleri. Önce arka planların koyu tonları, sonra sprite renkleri seçilir."""
    images = [(main_colors(pixels), background) for pixels, background in images]
    pinned = np.array([[int(c[i:i + 2], 16) for i in (1, 3, 5)] for c in PINNED], float)
    palette = pinned
    sprite_colors = PALETTE_SIZE - BACKGROUND_COLORS - len(pinned)
    for wanted, count, balance in ((True, BACKGROUND_COLORS, BACKGROUND_BALANCE), (False, sprite_colors, SPRITE_BALANCE)):
        found = [item for colors, background in images if background == wanted for item in colors]
        colors, areas = np.array([c for c, _ in found]), np.array([area for _, area in found])
        palette = cluster(colors, areas ** balance, count, palette)
    palette = palette.astype(np.int32)[np.argsort(palette @ np.array([299, 587, 114]))]
    strip = np.repeat(np.repeat(palette[None].astype(np.uint8), PALETTE_SWATCH, 0), PALETTE_SWATCH, 1)
    PALETTE_FILE.parent.mkdir(parents=True, exist_ok=True)
    Image.fromarray(strip).save(PALETTE_FILE)
    return palette
