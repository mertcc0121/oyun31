# Last Lantern — Stil Rehberi

Sürüm: 1.0 · Son güncelleme: 2026-12-22 (Görev 2.0)

## 1. Görsel kimlik

Hüzünlü ama umutlu, karanlık bir bataklık; tek sıcak şey oyuncunun feneri. Korku değil, gerilim. Birinci şahıs, dikey ekran, pixel art.

## 2. Render yaklaşımı

- Her oda tek bir 2D arka plandır. Düşmanlar ve objeler önünde sprite olarak durur; derinlikleri ve dokunma kutuları 3D sahnededir.
- Sahne ışığı yok, sprite'lar ışıksız çizilir. Fener, ekranı karartan tek bir maskedir (`LanternMask`).
- Çizim sırası arkadan öne: arka plan, sis, düşman ve objeler, maden damarı, fener maskesi, el, hasar sayıları, arayüz (`DrawOrder`).

## 3. Palet

24 renk, ham görsellerden çıkarıldı: `Assets/_Game/Art/palette.png`. Koyudan açığa:

| | | | | | |
|---|---|---|---|---|---|
| `#09141e` | `#020d73` | `#3b1a18` | `#222826` | `#0c3936` | `#183344` |
| `#702207` | `#47315c` | `#484230` | `#1a5a4e` | `#d70a03` | `#6a3d1e` |
| `#0158fc` | `#5c7a24` | `#9d5d25` | `#d66214` | `#4cb802` | `#07acf8` |
| `#76879c` | `#0de4fd` | `#f29f35` | `#fbc10b` | `#f2d68a` | `#fdf8d8` |

- 9 renk arka planların koyu tonlarına ayrıldı. Hırsız'ın moru (`#47315c`) ve boss yeşili (`#5c7a24`) elle sabitlendi; yoksa ayıklamada kayboluyorlar.
- Palet sabittir. `process.py --palette` yeniden çıkarır ve bütün görsellerin rengini değiştirir; ardından `--all` gerekir.
- Kodla üretilen sis ve parlama renkleri de paletten seçilir. Arayüzün eski panel ve yazı renkleri henüz palete çekilmedi.

## 4. Boyutlar

| Tür | Piksel | Klasör |
|---|---|---|
| Düşman (`enm_`) | 64×64 | `Art/Sprites/Enemies` |
| Boss | 128×128 | `Art/Sprites/Enemies` |
| Obje (sandık, kaya) | 64×64 | `Art/Sprites/Objects` |
| Maden damarı | 32×32 | `Art/Sprites/Objects` |
| El ve fener (`chr_`) | 128×128 | `Art/Sprites/Characters` |
| İkon (`ui_`) | 32×32 | `Art/UI` |
| Arka plan (`env_`) | 270×480 | `Art/Textures` |

Sahnedeki boy sprite'ta değil ayardadır: `EnemyConfig.spriteHeight`, `BossConfig`, `MineConfig`, `ChestConfig`. Boy, dokunma kutusuna göre seçilir: görünen alanın en az %90'ı dokunulabilir olmalı (`VisualAssetsTests`). Düşman büyük görünsün isteniyorsa kutu da büyür; bu bir denge değişikliğidir.

## 5. İçe aktarma

Point filtre, sıkıştırma yok, mipmap yok, 64 piksel/birim. Düşman ve objelerin pivotu taban ortası, diğerlerinin merkez. `ArtImportRules` bunları `Assets/_Game/Art` altındaki her png'ye uygular; elle ayar gerekmez.

## 6. Ham görsel kuralları

- `ArtSource/raw/` altında, png ya da webp, asset adıyla. Denemeler `_v2`, `_v3`; en yükseği kullanılır.
- Karakter, düşman, obje ve ikon: düz magenta (`#FF00FF`) arka plan. Görselin kendisinde magenta ya da pembe olmamalı.
- Arka plan: tam ekran, dikey 9:16. 9:16'dan uzun telefonlarda yanlardan kırpılır (S23'te her yandan ~%9); önemli şey kenara konmaz.
- Telegraph pozu normal pozla aynı ölçekte çizilir; ikisi ortak kesilir.

## 7. Hareket

Kare animasyonu yok, hareketler kodladır. Ayarlar `Assets/_Game/Data/Visual`: `SpriteMotionConfig`, `WalkFeelConfig`, `RoomVisualConfig`. Dokunma kutusunu yalnızca oyun kuralları taşır; nefes, geri itilme ve belirme onu oynatmaz.

## 8. İsimlendirme

| Önek | Alan |
|---|---|
| `chr_` | Karakter |
| `enm_` | Düşman |
| `env_` | Çevre |
| `ui_` | Arayüz |
| `sfx_` | Ses efekti |
| `mus_` | Müzik |

## 9. Henüz kararlaştırılmayanlar

- Kahramanın görünüşü (şimdilik yalnızca eli görünüyor).
- Panel ve düğme çizimi, güvenli alan, ses ve müzik stili.
