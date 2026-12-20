# Last Lantern — Oyun Tasarım Dokümanı (GDD)

Sürüm: 0.2 · Tarih: 2026-12-21 · Durum: Roguelite yapısı onaylandı (spec 1.3)

> Bu doküman ajanların ve geliştiricinin tek referansıdır. Buradaki sayılar başlangıç değerleridir; hepsi ScriptableObject'te tutulur ve testlere göre değişir. Koda sabit sayı yazılmaz.
>
> Ekonomi sayıları `tools/sim/roguelite_sim.py` simülasyonuyla ayarlandı (bkz. bölüm 15).

---

## 1. Tek cümlede oyun

Karanlığa gömülmüş bir dünyada son fenerci olarak her turda üç kapıdan birini seçip 30 tur sonundaki boss'a ulaşmaya çalıştığın, topladığın gold ve ore ile her seferden sonra kalıcı olarak güçlendiğin, tek parmakla oynanan bir mobil roguelite.

## 2. Temel bilgiler

| Alan | Değer |
| --- | --- |
| Platform | Android + iOS |
| Ekran | Dikey (portrait), tek elle oynanır |
| Görünüm | 2.5D birinci şahıs; low-poly 3D ortam, pixel art billboard sprite'lar |
| Tür | Incremental dungeon crawler, roguelite |
| Sefer süresi | 3–5 dakika |
| Hedef kitle | Kısa oturumlarla ilerleme hissi seven mobil oyuncular |
| İş modeli | Ücretsiz + ödüllü reklam + reklamsız paket / kozmetik IAP |

## 3. Hikâye ve dünya

- Yıllar önce güneş söndü. Ölü güneş yerin dibine düştü ve ışığı emmeye başladı. Bu varlığa **Sönmüş Güneş** denir; dünyayı saran karanlık ondan yayılır.
- Işığı hâlâ yanan tek yer **Köz** adlı küçük kasabadır.
- Oyuncu, Köz'ün **Son Fenerci**sidir. Görevi karanlığa inip Sönmüş Güneş'i yok etmek ve ışığı geri getirmektir.
- Her başarılı seferde Köz biraz daha aydınlanır: kasaba ekranında yeni lambalar yanar, yeni binalar açılır. İlerleme gözle görülür.

Ton: hüzünlü ama umutlu. Karanlık ortam, sıcak fener ışığı. Korku değil, gerilim.

## 4. Çekirdek döngü

1. **Köz'de hazırlan:** Kandil Ağacı'nı (gold) ve Demirci'de kılıç ile zırhı (gold + ore) geliştir, sefere çık.
2. **Tur seç:** Her turda üç oda kartından birine dokun: Savaş, Maden veya Sandık.
3. **Oyna:** Savaşta düşmanlara dokunarak vur, kaydırarak kaç. Madende damarları kaz. Sandıkta ibreyi doğru anda durdur.
4. **Hayatta kal:** HP zamanla azalmaz; yalnızca hasarla düşer. İksir ve kamp iyileştirir.
5. **Boss:** 29. turda kampta dinlen, 30. turda biyom boss'unu yen.
6. **Dön:** Ölsen de kazansan da topladığın gold ve ore seninle gelir; kalıcı olarak güçlen.
7. Tekrar sefere çık.

Hedef his: "Bir sefer daha atarsam boss'u geçerim."

## 5. Kaynaklar

| Kaynak | Ne işe yarar | Nereden gelir | Sefer sonunda |
| --- | --- | --- | --- |
| **HP** | Can. 0 olunca sefer biter | Başlangıçta dolu; iksir, kamp, Kandil Ağacı | Sıfırlanır |
| **Gold** | Kandil Ağacı ve ekipman | Düşman öldürmek, sandık, boss | Hepsi korunur (ölsen de) |
| **Ore** | Ekipman (kılıç, zırh) | Maden, sandık, boss | Hepsi korunur (ölsen de) |
| **HP iksiri** | Sefer içinde iyileşme | Sandık, Kandil Ağacı | Sıfırlanır |

Ölünce gold ve ore kaybedilmez; bu, incremental türün "her sefer ilerletir" hissi için şart. Seferde kaybedilebilecek tek gold, Fener Hırsızı'nın çalıp kaçırdığıdır. Kıvılcım ve Kehribar kalktı.

## 6. HP sistemi

| Parametre | Başlangıç değeri |
| --- | --- |
| Maksimum HP | 120 |
| Zamanla azalma | Yok |
| HP iksiri | Maksimum HP'nin %30'u kadar iyileştirir; envanterde en fazla 3 |
| Düşük HP uyarısı | HP %20'nin altında ekran kenarında vinyet ve titreme |
| Fener ışığı | HP %100'de tam yarıçap; %100–20 arası lineer daralır; %20'nin altında tam yarıçapın %35'i |

- Hasar zırh oranında azalır.
- **Fener ışığı yalnızca görseldir:** HP düştükçe ışık alanı daralır, ama oynanışa (hasar, isabet, görünürlük kuralı) etkisi yoktur. Karanlık ve sıcak fener ışığı oyunun ana görsel öğesi olarak kalır.
- Yağ sistemi ve Fener Parlaması kalktı.

## 7. Kontroller ve savaş

| Eylem | Giriş | Değerler |
| --- | --- | --- |
| **Tık saldırısı** | Düşmana dokun | Kılıç hasarı × Kandil Ağacı çarpanı; kritik şansı varsa ×2 |
| **Oto-atak** | Yok (otomatik) | Başta kapalı; Kandil Ağacı'ndaki "Fener Ruhu" düğümüyle açılır |
| **Kaçınma** | Sağa/sola kaydır (yalnızca kaydırma) | 0,4 sn hasar almaz; 1,5 sn bekleme |
| Oda seçimi | Karta dokun | Her turun başında |
| İksir | İksir düğmesine dokun | Sefer envanterinden |

- Düşmanların güçlü saldırıları önceden belli olur (telegraph): sprite parlar, 0,8 sn sonra vurur. Oyuncunun beceri anı burası: doğru zamanda kaçınma.
- Kamera birinci şahıs, sabit yükseklik. Oda seçilince kahraman kısa bir yürüyüşle odaya girer.
- Savaş zorluğu tur numarasıyla artar: düşmanların HP'si, hasarı ve sayısı büyür (bkz. bölüm 10).

## 8. Sefer yapısı

Her sefer tek biyomdur ve **30 tur** sürer.

| Tur | İçerik |
| --- | --- |
| 1–28 | Seed'li 3 oda seçeneği: **Savaş**, **Maden**, **Sandık**. Her teklifte en az 1 Savaş, en fazla 1 Maden. Oyuncu birine dokunur. |
| 29 | **Kamp** (garantili): HP tamamen dolar |
| 30 | **Boss** |

| Oda | Açıklama |
| --- | --- |
| **Savaş** | Düşmanlar gelir; hepsi ölünce tur biter. Ölen düşman gold düşürür. Kart, düşman sayısını ve elite varsa işaretini gösterir. |
| **Maden** | Ekranda bir ore kayası. Yalnızca parlayan damar bölgelerine dokununca ore çıkar. Süre 6 sn. |
| **Sandık** | Zamanlama mini oyunu, tek deneme: gidip gelen ibreyi yeşil bölgede durdur. Başarılıysa sandık açılır: gold, ore veya HP iksiri. Ortadaki mükemmel bölge ödülü ikiye katlar. Iskada ödülün %25'i verilir. |

- Teklif kuralı: 1. kart her zaman Savaş; 2. ve 3. kart ağırlıkla çekilir (Savaş 50, Maden 25, Sandık 25; Maden bir kez çıktıysa havuzdan çıkar); kartlar karıştırılır.
- Teklifler ve oda içerikleri seed'lidir: aynı seed aynı seferi üretir (test için önemli).

| Maden | Değer |
| --- | --- |
| Süre | 6 sn |
| Damar sayısı | 3–5 |
| Damar dayanıklılığı | 12 (kazma gücü 3: damar başına 4 dokunuş) |
| Ore / damar | 1 + ⌊tur / 10⌋ |

| Sandık | Değer |
| --- | --- |
| İbre | 1,2 sn'de bir gidiş-geliş |
| Yeşil / mükemmel bölge | Yayın %25'i / %6'sı |
| Ödül ağırlıkları | Gold 50, Ore 30, İksir 20 |
| Ödül miktarı | Gold: 10 + 3·tur · Ore: 2 + ⌊tur / 7⌋ · İksir: 1 |
| Mükemmel / ıska | ×2 / ×0,25 (ıskada iksir çıkmaz) |
- Tam sefer hedefi 3–5 dakika.

## 9. Biyomlar ve boss'lar

| # | Biyom | Boss | Açılma koşulu | MVP'de |
| --- | --- | --- | --- | --- |
| 1 | Sisli Bataklık | Bataklık Bekçisi | Başlangıç | Var |
| 2 | Kömür Madenleri | Kör Madenci | Bataklık Bekçisi'ni yen | Yok |
| 3 | Donmuş Katedral | Sönmüş Güneş (final) | Kör Madenci'yi yen | Yok |

## 10. Düşmanlar (Biyom 1: Sisli Bataklık)

Tablodaki HP, hasar ve saldırı hızı 1. turun değerleridir. Sonraki turlarda:

- Düşman HP'si tur seviyesi başına +%7, hasarı +%5, gold ödülü tur başına +%5 artar.
- **Tur seviyesi:** İlk 8 turda yarı hızda ilerler (1. tur 0, 8. tur 3,5), sonra her tur +1.
- Fener Hırsızı 5. turdan itibaren savaş odalarının %20'sinde çıkar.

| Turlar | Düşman sayısı | Doğma aralığı | Havuz (ağırlık) |
| --- | --- | --- | --- |
| 1–8 | 2–3 | 2,5 sn | Sülük 4, Kurt 1 |
| 9–14 | 3–4 | 2,2 sn | Sülük 4, Kurt 2, Golem 1 |
| 15–21 | 4–5 | 1,5 sn | Sülük 2, Kurt 2, Golem 1 |
| 22–28 | 5–6 | 1,2 sn | Sülük 2, Kurt 3, Golem 2 |

| Düşman | Rol | HP | Hasar | Saldırı hızı | Gold | Özellik |
| --- | --- | --- | --- | --- | --- | --- |
| Sis Sülüğü | Sürü, zayıf | 20 | 3 | 1,0/sn | 3 | Gruplar halinde gelir |
| Bataklık Kurdu | Hızlı | 45 | 6 | 1,2/sn | 6 | Arka arkaya iki ısırık |
| Çamur Golemi | Tank | 120 | 12 | 0,5/sn | 12 | Güçlü vuruşu telegraph'lı, kaçınılabilir |
| Fener Hırsızı | Elite | 60 | 4 | 1,0/sn | 18 | Vurunca sefer gold'unun %20'sini çalar ve kaçar; 5 sn içinde (kaçmadan) öldürülürse gold geri gelir |

### Boss: Bataklık Bekçisi

| Parametre | Değer |
| --- | --- |
| HP | 4.000 |
| Normal vuruş | 20 hasar, 1,2 sn'de bir |
| Çamur dalgası | 45 hasar, telegraph'lı, kaçınılabilir |
| Ödül | 150 gold + 10 ore |

- **Faz 1 (HP %100–60):** Normal vuruş + 6 sn'de bir çamur dalgası.
- **Faz 2 (HP %60–25):** 2 Sis Sülüğü çağırır, çamur dalgası 4 sn'de bir.
- **Faz 3 (HP %25–0):** Öfkelenir: saldırı hızı ×1,5 ve fenerin ışığını geçici olarak %50 daraltır (yalnızca görsel).

## 11. Event'ler ve mini oyunlar

> **Faz 2'de yeniden tasarlanacak.** Faz 1'de event yok.

Mini oyunlar Maden ve Sandık odalarıdır (bölüm 8). Eski event'ler (Fısıldayan Kuyu, Fener Tamircisi, Kayıp Ruh) yağa bağlıydı; Faz 2'de tur yapısına göre yeniden tasarlanacak.

## 12. Sefer içi skill'ler

> **Faz 2'de yeniden tasarlanacak.** Faz 1'de sefer içi skill yok.

Eski 12 skill'in çoğu yağ ve Fener Parlaması'na bağlıydı; Faz 2'de tık savaşına göre yeniden tasarlanacak.

## 13. Kalıcı ilerleme

### Kandil Ağacı (gold)

Köz'deki **Kandil Ustası** binasından açılır. Faz 1'de 10 düğüm, üç dal; tamamı 34 seviye, 5.400 gold.

| Düğüm | Dal | Etki / seviye | Maks | Maliyet (gold) | Gereksinim |
| --- | --- | --- | --- | --- | --- |
| Keskin Bilek | Savaş | Tık hasarı +%10 | 5 | 30, 60, 100, 160, 250 | — |
| Kritik Göz | Savaş | Kritik şansı +%5 (×2 hasar) | 4 | 60, 120, 200, 320 | Keskin Bilek 1 |
| Fener Ruhu | Savaş | Oto-atak açılır: en yakın düşmana 1 vuruş/sn, tık hasarının %40 → %60 → %80'i | 3 | 150, 300, 500 | Keskin Bilek 2 |
| Sağlam Beden | Dayanıklılık | Maks HP +15 | 5 | 30, 60, 100, 160, 250 | — |
| Nefes | Dayanıklılık | Her tur sonunda +2 HP | 3 | 80, 160, 300 | Sağlam Beden 1 |
| Çevik Adım | Dayanıklılık | Kaçınma bekleme süresi −0,3 sn | 2 | 60, 150 | Sağlam Beden 1 |
| Erzak | Dayanıklılık | Sefere +1 iksirle başla | 2 | 100, 250 | Sağlam Beden 2 |
| Altın Avcısı | Zenginlik | Gold kazancı +%10 | 5 | 40, 80, 140, 220, 340 | — |
| Kazma Ustası | Zenginlik | Kazma gücü +1 | 3 | 50, 120, 250 | Altın Avcısı 1 |
| Sandık Gözü | Zenginlik | Sandık yeşil bölgesi +%20 genişler | 2 | 60, 150 | Altın Avcısı 1 |

### Demirci (gold + ore)

| Ekipman | Etki | Maliyet |
| --- | --- | --- |
| Kılıç | Tık hasarı 6 + 4·seviye (maks 15. seviye) | Seviye n → n+1: 30·1,45ⁿ gold + 3·1,35ⁿ ore |
| Zırh | Alınan hasar −%5·seviye (maks 10. seviye, %50) | Aynı formül |

İlk seviyeler: 30 gold + 3 ore, 44 + 4, 63 + 5, 91 + 7, 133 + 10 … 10. seviye 1.233 gold + 60 ore.

Ölünce gold, ore, Kandil Ağacı ve ekipman seviyeleri korunur. Sefer içinde bulunan geçici şeyler (HP, iksirler) sıfırlanır.

## 14. Köz (kamp ekranı)

Dikey ekranda kasabanın tek bir görünümü. Binalar dokunulabilir.

| Bina | İşlev | Açılış |
| --- | --- | --- |
| Kandil Ustası | Kandil Ağacı (skill tree) | Başlangıç |
| Sefer Kapısı | Biyom seçip sefere çık | Başlangıç |
| Demirci | Kılıç ve zırh (gold + ore) | Başlangıç |
| Fısıltı Kuyusu | Günlük görev, event koleksiyonu | Faz 3 |

Görsel ilerleme: her boss yenildiğinde ve Kandil Ağacı'nda her 5 seviyede kasabada yeni bir lamba yanar.

## 15. Denge hedefleri

| Metrik | Hedef |
| --- | --- |
| İlk sefer | Yeni oyuncu ortalama 12–15. turda ölür, yaklaşık 2 dakika |
| Boss'a ilk ulaşma | 4–6. sefer |
| İlk boss | 8–12. seferde yenilebilir |
| Sefer süresi | 3–5 dakika (tam sefer) |
| Kazanma oranı (Kandil Ağacı boş) | %0–5 |
| Kazanma oranı (Faz 1 ağacı tam) | %60–75 |

Bot simülasyonu yeni ve becerikli oyuncu profilleriyle bu oranları ölçer ve rapor eder (`tools/sim/roguelite_sim.py`; oyun içinde C# `BalanceSimulation`).

Son ölçüm (200 seed, yeni oyuncu): ilk sefer ortalama 13,4. tur ve ~109 sn; boss'a ilk ulaşma ortalama 4,9. sefer; boss'u ilk yenme ortalama 8,7. sefer (%10–90: 8–10); tam sefer ~4 dk.

## 16. Monetizasyon noktaları

- Ölünce: "Reklam izle, HP'nin %40'ıyla devam et" (sefer başına 1 kez).
- Sefer sonunda: "Reklam izle, seferde kazandığın gold'u 2 katına çıkar".
- IAP: reklamsız paket (yukarıdaki ödüller reklamsız verilir), kozmetik fener görünümleri.
- Zorla gösterilen (interstitial) reklam yok.

## 17. Faz 1 (gri kutu prototip) kapsamı

Faz 1'de **sadece** şunlar yapılır, görseller placeholder (renkli kutu/küre) olur:

- [x] Birinci şahıs kamera, dikey ekran (Görev 1.1)
- [x] 4 düşman tipi, telegraph, kaçınma (Görev 1.2)
- [ ] 30 turlu sefer: 3 kartlık seed'li oda teklifi, 29. tur kamp, 30. tur boss
- [ ] HP sistemi ve HP iksiri; tık saldırısı, kritik, kaydırarak kaçınma
- [ ] Tura göre artan savaş zorluğu; Fener Hırsızı gold çalar
- [ ] Maden ve Sandık odaları
- [ ] Bataklık Bekçisi (3 fazıyla)
- [ ] Ölüm / zafer ekranı, Köz'e dönüş (Hub sahnesi)
- [ ] Kandil Ağacı (10 düğüm) ve Demirci (kılıç, zırh)
- [ ] Kayıt sistemi (yerel): gold, ore, ağaç ve ekipman seviyeleri
- [ ] Bot oyuncu + seed'li simülasyon ve denge raporu

Faz 1 kapısı: **10 dakika oynayınca tekrar oynamak istiyor musun?** Hayırsa asset üretimine geçilmez, döngü düzeltilir.

## 18. Açık sorular

- Kahramanın görünüşü (yaş, cinsiyet, kıyafet) stil rehberiyle birlikte kararlaştırılacak.
- Sefer içinde geri dönüş (erken çıkış, topladığını koru) olsun mu? Faz 1 testinden sonra karar.
- Günlük görev / giriş ödülü sistemi gerekli mi? Soft launch verisine göre karar.
- **Kandil Ağacı erken doluyor:** Simülasyonda yeni oyuncu ağacın tamamını 9–10. seferde alıyor; sonrasında gold'un harcanacak yeri kalmıyor ve darboğaz yalnızca ore oluyor. Faz 2'de yeni düğümler, ikinci biyom ya da başka bir gold harcama yolu gerekecek.
