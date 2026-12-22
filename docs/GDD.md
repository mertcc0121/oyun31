# Last Lantern — Oyun Tasarım Dokümanı (GDD)

Sürüm: 0.3 · Tarih: 2026-12-21 · Durum: HP akması, tık bekleme süresi ve yeni ekonomi onaylandı (spec 1.3 ve 1.3 rev2)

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
| Görünüm | Birinci şahıs; oda başına tek 2D pixel art arka plan, önünde sprite düşman ve objeler, ekranın altında el ve fener (Görev 2.0) |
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
4. **Hayatta kal:** HP sefer boyunca sabit hızla akar ve hasarla da düşer. İksir ve kamp iyileştirir. Sefer, fenerin sönmesine karşı bir yarıştır.
5. **Boss:** 29. turda kampta dinlen, 30. turda biyom boss'unu yen.
6. **Dön:** Ölsen de kazansan da topladığın gold ve ore seninle gelir; kalıcı olarak güçlen.
7. Tekrar sefere çık.

Hedef his: "Bir sefer daha atarsam boss'u geçerim."

## 5. Kaynaklar

| Kaynak | Ne işe yarar | Nereden gelir | Sefer sonunda |
| --- | --- | --- | --- |
| **HP** | Can. Sefer boyunca akar; 0 olunca sefer biter | Başlangıçta dolu; iksir, kamp, Kandil Ağacı | Sıfırlanır |
| **Gold** | Kandil Ağacı ve ekipman | Düşman öldürmek, sandık, boss | Hepsi korunur (ölsen de) |
| **Ore** | Ekipman (kılıç, zırh) | Maden, sandık, boss | Hepsi korunur (ölsen de) |
| **HP iksiri** | Sefer içinde iyileşme | Sandık, Kandil Ağacı | Sıfırlanır |

Ölünce gold ve ore kaybedilmez; bu, incremental türün "her sefer ilerletir" hissi için şart. Seferde kaybedilebilecek tek gold, Fener Hırsızı'nın çalıp kaçırdığıdır. Kıvılcım ve Kehribar kalktı.

## 6. HP sistemi

| Parametre | Başlangıç değeri |
| --- | --- |
| Maksimum HP | 40 (Sağlam Beden ile +10/seviye) |
| HP akması | 1,0 HP/sn (`HealthConfig.hpDrainPerSecond`; Fitil ile en fazla −%30). Savaş, maden, sandık, yürüyüş ve kart seçiminde akar; yalnızca kampta ve menülerde durur |
| HP iksiri | Maksimum HP'nin %30'u kadar iyileştirir; envanterde en fazla 3 |
| Düşük HP uyarısı | HP %20'nin altında ekran kenarında vinyet ve titreme |
| Fener ışığı | HP %100'de tam yarıçap; %100–20 arası lineer daralır; %20'nin altında tam yarıçapın %35'i |

- Hasar zırh oranında azalır. Zırh akmayı azaltmaz; akmayı yalnızca Kandil Ağacı'ndaki Fitil düğümü azaltır.
- Akma da HP'yi 0'a indirebilir; sefer o anda biter.
- **Fener ışığı yalnızca görseldir:** HP düştükçe ışık alanı daralır, ama oynanışa (hasar, isabet, görünürlük kuralı) etkisi yoktur. Karanlık ve sıcak fener ışığı oyunun ana görsel öğesi olarak kalır.
- Yağ sistemi ve Fener Parlaması kalktı.

## 7. Kontroller ve savaş

| Eylem | Giriş | Değerler |
| --- | --- | --- |
| **Tık saldırısı** | Düşmana dokun | Kılıç hasarı × Kandil Ağacı çarpanı; kritik şansı varsa ×2. Her vuruştan sonra 1,5 sn bekleme (Çabuk El ile en az 0,5 sn) |
| **Oto-atak** | Yok (otomatik) | Başta kapalı; Kandil Ağacı'ndaki "Fener Ruhu" düğümüyle açılır. Tık beklemesinden bağımsız çalışır |
| **Kaçınma** | Sağa/sola kaydır (yalnızca kaydırma) | 0,4 sn hasar almaz; 1,5 sn bekleme |
| Oda seçimi | Karta dokun | Her turun başında |
| İksir | İksir düğmesine dokun | Sefer envanterinden |

- Tık bekleme süresi dolarken ekranda dolan bir gösterge vardır. Bekleme sırasında dokunuş hasar vermez ve kuyruğa alınmaz; bunun yerine bekleme çubuğu 0,15 sn titrer ki boşa dokunuş fark edilsin. Maden damarlarına dokunmak bu beklemeye tabi değildir.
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

- **Açılım takvimi:** Oda tipleri ve düşmanlar ilk seferlerde kapalıdır, belirli bir turdan itibaren çıkar: Maden 3. tur, Sandık 5. tur, Bataklık Kurdu 8. tur, Çamur Golemi 14. tur, Fener Hırsızı (elite) 15. tur. Açılmamış oda tipi teklif havuzunda yoktur; 1. ve 2. turda üç kartın üçü de Savaş'tır.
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
| Ödül miktarı | Gold: 6 + 2·tur · Ore: 2 + ⌊tur / 7⌋ · İksir: 1 |
| Mükemmel / ıska | ×2 / ×0,25 (ıskada iksir çıkmaz) |
- Tam sefer hedefi 3–5 dakika.
- **Sefer sonu ödülü:** Ulaşılan tur başına 6 gold; ölsen de verilir.
- **Yükseltme garantisi:** Sefer sonunda gold en ucuz açık yükseltmeye yetmiyorsa ödül o fiyata tamamlanır. İki koşul birlikte aranır:
  - Sefer ölümle ya da boss zaferiyle bitmiştir. "Seferi bitir" ve uygulamanın kapanması garanti vermez; normal kazanç yine bankaya geçer.
  - Ulaşılan tur, oyuncunun önceki en iyi turunun en fazla 1 gerisindedir (en iyi tur 10 ise 9 ve üstü). İlk seferde en iyi tur olmadığı için bu koşul aranmaz.

  Garanti devreye girince sefer sonu panelinde ayrı satır olarak görünür ("Kandil bonusu +X gold"); sessizce eklenmez. İşlemediğinde satır görünmez.
- **Duraklatma:** Sol üstteki düğme ya da uygulamanın arka plana alınması seferi duraklatır; HP akması, düşmanlar ve sayaçlar durur. Oyuncu "Devam" ile sürdürür. "Seferi bitir" seferi hemen sonlandırır: kazanç ve tur ödülü bankaya geçer, yükseltme garantisi işlemez.
- **Yarıda kapanan sefer:** Uygulama arka plana alınınca ya da kapanınca o ana kadarki kazanç, sefer o an "Seferi bitir" ile bitmiş gibi kaydedilir (garanti yok). Oyuncu dönüp devam ederse kazanç iki kez sayılmaz; uygulama kapandıysa sefere kaldığı yerden devam edilmez.

## 9. Biyomlar ve boss'lar

| # | Biyom | Boss | Açılma koşulu | MVP'de |
| --- | --- | --- | --- | --- |
| 1 | Sisli Bataklık | Bataklık Bekçisi | Başlangıç | Var |
| 2 | Kömür Madenleri | Kör Madenci | Bataklık Bekçisi'ni yen | Yok |
| 3 | Donmuş Katedral | Sönmüş Güneş (final) | Kör Madenci'yi yen | Yok |

## 10. Düşmanlar (Biyom 1: Sisli Bataklık)

Tablodaki HP, hasar ve saldırı hızı 1. turun değerleridir. Sonraki turlarda:

- Düşman HP'si tur seviyesi başına +%14, hasarı +%11, gold ödülü tur başına +%5 artar.
- **Tur seviyesi:** İlk 8 turda yarı hızda ilerler (1. tur 0, 8. tur 3,5), sonra her tur +1.
- Fener Hırsızı açıldığı turdan itibaren (bkz. açılım takvimi, bölüm 8) savaş odalarının %20'sinde çıkar.

| Turlar | Düşman sayısı | Doğma aralığı | Havuz (ağırlık) |
| --- | --- | --- | --- |
| 1 | 1 | — | Sülük |
| 2–4 | 2 | 5,0 sn | Sülük |
| 5–10 | 2–3 | 2,5 sn | Sülük 4, Kurt 2 (8. turdan) |
| 11–16 | 3–4 | 2,0 sn | Sülük 4, Kurt 2, Golem 1 (14. turdan) |
| 17–22 | 4–5 | 1,6 sn | Sülük 4, Kurt 2, Golem 1 |
| 23–28 | 5–6 | 1,3 sn | Sülük 4, Kurt 2, Golem 1 |

| Düşman | Rol | HP | Hasar | Saldırı hızı | Gold | Özellik |
| --- | --- | --- | --- | --- | --- | --- |
| Sis Sülüğü | Sürü, zayıf | 20 | 3 | 1,0/sn | 2 | Gruplar halinde gelir |
| Bataklık Kurdu | Hızlı | 45 | 6 | 1,2/sn | 4 | Arka arkaya iki ısırık |
| Çamur Golemi | Tank | 120 | 12 | 0,5/sn | 8 | Güçlü vuruşu telegraph'lı, kaçınılabilir |
| Fener Hırsızı | Elite | 60 | 4 | 1,0/sn | 12 | Vurunca sefer gold'unun %20'sini çalar ve kaçar; 5 sn içinde (kaçmadan) öldürülürse gold geri gelir |

### Boss: Bataklık Bekçisi

| Parametre | Değer |
| --- | --- |
| HP | 2.500 |
| Normal vuruş | 6 hasar, 1,2 sn'de bir |
| Çamur dalgası | 15 hasar, telegraph'lı, kaçınılabilir |
| Ödül | 150 gold + 10 ore |

- **Faz 1 (HP %100–60):** Normal vuruş + 6 sn'de bir çamur dalgası.
- **Faz 2 (HP %60–25):** 2 Sis Sülüğü çağırır, çamur dalgası 4 sn'de bir.
- HP akması boss savaşında da sürer.
- **Faz 3 (HP %25–0):** Öfkelenir: saldırı hızı ×1,5 ve fenerin ışığını geçici olarak %50 daraltır (yalnızca görsel).

Uygulama notları (Görev 1.3d): Çamur dalgası 0,8 sn telegraph'la gelir (Golem'deki gibi); kaydırma penceresi vuruşa denk gelirse dalga tamamen engellenir. Faz 2'de çağırılan Sis Sülükleri boss turunun çarpanıyla güçlenir ve boss ile birlikte saldırır; boss yenilince onlar da can verir. Faz 3'te fener, her çamur dalgasının telegraph'ı boyunca daralır. Ödülün gold'una Altın Avcısı çarpanı uygulanır. Değerler `BossConfig.asset`'tedir.

## 11. Event'ler ve mini oyunlar

> **Faz 2'de yeniden tasarlanacak.** Faz 1'de event yok.

Mini oyunlar Maden ve Sandık odalarıdır (bölüm 8). Eski event'ler (Fısıldayan Kuyu, Fener Tamircisi, Kayıp Ruh) yağa bağlıydı; Faz 2'de tur yapısına göre yeniden tasarlanacak.

## 12. Sefer içi skill'ler

> **Faz 2'de yeniden tasarlanacak.** Faz 1'de sefer içi skill yok.

Eski 12 skill'in çoğu yağ ve Fener Parlaması'na bağlıydı; Faz 2'de tık savaşına göre yeniden tasarlanacak.

## 13. Kalıcı ilerleme

### Kandil Ağacı (gold)

Köz'deki **Kandil Ustası** binasından açılır. Faz 1'de 12 düğüm, üç dal; tamamı 74 seviye ve 30.497 gold. Fiyatlar formülle artar: seviye n'den n+1'e çıkış = taban × büyümeⁿ (yuvarlanmış; yarım değerlerde çift sayıya gider: 10 × 1,85 = 18,5 → 18).

| Düğüm | Dal | Etki / seviye | Maks | Taban | Büyüme | İlk fiyatlar | Gereksinim |
| --- | --- | --- | --- | --- | --- | --- | --- |
| Keskin Bilek | Savaş | Tık hasarı +%10 | 10 | 5 | 1,85 | 5, 9, 17, 32, 59 | — |
| Çabuk El | Savaş | Tık bekleme −0,1 sn (1,5 → 0,5) | 10 | 6 | 1,85 | 6, 11, 21, 38, 70 | — |
| Kritik Göz | Savaş | Kritik şansı +%3 (×2 hasar) | 8 | 32 | 1,85 | 32, 59, 110, 203 | Keskin Bilek 2 |
| Fener Ruhu | Savaş | Oto-atak: en yakın düşmana 1 vuruş/sn, tık hasarının %30 + %10·(sv−1)'i; tık beklemesinden bağımsız | 5 | 450 | 1,8 | 450, 810, 1.458 | Çabuk El 3 |
| Sağlam Beden | Dayanıklılık | Maks HP +10 | 10 | 4 | 1,85 | 4, 7, 14, 25, 47 | — |
| Fitil | Dayanıklılık | HP akması −%10 | 3 | 8 | 2,6 | 8, 21, 54 | — |
| Nefes | Dayanıklılık | Her tur sonunda +2 HP | 5 | 48 | 1,85 | 48, 89, 164 | Sağlam Beden 2 |
| Çevik Adım | Dayanıklılık | Kaçınma bekleme −0,2 sn | 3 | 40 | 1,8 | 40, 72, 130 | Sağlam Beden 1 |
| Erzak | Dayanıklılık | Sefere +1 iksirle başla | 2 | 160 | 2,5 | 160, 400 | Sağlam Beden 4 |
| Altın Avcısı | Zenginlik | Gold kazancı +%10 | 10 | 8 | 1,85 | 8, 15, 27, 51, 94 | — |
| Kazma Ustası | Zenginlik | Kazma gücü +1 | 5 | 20 | 1,7 | 20, 34, 58 | Altın Avcısı 1 |
| Sandık Gözü | Zenginlik | Sandık yeşil bölgesi +%15 genişler | 3 | 32 | 1,8 | 32, 58, 104 | Altın Avcısı 1 |

Fitil 3 seviyede durur (akma en fazla %30 azalır); akma oyunun saati olduğu için tamamen kapanmaz. Ağaç boss'a ulaşmadan dolmamalı (bkz. bölüm 15).

### Demirci (gold + ore)

| Ekipman | Etki | Maks | Fiyat (n → n+1) |
| --- | --- | --- | --- |
| Kılıç | Tık hasarı 6 + 3·seviye | 20 | 10·1,85ⁿ gold + 2·1,3ⁿ ore |
| Zırh | Alınan hasar −%4·seviye (en fazla %40) | 10 | aynı formül |

İlk seviyeler: 10 gold + 2 ore, 18 + 3, 34 + 3, 63 + 4, 117 + 6.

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

Önceki hedefler (ilk sefer 12–15. tur, boss 8–12. sefer) iptal edildi.

| Metrik | Hedef |
| --- | --- |
| İlk sefer | Yeni oyuncu ortalama 2. turda ölür |
| Tur 1–10 arası | Her seferden sonra alınan yükseltmelerle bir sonraki sefer ~1 tur daha ileri |
| Tur 10'dan sonra | ~2 seferde 1 tur |
| Her sefer | Sonrasında en az 1 yükseltme alınabilir; hiçbir sefer boşa gitmez |
| Boss'a (30. tur) ilk ulaşma | ~40–45. sefer (yeni oyuncu), ~25–30. sefer (becerikli oyuncu) |
| Toplam oyun süresi | Boss'a ~1,5 saat; tam sefer 4–5 dk. Uzun vadeli içerik Faz 2'de yeni biyomlarla |
| Kandil Ağacı | Boss'a ulaşmadan dolmaz |

Bot simülasyonu yeni ve becerikli oyuncu profilleriyle bu hedefleri ölçer. İki model var: hızlı tasarım modeli `tools/sim/roguelite_sim.py` (Python) ve oyunun gerçek sınıflarını çalıştıran C# denge simülasyonu (EditMode testleri `BalanceSimulation` ve `BalanceModelTests`, Görev 1.3d). Takılma: aynı turda biten 3+ ardışık sefer işaretlenir.

Son ölçüm (200 seed, yeni oyuncu): ilk sefer ortalama 2,0. tur, 1. turda ölen %0; 10. sefer 10,2. tur, 20. sefer 13,9, 30. sefer 17,9, 40. sefer 23,6; boss'a ilk ulaşma ortalama 43,9. sefer, ilk yenme ~50. sefer; boss'a kadar ~1,6 saat; her seferden sonra en az 1 yükseltme; boss'a ulaşınca ağaç ~%86 dolu; takılma en fazla %16. Ayrıntı: spec 1.3 rev2 §8.

Oyunun gerçek akışıyla aynı ölçüm (C# denge simülasyonu, 200 seed, 2026-12-22): yeni oyuncu boss'a ortalama 40,6. seferde ulaşır, ağaç %83 dolu olur ve ~53. seferden sonra hep kazanır; becerikli oyuncu 27,5. seferde ulaşır, ağaç %78, ~37. seferden sonra hep kazanır. İki model arasındaki farklar spec 1.3 §14'te (1.3d).

## 16. Monetizasyon noktaları

- Ölünce: "Reklam izle, HP'nin %40'ıyla devam et" (sefer başına 1 kez).
- Sefer sonunda: "Reklam izle, seferde kazandığın gold'u 2 katına çıkar".
- IAP: reklamsız paket (yukarıdaki ödüller reklamsız verilir), kozmetik fener görünümleri.
- Zorla gösterilen (interstitial) reklam yok.

## 17. Faz 1 (gri kutu prototip) kapsamı

Faz 1'de **sadece** şunlar yapılır, görseller placeholder (renkli kutu/küre) olur:

- [x] Birinci şahıs kamera, dikey ekran (Görev 1.1)
- [x] 4 düşman tipi, telegraph, kaçınma (Görev 1.2)
- [x] 30 turlu sefer: 3 kartlık seed'li oda teklifi, 29. tur kamp, 30. tur boss yeri (Görev 1.3a)
- [x] HP sistemi; tık saldırısı, kaydırarak kaçınma (Görev 1.3a)
- [x] HP akması, tık bekleme süresi ve göstergesi, açılım takvimi; HP iksiri (Görev 1.3b)
- [x] Tura göre artan savaş zorluğu; Fener Hırsızı gold çalar (Görev 1.3a)
- [x] Maden ve Sandık odaları (Görev 1.3b)
- [x] Bataklık Bekçisi (3 fazıyla) (Görev 1.3d)
- [x] Ölüm / zafer ekranı, Köz'e dönüş (Hub sahnesi) (Görev 1.3c)
- [x] Kandil Ağacı (12 düğüm) ve Demirci (kılıç, zırh) (Görev 1.3c)
- [x] Kayıt sistemi (yerel): gold, ore, ağaç ve ekipman seviyeleri (Görev 1.3c)
- [x] Bot oyuncu + seed'li simülasyon ve denge raporu (oyun içi bot: Görev 1.3c ve 1.3d; C# denge simülasyonu: Görev 1.3d)

Faz 1 kapısı: **10 dakika oynayınca tekrar oynamak istiyor musun?** Hayırsa asset üretimine geçilmez, döngü düzeltilir.

**Geçildi (2026-12-22):** oyun telefonda oynandı; mekanik iyi bulundu, görseller olmadan sarmadığı için Faz 2'ye geçildi.

## 18. Açık sorular

- Kahramanın görünüşü (yaş, cinsiyet, kıyafet) stil rehberiyle birlikte kararlaştırılacak.
- Günlük görev / giriş ödülü sistemi gerekli mi? Soft launch verisine göre karar.
- **Kandil Ağacı erken doluyordu (v0.2):** Eski ekonomide yeni oyuncu ağacın tamamını 9–10. seferde alıyordu. Yeni ekonomide boss'a ulaşınca ağaç ~%86 dolu; boss yenildikten sonra kalan ~%10 birkaç seferde biter ve gold'un harcanacak yeri kalmaz. Faz 2'de yeni düğümler, ikinci biyom ya da başka bir gold harcama yolu gerekecek.
