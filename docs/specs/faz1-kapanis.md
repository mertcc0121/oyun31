# Faz 1 kapanışı (gri kutu prototip)

Tarih: 2026-12-22 · GDD: v0.3 · Ayrıntılar: [1.1](1.1-oil-and-movement.md), [1.2](1.2-combat-and-rooms.md), [1.3](1.3-roguelite-loop.md), [1.3 rev2](1.3-rev2-drain-and-tap-cooldown.md)

**Durum:** GDD §17'deki kapsamın tamamı kodda ve testlerde var. **Faz 1 kapısı henüz geçilmedi:** "10 dakika oynayınca tekrar oynamak istiyor musun?" sorusunun cevabı gerçek bir oyuncunun telefonda oynamasıyla verilir. Cevap hayırsa asset üretimine geçilmez, döngü düzeltilir.

## 1. Yapılanlar

| Görev | İçerik | Bugünkü durumu |
| --- | --- | --- |
| 1.1 | Birinci şahıs kamera, koridorda yürüyüş, yağ sistemi, fener ışığı, event bus | Kamera, ışık ve event bus duruyor; yağ ve koridor 1.3'te kalktı |
| 1.2 | 4 düşman tipi, telegraph, kaydırarak kaçınma, oda sistemi, seed'li içerik | Düşmanlar ve kaçınma duruyor; Fener Parlaması, 8 odalı koridor ve Kıvılcım 1.3'te kalktı |
| 1.3a | 30 turlu sefer, 3 kartlık seed'li oda teklifi, HP, tık saldırısı, tura göre zorluk, gold çalan Hırsız | Duruyor |
| 1.3b | HP akması, tık bekleme süresi ve göstergesi, açılım takvimi, Maden, Sandık, iksir, tur ödülü | Duruyor |
| 1.3c | Kayıt, Köz (Hub), Kandil Ağacı (12 düğüm), Demirci (kılıç, zırh), yükseltme garantisi | Duruyor |
| Font | Statik Türkçe arayüz fontu ve `UiFontBaker` | Duruyor |
| 1.3d | Kamp, Bataklık Bekçisi (3 faz), zafer ödülü, C# denge simülasyonu | Duruyor |
| 1.3d sonrası | Altın Avcısı'nda tek yuvarlama, boss hedefinin güncellenmesi, boss hasar sayılarının yeri, duraklatma, sefer ortası kaydı, 60 FPS hedefi | Duruyor |

Denge (C# simülasyonu, oyun kipi, 200 seed): yeni oyuncu boss'a ortalama 40,4. seferde (hedef ~40–45), becerikli oyuncu 27,5. seferde (hedef ~25–30) ulaşıyor.

## 2. Bilinen eksikler ve küçük hatalar

**Oynanışı etkileyenler**

- **Yükseltme garantisi erken çıkışla sömürülebilir.** "Seferi bitir" ölümle aynı hesabı kullanır; garanti de bunun içinde. Oyuncu sefere girip hemen bitirerek her seferinde en ucuz yükseltmenin fiyatını alabilir (uygulamayı kapatmak da aynı sonucu verir). Ölerek de mümkündü, ama artık birkaç saniye sürüyor. Karar bekliyor (bölüm 4, madde 2).
- **Kapanan sefere devam edilemez.** Uygulama kapanırsa kazanç korunur ama sefer biter; oyuncu Köz'den başlar.
- **Öğretici yok.** Tık beklemesi, kaçınma ve sandık ibresi yalnızca ekrandaki kısa yazılarla anlatılıyor.

Cihaz testinden önce kapatılanlar (2026-12-22):

- **Duraklatma:** sol üstte düğme; panelde "Devam" ve "Seferi bitir". Arka plana alınınca sefer kendiliğinden duraklar (`RunPause`, `PausePanel`).
- **Kazanç kaybı:** arka plana alınınca ve kapanışta kazanç, ölümdeki hesapla kaydedilir (`RunWallet.OnCheckpointRequested`); devam edilirse iki kez sayılmaz.
- **Kare hızı:** açılışta 60 FPS hedefi, VSync kapalı (`BootConfig.targetFrameRate`). Gerçek FPS cihazda ölçülecek.

**Görsel**

- Boss savaşında "Ore" etiketi, boss HUD'unun koyu zemininin ve "Faz" yazısının altına giriyor.
- Boss'un hasar sayısı yükselirken, solmuş haliyle, kahramanın HP çubuğunun arkasından geçiyor.
- Arayüz ekran çentiğine göre (safe area) yerleşmiyor.
- Köz'ün görsel ilerlemesi (GDD §14: boss'ta ve her 5 ağaç seviyesinde yeni lamba) yapılmadı.
- Görseller gri kutu; ses ve müzik hiç yok. `docs/style-guide.md` ve `docs/asset-log.md` boş şablon.

**Yayın öncesi kapatılacaklar**

- Debug paneli APK'da açık (`DebugConfig.showPanel = 1`): ölümsüzlük, odayı atla, kaydı sıfırla, +gold, +ore.
- APK hata ayıklama sertifikasıyla imzalı; kalıcı anahtarlık yok. Şirket adı `DefaultCompany`, sürüm 0.0.1.
- iOS derlemesi hiç alınmadı (Mac ve Xcode gerekir).

**Modeller**

- C# simülasyonu ile Python modeli maden ve boss akışında bilinçli olarak ayrılıyor (spec 1.3, 1.3d notları). Python'da orta oyun biraz hızlı, boss biraz zor.

## 3. Denenmeyenler

- **Bugünkü oyun gerçek cihazda hiç denenmedi.** 1.3a'dan bu yana hiçbir APK telefonda çalıştırılmadı. Tek cihaz denemesi, kaldırılan eski yapıya aittir: 1.2 APK'sı Galaxy S23'te açıldı, orada yalnızca cihazda görülen bir hata (`SphereCollider`'ın build'den atılması) bulunup düzeltildi. Aynı türden hatalar Editor'de görünmez. Cihazda bakılacaklar:
  - Sefer baştan sona oynanıyor mu; `adb logcat -s Unity` temiz mi
  - Dokunma ve kaydırma ayrımı, tık beklemesinin hissi, maden damarlarının parmakla vurulabilirliği
  - Uygulamayı kapatıp açınca kayıt duruyor mu
  - Sefer ortasında ana ekrana dönünce sefer duraklıyor mu; son uygulamalardan silinince kazanç bankada mı (bu akış Editor'de olay yoluyla sınandı, gerçek Android yaşam döngüsüyle sınanmadı)
  - FPS, ısınma ve pil. Hedef 60, düşük seviye Android'de en az 30; hiçbir cihazda ölçülmedi
- **Boss dengesi yalnızca simülasyonla ölçüldü.** Simülasyondaki oyuncular varsayılan profillerdir (tepki süresi, isabet, kaçınma olasılığı). Sahnede boss'u yenen tek koşu ölümsüz moddaki bottur; o koşu mekanikleri sınar, zorluğu sınamaz.
- **Uzun ilerleme gerçek oyuncuyla denenmedi.** Boss'a ~1,3 saat ve ~40 sefer simülasyon sonucudur. Sahne içi bot yeni kayıtla yalnızca 5 sefer oynadı.
- **Oyunun eğlenceli olup olmadığı** (Faz 1 kapısı) hiçbir testle ölçülmedi.

## 4. Faz 2'ye kalan açık sorular

**GDD §18'dekiler**

1. Kahramanın görünüşü (yaş, cinsiyet, kıyafet): stil rehberiyle birlikte kararlaştırılacak.
2. Erken çıkış eklendi. Yükseltme garantisi erken çıkışta ve yarıda kapanan seferde de işlesin mi, yoksa ör. en az bir oda bitirme koşuluna mı bağlansın?
3. Günlük görev ya da giriş ödülü gerekli mi? Soft launch verisine göre.
4. Gold'un uzun vadeli harcama yeri. Boss'a ilk ulaşıldığında ağaç %78–83 dolu ve kalanı sonraki seferlerde tükeniyor: yeni düğümler mi, ikinci biyom mu, başka bir harcama yolu mu?

**GDD'nin Faz 2'ye bıraktıkları**

5. Sefer içi skill'ler (§12): eski 12 skill yağa ve Fener Parlaması'na bağlıydı; tık savaşına göre yeniden tasarlanacak.
6. Event'ler (§11): tur yapısına göre yeniden tasarlanacak. Dördüncü bir oda kartı mı, turlar arası olay mı?
7. İkinci biyom, Kömür Madenleri, ve Kör Madenci (§9): kapsamı ve Faz 2'ye girip girmeyeceği.

**Faz 1'de ortaya çıkanlar**

8. Boss'a kadar ~40 sefer ve ~1,3 saat, içerik tek biyomken gerçek oyuncuya uzun geliyor mu? 25–35. seferler arasında ilerleme yavaşlıyor (yeni oyuncu 10 seferde ~16. turdan ~19,5. tura çıkıyor).
9. Ore ilk 10 seferde sınırlayıcı değil; Demirci'yi gold sınırlıyor. Maden seçimi yeterince anlamlı mı?
10. Reklam noktaları (§16) hangi fazda eklenecek? Reklam SDK'sı yeni paket demek; ayrıca onay gerekir.

## 5. Önerilen sıra

1. APK'yı telefona yükle, bölüm 3'teki cihaz listesini dolaş ve 10 dakika oyna.
2. Faz 1 kapısına karar ver.
3. Geçilirse: safe area ve garanti kuralı küçük bir görev olarak kapatılsın; ardından Faz 2 kapsamı yazılsın.
