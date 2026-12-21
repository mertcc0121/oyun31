# Last Lantern — Kurulum Günlüğü (Faz 0)

Tarih: 2026-12-20 · Unity 6000.7.1f1 · URP 17.7.0 · Repo: `mertcc0121/oyun31`

Bu günlük, oyun kodu yazılmadan önce kurulan altyapıyı ve alınan kararları kaydeder. Kalıcı kurallar `CLAUDE.md` içindedir.

## 1. Araçlar

- Unity 6000.7.1f1 ve Android modülleri (SDK build-tools 36.0.0, platform-tools 37.0.1, NDK r27c, OpenJDK 17) doğrulandı; eksik yok.
- Unity CLI 1.0.1'den 1.4.0'a güncellendi.
- 6000.7.1f1 için Unity Editor Software Terms kabul edildi.
- Ayrıca kurulu: iOS Build Support, Web Build Support.

## 2. Proje

- "Universal 3D" (URP) şablonu 17.3.2 ile oluşturuldu; proje repo kökünde (`Assets/`, `Packages/`, `ProjectSettings/` üst seviyede).
- Unity Hub kaydı `oyun31` adıyla.
- Ek paket: yalnızca `com.unity.pipeline` 1.2.0 (Editor'ü Unity CLI ile yönetmek için).
- Cinemachine eklenmedi. Unity Cloud bağlantısı yok.

## 3. Android ayarları

| Ayar | Değer | Not |
|---|---|---|
| Hedef platform | Android | |
| Ürün adı | Last Lantern | |
| Ekran yönü | Portrait, kilitli | |
| Paket adı | `com.mertcan.lastlantern` | |
| Scripting backend | IL2CPP | |
| Hedef mimari | ARM64 | |
| Minimum API | 26 | İlk istek 24'tü; Unity 6000.7'nin desteklediği en düşük seviye 26 |
| Target SDK | Otomatik (en yüksek kurulu) | |
| Sürüm | 0.0.1 (versionCode 1) | Boot yazısıyla uyuşması için |
| Şirket adı | `DefaultCompany` | Şimdilik böyle bırakıldı |

## 4. Klasörler ve belgeler

- `Assets/_Game/` altında: `Scripts/{Core,Combat,Progression,Events,UI}`, `Data`, `Art/{Sprites,Models,Textures,UI}`, `Audio/{SFX,Music}`, `Scenes`.
- `docs/specs`. Kök dizindeki boş `Tests/` klasörü Faz 0 kapanışında kaldırıldı (bkz. bölüm 11).
- Kök dizinde `CLAUDE.md`: proje kuralları, klasör tablosu, Unity CLI komutları.
- `docs/` altında şablonlar: `GDD.md`, `style-guide.md`, `asset-log.md`.

## 5. Boot sahnesi ve APK

- `Assets/_Game/Scenes/Boot.unity`: koyu arka plan, ortalanmış "Last Lantern v0.0.1" yazısı (Canvas üzerinde TextMeshPro).
- Build listesinde ilk ve tek sahne Boot.
- TextMeshPro temel dosyaları `Assets/TextMesh Pro/` altında.
- İlk APK: `Builds/Android/LastLantern.apk`, yaklaşık 32 MB, release build (IL2CPP, ARM64), derleme süresi yaklaşık 14 dakika.
- APK'nın manifesti `aapt` ile doğrulandı: paket adı, sürüm 0.0.1, minSdk 26, targetSdk 36, yalnızca `arm64-v8a`, `screenOrientation=portrait`.
- İmza: Unity'nin hata ayıklama sertifikası. Telefone elle yüklemek için yeterli; mağaza yayını için kalıcı bir anahtarlık gerekir.

## 6. Git

- `.gitignore`: GitHub'ın standart Unity şablonu.
- `.gitattributes`: png, psd, aseprite, wav, mp3, ogg, fbx, glb için Git LFS takibi; Faz 0 kapanışında satır sonu kuralları eklendi (bkz. bölüm 11).
- Commit'ler: proje iskeleti → Android, klasör, belge ve Boot sahnesi kurulumu → şablon temizliği ve `unity-pipeline` skill'i.

## 7. Temizlik

- Silinen şablon artıkları: `Assets/Scenes/SampleScene.unity`, boşalan `Assets/Scenes`, `Assets/Readme.asset`, `Assets/TutorialInfo`.
- Kalan şablon dosyaları: `Assets/Settings` (URP asset'leri), `Assets/InputSystem_Actions.inputactions`.
- Unity, şablonun URP asset'lerini ve birkaç ayar dosyasını 6000.7 formatında yeniden kaydetti.

## 8. Editor bağlantısı ve MCP

- Editor, projedeki `com.unity.pipeline` paketi üzerinden Unity CLI ile yönetiliyor; konsol okuma dahil her komut bu yolla doğrulandı.
- `unity-editor-mcp` sunucusu Claude Code'a kullanıcı seviyesinde kaydedildi (`unity mcp configure claude-code`). Bu makinedeki tüm Claude Code oturumlarında görünür.

## 9. Dersler

- Unity 6000.7.1f1'de minimum Android API 26'dır; API 24 için daha eski bir Unity sürümü gerekir.
- `unity projects create`, `.git` içeren klasöre yazamaz. Repo köküne proje konacaksa önce geçici klasörde oluşturulur, içerik taşınır, Hub kaydı `unity projects remove` ve `unity projects add` ile düzeltilir.
- Pipeline paketini kuran CLI, `unity-pipeline` skill'inin bir kopyasını `.claude/skills/` altına yazar.
- TextMeshPro temel dosyalarının içe aktarımı zaman uyumsuzdur; varlığı sonraki bir çağrıda `TMP_Settings.instance` ile doğrulanır.
- Domain reload tetikleyen bir derleme komutu, Pipeline paketinin kendi iç hatası olarak konsola bir `ObjectDisposedException` yazdırabilir. Derlemenin başarısı `compilationFailed` alanından okunur.
- Pencere açık Editor'ün günlüğü `<proje>/Logs/Editor.log` içindedir.
- Hub'dan açılan Editor'ün komut satırında hesap erişim belirteci taşınır; komut satırı yazdırılmamalı (bkz. `CLAUDE.md`).

## 10. Bilinen notlar ve ertelenenler

- iOS build ertelendi; iOS modülü kurulu olsa da build için Mac ve Xcode gerekir.
- APK hata ayıklama imzalı; mağaza yayını öncesi kalıcı anahtarlık oluşturulmalı.
- Şirket adı `DefaultCompany`; mağaza yayını öncesi değiştirilmeli.
- Sistem genelinde `core.autocrlf=true`. Repo içinde `.gitattributes` bu ayarı geçersiz kılar (bkz. bölüm 11).

## 11. Faz 0 kapanışı

- **Test Framework:** `com.unity.test-framework` 1.9.0, `manifest.json`'da doğrudan bağımlılık. Önceden yalnızca dolaylı bağımlılıktı.
- **Runtime assembly:** `Assets/_Game/Scripts/LastLantern.Runtime.asmdef` (kök namespace `LastLantern`). Assembly'nin boş kalıp uyarı vermemesi için içinde `AssemblyInfo.cs` var; bu dosya test assembly'lerine `InternalsVisibleTo` izni verir.
- **Test assembly'leri:** `Assets/_Game/Tests/EditMode` (`LastLantern.Tests.EditMode`, yalnızca Editor) ve `Assets/_Game/Tests/PlayMode` (`LastLantern.Tests.PlayMode`). İkisi de `LastLantern.Runtime`'a referans verir ve `UNITY_INCLUDE_TESTS` ile kısıtlıdır. Her birinde altyapıyı doğrulayan birer duman testi var; iki test de geçiyor.
- **Testlerin yeri:** Unity kök dizindeki `Tests/` klasörünü derlemediği için testler `Assets/_Game/Tests` altına taşındı. `CLAUDE.md` klasör tablosu buna göre güncellendi.
- **Satır sonları:** `.gitattributes`'a `* text=auto eol=lf` ve Unity YAML, C#, JSON ve Markdown için açık LF kuralları eklendi. Windows betikleri CRLF olarak kalır; jpg, ttf, dll gibi dosyalar ikili (binary) işaretlendi. `git add --renormalize .` sonucunda repodaki hiçbir dosyanın içeriği değişmedi, çünkü depoda zaten hepsi LF idi.
- **Editor ayarı:** Yeni script'lerin satır sonu ayarı (`EditorSettings.lineEndingsForNewScripts`) Unix (LF) yapıldı.

## 12. Statik arayüz fontu

Tarih: 2026-12-22.

- **Sorun:** TextMeshPro'nün varsayılan fontu (`LiberationSans SDF`) dinamik kipte. Editor'de Play Mode'da yeni metinlerin harflerini üretir; ardından yapılan bir kaydetme (ör. `AssetDatabase.SaveAssets`) bu veriyi font dosyasına yazar. 1.3c'nin Türkçe arayüz metinleri dosyayı 55 KB'dan 1,1 MB'a çıkardı.
- **Çözüm:** `Assets/_Game/Art/UI/ui_font_latin_turkish.asset`, statik: yazdırılabilir ASCII (95), Türkçe harfler (12) ve arayüz simgeleri (15), toplam 122 karakter, tek 512×512 atlas (SDFAA, 58 nokta örnekleme, 5 padding), 591 KB. Üç sahnedeki 46 TextMeshPro metninin hepsi ve TMP varsayılan fontu bu asset'i kullanır. Eski dinamik font fallback olarak kaldı: kapsam dışı karakterler çalışma zamanında oradan gelir.
- **Araç:** `Assets/_Game/Editor/UiFontBaker.cs` (menü: Last Lantern > UI Font'u Yeniden Üret). Karakter kümesini üretir, sahneleri ve TMP Settings'i otomatik yeniden bağlar.
- **Doğrulama:** Play Mode'da Köz ve Run ekranları kullanılıp Editor'de iki kez her şey kaydedildikten sonra dinamik font dosyası 55 KB'da kaldı. `UiFontTests` kapsamı, fallback'u, sahne referanslarını ve dinamik dosyanın boşluğunu denetler.
- **Not:** Editor sahneleri açıp eski fontla metinleri ekrana bastığı için fontlar değiştirilirken dinamik dosya bir kez daha değişti; commit'leden önce `git checkout` ile eski haline döndürüldü.
