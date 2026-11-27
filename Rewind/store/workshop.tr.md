**[MaxVolt Mods](https://steamcommunity.com/sharedfiles/filedetails/?id={HUB_ID}) ve başlatma seçeneklerindeki bir satır olmadan mod çalışmaz.** Sadece Rewind'a abone olmak yetmez: Steam "yalnızca bu öge" düğmesini sunar ve o zaman hub kurulmaz.

EM26'da normal kayıt yok. Oyun kendi kendine kaydeder, yedekleriyle de en fazla bir önceki kayda ya da ay başına dönülebilir. Üstelik canlı maçın ortasında oyun çökerse Devam'a basınca düpedüz hükmen yenilgi verilir. Bu beni rahatsız ediyordu, o yüzden Rewind'ı yaptım.

## Kurulum

1. Rewind'a ve [MaxVolt Mods](https://steamcommunity.com/sharedfiles/filedetails/?id={HUB_ID})'a abone olunur. Steam'in gerekli ögeler penceresinde ikisine birden abone olan seçenek seçilir.
2. Bu satır Steam'e bir kez yapıştırılır: Esports Manager 2026 → Özellikler → Başlatma Seçenekleri.
[code]"..\..\workshop\content\2749950\{HUB_ID}\MaxVolt.cmd" %command%[/code]
3. Oyun başlatılır. İlk açılış biraz uzun sürer, sonra her şey normal.

Satır başka bir MaxVolt modu için zaten eklendiyse abone olmak yeterli.

## Ne yapar

- F5, gün akmıyorken ve maç oynanmıyorken kariyeri istenen an kaydeder. İsim vermek isteğe bağlı.
- F9 ya da üst çubuktaki Rewind düğmesi kayıt listesini açar: oyun içi tarih, ne zaman kaydedildiği, Yükle ve sil düğmeleri. Yüklemeden ve silmeden önce mod tekrar sorar.
- Yükleme birkaç saniye sürer: oyun kendisi menüye çıkar ve kariyeri seçilen andan açar.
- Her yüklemeden önce mod o anki durumu sessizce kaydeder. Yanlış kayıt mı yüklendi? "Yüklemeden önce" geri getirir.
- Oyuncunun takımının her maçından önce, canlı ya da hızlı sonuç fark etmez, mod bir kopya alır. Sonuç beğenilmedi mi? "Maçtan önce" yüklenip maç yeniden oynanır, skor her seferinde farklı çıkar. Canlı maçın ortasında oyun çökerse Devam kariyeri bu kopyadan açar, yani hükmen yenilgi yerine yine maçtan önce. Hiçbir şeye tıklamaya gerek yok.
- Maç öncesi kopya oyun gününün başındaki durumdur, o gün maçtan önce yapılanların tekrar yapılması gerekir.

## Disk alanı

Her kayıt aşağı yukarı kariyerin kendisi kadar yer tutar, bende ~20 MB, ve Steam Cloud ile de eşitlenir. Bu yüzden 5 elle kayıt tutuyorum (MAXVOLT MODS'ta 3, 10 ya da 20 seçilebilir), maç öncesi 3, yükleme öncesi 1. En eskisi kendiliğinden silinir. Disk neredeyse doluysa mod kaydetmez ve bunu söyler.

## Nasıl çalışır

Rewind oyunun kendi yedeklerini kullanır, kayıt biçimini değiştirmez. Kayıtları oyunun kendi yedek penceresinde bile REWIND olarak görünür. Mod kaldırılırsa kayıtlar orada kalır.

## Diller

Pencere, bildirimler ve ayarlar oyunun dilini izler, oyundaki 20 dilin hepsi desteklenir.

## Uyumluluk

Eski kayıtlar çalışır. Diğer BepInEx modları bozulmaz.

## Destek

Mod bir maçı ya da bir akşamı kurtardıysa [Ko-fi](https://ko-fi.com/maxvolt) üzerinden bir kahve ısmarlamak çok makbule geçer (Ukrayna'dan [Donatello](https://donatello.to/maksymtsapok)). Atölyede puan ve yorum bırakmak da çok yardımcı olur.

Kaynak kodu [GitHub](https://github.com/maksymtsapok/maxvolt-mods) üzerinde açık.

MaxVolt
