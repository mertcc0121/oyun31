# Last Lantern — Oyun Tasarım Dokümanı (GDD)

Sürüm: 0.1 · Tarih: 2026-12-20 · Durum: Faz 1 (gri kutu prototip) için hazır

> Bu doküman ajanların ve geliştiricinin tek referansıdır. Buradaki sayılar başlangıç değerleridir; hepsi ScriptableObject'te tutulur ve testlere göre değişir. Koda sabit sayı yazılmaz.

---

## 1. Tek cümlede oyun

Karanlığa gömülmüş bir dünyada son fenerci olarak, fenerinin yağı bitmeden boss'a ulaşmaya çalıştığın, her seferden sonra biraz daha güçlenip tekrar karanlığa daldığın, tek parmakla oynanan bir mobil roguelite.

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

1. **Köz'de hazırlan:** Skill tree'yi geliştir, sefere çık.
2. **Sefer:** Fenerini yak, karanlığa in. Kahraman otomatik ilerler ve otomatik savaşır.
3. **Yağ akar:** Yağ (can) zamanla azalır, düşman vurunca da azalır. Yağ azaldıkça ışık alanı daralır.
4. **Güçlen:** Savaş odalarından sonra 3 skill'den birini seç. Event'lere gir, risk al.
5. **Boss:** Yağın bitmeden biyomun sonundaki boss'u yen.
6. **Dön:** Ölsen de kazansan da topladığın Kıvılcım'la Köz'e dön, kalıcı olarak güçlen.
7. Tekrar sefere çık.

Hedef his: "Bir sefer daha atarsam boss'u geçerim."

## 5. Kaynaklar

| Kaynak | Ne işe yarar | Nereden gelir | Sefer sonunda |
| --- | --- | --- | --- |
| **Yağ** | Can. 0 olunca sefer biter | Başlangıçta dolu; yağ şişeleri, bazı skill'ler | Sıfırlanır |
| **Kıvılcım** | Kalıcı skill tree birimi | Düşman öldürmek, event ödülleri | Hepsi korunur (ölsen de) |
| **Kehribar** | Büyük skill tree düğümleri, biyom kilitleri | Elite düşman, boss | Hepsi korunur |

Ölünce Kıvılcım kaybedilmez; bu, incremental türün "her sefer ilerletir" hissi için şart. Boss'u yenmek ekstra Kıvılcım ve Kehribar verir.

## 6. Yağ (can) sistemi

| Parametre | Başlangıç değeri |
| --- | --- |
| Maksimum yağ | 100 |
| Zamanla akma | 0,4 / saniye (hasar almadan yaklaşık 250 sn = ~4 dk) |
| Yağ şişesi | +15 yağ |
| Işık alanı | Yağ %100'de tam yarıçap; %20'nin altında minimum yarıçap (tam yarıçapın %35'i) |

- Işık alanı yağa göre lineer daralır; %20'nin altında ekran kenarları titrer (uyarı).
- Yağ barı ekranda ince bir çizgi olarak durur ama asıl gösterge ışık alanıdır.
- Hasar doğrudan yağdan düşer; ayrı bir HP yoktur.

## 7. Kontroller ve savaş

Savaş **yarı otomatik**tir. Kahraman kendi kendine ilerler ve en yakın düşmana otomatik vurur.

| Eylem | Giriş | Değerler |
| --- | --- | --- |
| Otomatik saldırı | Yok (otomatik) | 10 hasar, saniyede 1 vuruş |
| **Fener Parlaması** | Ekrana dokun | Önündeki koni alandaki düşmanlara 15 hasar + 1,5 sn sersemletme; 8 sn bekleme |
| **Kaçınma** | Sağa/sola kaydır | 0,4 sn hasar almaz; 1,5 sn bekleme |
| Yol / event seçimi | Butona dokun | Kavşaklarda ve event'lerde |

- Düşmanların güçlü saldırıları önceden belli olur (telegraph): sprite parlar, 0,8 sn sonra vurur. Oyuncunun beceri anı burası: doğru zamanda kaçınma.
- Kamera birinci şahıs, sabit yükseklik. Kahraman koridorda ileri yürür; düşman gelince durur ve savaşır.

## 8. Sefer yapısı

MVP'de her sefer tek biyomdur ve 8 odadan oluşur. Her oda yaklaşık 20–30 saniye.

| Sıra | Oda tipi | Açıklama |
| --- | --- | --- |
| 1 | Savaş | 2–3 zayıf düşman |
| 2 | Savaş | 3–4 düşman, karışık |
| 3 | Event | Rastgele event (bkz. bölüm 11) |
| 4 | Kavşak | İki yoldan birini seç: "Tehlikeli" (elite + iyi ödül) veya "Güvenli" (savaş + yağ şişesi) |
| 5 | Savaş veya Elite | Kavşak seçimine göre |
| 6 | Savaş | 4–5 düşman |
| 7 | Sığınak | Seç: +30 yağ VEYA ekstra skill seçimi |
| 8 | Boss | Biyom boss'u |

- Her savaş odasından sonra **3 skill'den 1 seç** ekranı gelir.
- Odalar sabit sırada, içerikleri rastgele (seed'li; aynı seed aynı seferi üretir, test için önemli).

## 9. Biyomlar ve boss'lar

| # | Biyom | Boss | Açılma koşulu | MVP'de |
| --- | --- | --- | --- | --- |
| 1 | Sisli Bataklık | Bataklık Bekçisi | Başlangıç | Var |
| 2 | Kömür Madenleri | Kör Madenci | Bataklık Bekçisi'ni yen | Yok |
| 3 | Donmuş Katedral | Sönmüş Güneş (final) | Kör Madenci'yi yen | Yok |

## 10. Düşmanlar (Biyom 1: Sisli Bataklık)

| Düşman | Rol | Yağ hasarı (HP) | Hasar | Saldırı hızı | Kıvılcım | Özellik |
| --- | --- | --- | --- | --- | --- | --- |
| Sis Sülüğü | Sürü, zayıf | 20 | 3 | 1,0/sn | 1 | Gruplar halinde gelir |
| Bataklık Kurdu | Hızlı | 45 | 6 | 1,2/sn | 3 | Arka arkaya iki ısırık |
| Çamur Golemi | Tank | 120 | 12 | 0,5/sn | 6 | Güçlü vuruşu telegraph'lı, kaçınılabilir |
| Fener Hırsızı | Elite | 60 | 4 | 1,0/sn | 10 + 1 Kehribar | Vurunca 10 yağ çalar ve kaçar; 5 sn içinde öldürülürse yağı geri verir |

### Boss: Bataklık Bekçisi

| Parametre | Değer |
| --- | --- |
| HP | 800 |
| Ödül | 60 Kıvılcım + 3 Kehribar |

- **Faz 1 (HP %100–60):** Normal vuruş (10 hasar) + 6 sn'de bir telegraph'lı çamur dalgası (20 hasar, kaçınılabilir).
- **Faz 2 (HP %60–25):** 2 Sis Sülüğü çağırır, çamur dalgası 4 sn'de bir.
- **Faz 3 (HP %25–0):** Fenerin ışığını söndürmeye çalışır: ışık alanı geçici olarak %50 daralır; Fener Parlaması bu fazda boss'a 2 kat hasar verir.

## 11. Event'ler ve mini oyunlar (MVP: 3 event)

| Event | Tip | Başarı | Başarısızlık |
| --- | --- | --- | --- |
| **Fısıldayan Kuyu** | Risk-ödül seçimi | "Kuyuya 20 yağ dök": rastgele nadir skill | "Geç": hiçbir şey olmaz |
| **Fener Tamircisi** | Zamanlama mini oyunu: dönen ibre yeşil alana gelince dokun (3 deneme) | 3/3: +%10 maksimum yağ (sefer boyunca); 2/3: +20 yağ | 0–1/3: −10 yağ |
| **Kayıp Ruh** | Hafıza mini oyunu: 4 fener sırayla yanar, aynı sırayla dokun | Doğruysa: 25 Kıvılcım | Yanlışsa: bir sonraki savaş odasında +2 düşman |

Mini oyunlar en fazla 10–15 saniye sürer.

## 12. Sefer içi skill'ler (MVP: 12 skill)

Her savaş odasından sonra 3 rastgele skill sunulur, oyuncu 1 tane seçer. Aynı skill tekrar gelirse seviyesi artar (en fazla 3).

| Skill | Etki (seviye 1) | Nadirlik |
| --- | --- | --- |
| Keskin Alev | Otomatik saldırı hasarı +%25 | Sıradan |
| Hızlı El | Saldırı hızı +%20 | Sıradan |
| Kalın Fitil | Yağ akma hızı −%15 | Sıradan |
| Sağlam Cam | Alınan hasar −%15 | Sıradan |
| Parlak Çekirdek | Fener Parlaması hasarı +%50 | Sıradan |
| Çabuk Ayak | Kaçınma bekleme süresi −%30 | Sıradan |
| Yağ Avcısı | Öldürülen her düşman %10 ihtimalle yağ şişesi düşürür | Nadir |
| Kıvılcım Saçan | Öldürmelerden +%30 Kıvılcım | Nadir |
| Yansıyan Işık | Kusursuz kaçınma (son 0,2 sn) Fener Parlaması'nı hemen yeniler | Nadir |
| Yanan İz | Düşmanlar vurulunca 3 sn boyunca saniyede 2 yanma hasarı alır | Nadir |
| İkinci Fitil | Yağ 0'a düştüğünde bir kez 25 yağla geri dön | Efsanevi |
| Güneş Parçası | Fener Parlaması tüm odadaki düşmanları etkiler | Efsanevi |

Nadirlik ağırlıkları: Sıradan %70, Nadir %25, Efsanevi %5.

## 13. Kalıcı ilerleme: Kandil Ağacı (skill tree)

Köz'deki **Kandil Ustası** binasından açılır. Faz 1'de 5 düğüm, Faz 2'de 25–30 düğüm.

### Faz 1 düğümleri

| Düğüm | Etki | Maliyet (seviye başı) | Maks. seviye |
| --- | --- | --- | --- |
| Büyük Hazne | Maksimum yağ +10 | 20, 40, 80, 160, 320 Kıvılcım | 5 |
| Kalın Duvar | Yağ akma hızı −%5 | 25, 50, 100, 200, 400 Kıvılcım | 5 |
| Keskin Demir | Saldırı hasarı +2 | 20, 40, 80, 160, 320 Kıvılcım | 5 |
| Parlak Cam | Fener Parlaması bekleme −0,5 sn | 30, 60, 120 Kıvılcım | 3 |
| Fazladan Seçenek | Skill seçiminde 3 yerine 4 seçenek | 5 Kehribar | 1 |

### Faz 2'de eklenecek dallar (taslak)

- **Ateş dalı:** saldırı, yanma, Fener Parlaması.
- **Yağ dalı:** maksimum yağ, akma hızı, yağ şişesi şansı.
- **Gölge dalı:** kaçınma, kritik vuruş, event ödülleri.
- **Kasaba dalı:** Kıvılcım kazancı, başlangıç skill'i, sefer başı bonus.

## 14. Köz (kamp ekranı)

Dikey ekranda kasabanın tek bir görünümü. Binalar dokunulabilir.

| Bina | İşlev | Açılış |
| --- | --- | --- |
| Kandil Ustası | Kandil Ağacı (skill tree) | Başlangıç |
| Sefer Kapısı | Biyom seçip sefere çık | Başlangıç |
| Demirci | Ekipman (fener, eldiven, pelerin) | Faz 2 |
| Fısıltı Kuyusu | Günlük görev, event koleksiyonu | Faz 3 |

Görsel ilerleme: her boss yenildiğinde ve Kandil Ağacı'nda her 5 seviyede kasabada yeni bir lamba yanar.

## 15. Denge hedefleri

| Metrik | Hedef |
| --- | --- |
| İlk sefer | Oyuncu büyük ihtimalle 5–6. odada ölür |
| İlk boss | 8–12. seferde yenilebilir |
| Sefer süresi | 3–5 dakika |
| Kazanma oranı (Kandil Ağacı boş) | %0–5 |
| Kazanma oranı (Faz 1 ağacı tam) | %60–75 |

Bot simülasyonu (Faz 1) bu oranları 1000 sefer üzerinden ölçer ve rapor eder.

## 16. Monetizasyon noktaları

- Ölünce: "Reklam izle, 40 yağla devam et" (sefer başına 1 kez).
- Sefer sonunda: "Reklam izle, Kıvılcım'ı 2 katına çıkar".
- IAP: reklamsız paket (yukarıdaki ödüller reklamsız verilir), kozmetik fener görünümleri.
- Zorla gösterilen (interstitial) reklam yok.

## 17. Faz 1 (gri kutu prototip) kapsamı

Faz 1'de **sadece** şunlar yapılır, görseller placeholder (renkli kutu/küre) olur:

- [ ] Birinci şahıs kamera, koridorda otomatik ilerleme, dikey ekran
- [ ] Yağ sistemi: zamanla akma, hasar, yağ şişesi, yağa göre daralan ışık alanı
- [ ] Otomatik saldırı, Fener Parlaması (dokun), kaçınma (kaydır)
- [ ] 4 düşman tipi + Bataklık Bekçisi (3 fazıyla)
- [ ] 8 odalı sefer yapısı (seed'li rastgele içerik)
- [ ] 12 skill + 3'ten 1 seçim ekranı
- [ ] 1 event: Fısıldayan Kuyu (mini oyunlar Faz 2'de)
- [ ] Ölüm / zafer ekranı, Köz'e dönüş
- [ ] Kandil Ağacı: 5 düğüm, Kıvılcım ve Kehribar
- [ ] Kayıt sistemi (yerel): Kıvılcım, Kehribar, ağaç seviyeleri
- [ ] Bot oyuncu + 1000 sefer simülasyonu ve kazanma oranı raporu

Faz 1 kapısı: **10 dakika oynayınca tekrar oynamak istiyor musun?** Hayırsa asset üretimine geçilmez, döngü düzeltilir.

## 18. Açık sorular

- Kahramanın görünüşü (yaş, cinsiyet, kıyafet) stil rehberiyle birlikte kararlaştırılacak.
- Sefer içinde geri dönüş (erken çıkış, topladığını koru) olsun mu? Faz 1 testinden sonra karar.
- Günlük görev / giriş ödülü sistemi gerekli mi? Soft launch verisine göre karar.
