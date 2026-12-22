# Last Lantern

Mobil incremental dungeon crawler (roguelite). Android + iOS, dikey (portrait) ekran.
Unity 6000.7.1f1, URP, C#. Paket adı: `com.mertcan.lastlantern`.

Görsel yön: her oda tek bir 2D pixel art arka plandır, düşmanlar ve objeler önünde sprite olarak durur; karanlık ortamda fener ışığı ana görsel öğedir. Kurallar: `docs/style-guide.md`.

## Klasör yapısı

| Yol | İçerik |
|---|---|
| `Assets/_Game/Scripts/Core` | Çekirdek sistemler |
| `Assets/_Game/Scripts/Combat` | Savaş (`Enemies/`, `Hero/`, `Boss/`: Bataklık Bekçisi'nin beyni ve sahnedeki bileşeni) |
| `Assets/_Game/Scripts/Progression` | Sefer cüzdanı; kalıcı ilerleme `Meta/` altında: kayıt, Kandil Ağacı, Demirci, kahraman değerleri |
| `Assets/_Game/Scripts/Events` | Event bus ve olaylar |
| `Assets/_Game/Scripts/Visual` | Yalnızca görsel kod: arka plan, sis, yürüme sallanması, sprite hareketleri, ikon seti |
| `Assets/_Game/Scripts/UI` | Arayüz; `Hub/` altında Köz, Kandil Ağacı ve Demirci ekranları |
| `Assets/_Game/Tests/EditMode` | EditMode testleri (`LastLantern.Tests.EditMode`); `Balance/` altında oyunun gerçek sınıflarıyla koşan denge simülasyonu |
| `Assets/_Game/Tests/PlayMode` | PlayMode testleri (`LastLantern.Tests.PlayMode`): `ShopScreensTests` (Köz ekranları, gerçek dokunuşlarla), `PauseTests` (duraklatma, sefer ortası kaydı) ve isteğe bağlı bot koşuları `CareerBotTests` (kariyer) ile `FullRunBotTests` (tam sefer) |
| `Assets/_Game/Data` | Oyun verisi (ScriptableObject'ler): `Enemies/`, `Run/`, `Meta/` (Kandil Ağacı, Demirci), `Visual/` (arka plan ve sis, sprite hareketi, yürüme hissi, ikonlar) |
| `Assets/_Game/Data/Resources` | Kodun `Resources.Load` ile okuduğu veri (ör. `BootConfig`) |
| `Assets/_Game/Art/Sprites` | Sprite'lar: `Characters/`, `Enemies/`, `Objects/` |
| `Assets/_Game/Art/Models` | 3D modeller |
| `Assets/_Game/Art/Textures` | Oda ve Köz arka planları (270×480) |
| `Assets/_Game/Art/Shaders` | Sprite, sis ve fener maskesi shader'ları |
| `Assets/_Game/Art/UI` | Arayüz görselleri ve statik arayüz fontu (`ui_font_latin_turkish`) |
| `Assets/_Game/Editor` | Yalnızca Editor'de çalışan araçlar (`LastLantern.Editor`): `UiFontBaker`, `ArtImportRules` (Art altındaki png'lerin içe aktarma ayarları) |
| `Assets/_Game/Art/Materials` | Materyaller |
| `Assets/_Game/Audio/SFX` | Ses efektleri |
| `Assets/_Game/Audio/Music` | Müzik |
| `Assets/_Game/Scenes` | Sahneler: Boot → Hub (Köz) → Run |
| `docs/` | GDD, style guide, asset log; `docs/specs` altında özellik spesifikasyonları |
| `ArtSource/raw` | Ham AI görselleri (git LFS); oyun bunları kullanmaz |
| `tools/art` | Asset hattı: ham görsel → sprite, `docs/asset-log.md` |
| `tools/sim` | Unity dışı denge modeli (`python tools/sim/roguelite_sim.py yeni becerikli`) |

Oyun kodu `Assets/_Game/Scripts` altındaki `LastLantern.Runtime` assembly'sindedir (kök namespace `LastLantern`). Editor araçları `Assets/_Game/Editor` altındaki `LastLantern.Editor` assembly'sindedir. Test assembly'leri runtime assembly'ye referans verir ve `internal` üyelerini görür. Unity yalnızca `Assets/` ve `Packages/` altındaki kodu derlediği için testler kök dizinde değil, `Assets/_Game/Tests` altındadır.

## Akış ve kalıcı kayıt

Sahne akışı: Boot → Hub (Köz) → Run → sefer sonu paneli → Hub. Kalıcı kayıt `Application.persistentDataPath/save.json` dosyasındadır (`SaveService`): gold, ore, Kandil Ağacı düğüm seviyeleri, kılıç, zırh ve en iyi tur. Testler kendi kaydına dokunmamak için `SaveService.OverridePath` ile geçici yol verir.

Asset'ler oyun sırasında değişmez. Run sahnesi açılırken `RunPreparation`, kayıtla seferin kahraman değerlerini (`HeroStats`) hesaplar ve `RunLoadout.Current` içine ayar kopyaları koyar; sistemler taban ayar yerine bu kopyaları okur. Sefer bitince `RunWallet` sonucu bankaya işler (yükseltme garantisi yalnızca ölüm ya da zaferde ve en iyi turun en fazla 1 gerisinde işler: `RunReward.SettleRun`) ve kaydeder; Köz'deki `MetaStore` satın almaları uygular.

Duraklatma `RunPause`'dadır ve `Time.timeScale`'i 0 yapar: oyun sayaçları `Time.deltaTime` kullanmalı, gerçek saat (`unscaled`, `realtime`) kullanmamalı (`RunPauseTests` denetler). Uygulama arka plana alınınca ya da kapanınca `RunWallet` o anki kazancı kaydeder. Bu Editor'de de olur: Run sahnesindeyken Play Mode'dan çıkmak kaydı günceller.

## Denge modelleri

İki model var ve ikisi de gerekli: `tools/sim` (Python) hızlı tasarım aracıdır; sayıları denemek için kullanılır. C# denge simülasyonu (`Assets/_Game/Tests/EditMode/Balance/`) oyunun gerçek sınıflarını (`EnemyBrain`, `HealthModel`, `MineModel`, `BossBrain`, ağaç ve Demirci) sabit zaman adımıyla koşturur ve Python'daki oyuncu profillerini kullanır. `BalanceModelTests` (her koşuda) iki modelin ilk 10 seferde ±%15 içinde uyuştuğunu denetler; `BalanceSimulation` (Explicit) 60 seferlik raporu yazar. Uyuşma testi Python'ın akış varsayımlarıyla koşar (`BalanceAssumptions.PythonModel`), rapor oyunun gerçek akışıyla.

## Görseller

Art altındaki png'ler elle düzenlenmez; ham görselden üretilir. Yeni ya da değişen görsel: dosyayı `ArtSource/raw/`'a asset adıyla koy (`_v2`, `_v3` denemeler; en yükseği kullanılır), betiği çalıştır.

```bash
pip install -r tools/art/requirements.txt                 # bir kez
python tools/art/process.py --all                         # hepsi
python tools/art/process.py ArtSource/raw/enm_leech.png   # tek görsel
python tools/art/process.py --all --pick enm_leech=2      # belirli sürüm
```

Palet sabittir (`Assets/_Game/Art/palette.png`); `--palette` yeniden çıkarır ve bütün görsellerin rengini değiştirir. Asset listesi: `docs/specs/2.0-asset-list.md`.

Görsel kod oyunu etkilemez: dokunma kutusu ve konum `Enemy`/`BossEnemy` nesnesindedir, `EnemyVisual` yalnızca alt nesnedeki sprite'ı oynatır.

## Arayüz fontu

Bütün arayüz metinleri statik fontu kullanır: `Assets/_Game/Art/UI/ui_font_latin_turkish.asset` (yazdırılabilir ASCII, Türkçe harfler, arayüz simgeleri; tek atlas). TMP'nin varsayılan fontu da budur; TextMeshPro'nün eski dinamik fontu (`LiberationSans SDF`) yalnızca fallback'tir.

Neden: dinamik font, Editor'de metin görüntüledikçe harf üretir ve sonraki bir kaydetmede dosyaya yazılır; dosya her seferinde değişir ve MB'larca büyür.

Arayüzde fontun kapsamadığı bir karakter gerekiyorsa karakteri `UiFontBaker`'daki kümenin (`Turkish`, `Symbols`) uygun yerine ekle ve menüden **Last Lantern > UI Font'u Yeniden Üret** çalıştır; sahneler ve TMP Settings otomatik yeniden bağlanır. Dinamik font dosyası `git status`'ta değişmiş görünüyororsa `git checkout -- <dosya>` ile eski haline döndür. `UiFontTests` bu kuralları denetler.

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
unity build . --profile Android --output Builds/Android/LastLantern.apk --android-export-type apk   # Editor kapalıyken, toplu kipte (Build Profile: Assets/Settings/Build Profiles/Android.asset)
unity command test run --mode editor --project-path <proje-kökü>                     # EditMode testleri
unity command test run --mode playmode --async-tests true --project-path <proje-kökü> # PlayMode testleri
unity command test status --detail summary --project-path <proje-kökü>               # PlayMode sonucu
unity command test run --mode playmode --async-tests true --include-explicit true --filter CareerBot --project-path <proje-kökü>   # 5 seferlik bot koşusu (yeni kayıt), tablo: Logs/career-bot.txt; birkaç dakika sürer, o yüzden Explicit
unity command test run --mode playmode --async-tests true --include-explicit true --filter FullRun --project-path <proje-kökü>    # tam sefer botu (ölümsüz: kamp, boss, zafer), rapor: Logs/full-run-bot.txt; on dakika sürebilir
unity command test run --mode editor --include-explicit true --filter BalanceSimulation --project-path <proje-kökü>             # C# denge raporu, Logs/balance-report.txt; bir dakika sürer
python tools/sim/roguelite_sim.py yeni becerikli --runs 60                 # Python denge modeli (hızlı tasarım aracı)
```

Release build'de "Strip Engine Code" açıktır: kodda ya da sahnede adı geçmeyen motor bileşenleri (ör. `SphereCollider`) build'den atılır ve bu hata Editor'de görünmez. `GameObject.CreatePrimitive` ile gelen bileşenleri kodda tipiyle kullan (`GetComponent<SphereCollider>()`). Cihazdaki hatalar için: `adb logcat -s Unity` (adb: `<Unity>/Editor/Data/PlaybackEngines/AndroidPlayer/SDK/platform-tools/adb.exe`).

APK derlemenin iki yolu var: Editor açıkken `unity command build run`, Editor kapalıyken `unity build` (toplu kip, daha az bellek; proje başka bir Editor'de açık olmamalı). İkisi de sahne listesini Build Settings'ten alır. APK hata ayıklama sertifikasıyla imzalanır; telefone elle yüklenir, mağaza için değildir.

Bellek dar olduğunda (boş bellek 6 GB civarı) toplu derlemeyi `BEE_BUILD_THREADS=3` ortam değişkeniyle koş: IL2CPP yoksa her çekirdek için bir derleyici süreci açar (bu makinede 16) ve sistem belleği tükenir; derleme yalnız yavaşlar. Editor'ü derlemeden önce kapat.

`unity command` tek başına kullanılabilir komut gruplarını listeler; komutun parametreleri Editor'den okunur, `unity command <grup>` ile görülür.

Editor'de yapılacak tek seferlik işler (ayar veya sahne kurulumu) için `unity command script run --file <Assets dışındaki .cs> --entry Sınıf.Metot` kullanılır; böylece proje koduna dosya eklenmez. Betik aynı çağrıda oluşturduğu bir asset'i sahne nesnesine bağlayacaksa atamadan önce onu `AssetDatabase.LoadAssetAtPath` ile yeniden yüklesin: sahne açılırken asset içe aktarılır ve önceki referans geçersiz olur (boş bağlantı olarak kaydedilir). `RunSceneWiringTests` Run sahnesindeki boş bağlantıları yakalar.

Editor'de fare ve klavye olayları, Game penceresi odaktayken oyuna gider; uzaktan yönetilen Editor'de (pencere odakta değilken) dokunma oyuna ulaşmaz. PlayMode'da girdi enjekte eden testler bu yüzden `BotInput.RouteInputToGameWhileUnfocused()` ile test süresince odağı yok sayar, test bitince ayar geri alınır.
