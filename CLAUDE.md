# Last Lantern

Mobil incremental dungeon crawler (roguelite). Android + iOS, dikey (portrait) ekran.
Unity 6000.7.1f1, URP, C#. Paket adı: `com.mertcan.lastlantern`.

Görsel yön: pixel art sprite'lar low-poly 3D ortamda billboard olarak durur; karanlık ortamda fener ışığı ana görsel öğedir.

## Klasör yapısı

| Yol | İçerik |
|---|---|
| `Assets/_Game/Scripts/Core` | Çekirdek sistemler |
| `Assets/_Game/Scripts/Combat` | Savaş |
| `Assets/_Game/Scripts/Progression` | İlerleme |
| `Assets/_Game/Scripts/Events` | Event bus ve olaylar |
| `Assets/_Game/Scripts/UI` | Arayüz |
| `Assets/_Game/Data` | Oyun verisi (ScriptableObject'ler) |
| `Assets/_Game/Art/Sprites` | Sprite'lar |
| `Assets/_Game/Art/Models` | 3D modeller |
| `Assets/_Game/Art/Textures` | Dokular |
| `Assets/_Game/Art/UI` | Arayüz görselleri |
| `Assets/_Game/Audio/SFX` | Ses efektleri |
| `Assets/_Game/Audio/Music` | Müzik |
| `Assets/_Game/Scenes` | Sahneler |
| `docs/` | GDD, style guide, asset log; `docs/specs` altında özellik spesifikasyonları |
| `Tests/` | Testler |

## Kurallar

1. Oyun verisi (düşman, skill, loot, biyom) ScriptableObject'te tutulur; sabit sayı koda yazılmaz.
2. Sistemler birbirini doğrudan çağırmaz; basit bir event bus üzerinden haberleşir.
3. Bir dosya 300 satırı geçerse bölünür.
4. Asset isimlendirme önekleri: `chr_` (karakter), `enm_` (düşman), `env_` (çevre), `ui_` (arayüz), `sfx_` (ses efekti), `mus_` (müzik).
5. Her görevin sonunda: derleme hatası yok, Unity konsolu temiz, ilgili test geçiyor.
6. Yeni paket eklemeden önce sor.
7. Hedef performans: 60 FPS; düşük seviye Android'de en az 30 FPS.

## Unity araçları

Editor, projedeki `com.unity.pipeline` paketi üzerinden Unity CLI ile yönetilir. Editor'ün açık ve hazır olması gerekir.

```bash
unity open .                                              # Editor'ü aç
unity status --project-path <proje-kökü>                  # Editor hazır mı
unity command <grup> <komut> --project-path <proje-kökü>  # Editor komutu
unity command console status --project-path <proje-kökü>  # hata/uyarı sayısı
unity command console get --level warn --project-path <proje-kökü>
unity recompile --project-path <proje-kökü>               # derleme kontrolü
unity command build run --target Android --output-path Builds/Android/LastLantern.apk --confirm true --project-path <proje-kökü>
unity command build status --project-path <proje-kökü>     # build sonuçlanana kadar izle
```

`unity command` tek başına kullanılabilir komut gruplarını listeler; komutun parametreleri Editor'den okunur, `unity command <grup>` ile görülür.

Editor'de yapılacak tek seferlik işler (ayar veya sahne kurulumu) için `unity command script run --file <Assets dışındaki .cs> --entry Sınıf.Metot` kullanılır; böylece proje koduna dosya eklenmez.
