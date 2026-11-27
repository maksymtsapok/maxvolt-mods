**[MaxVolt Mods](https://steamcommunity.com/sharedfiles/filedetails/?id={HUB_ID}) ve başlatma seçeneklerindeki tek satır olmadan mod hiçbir şey yapmaz.** Sadece Auto Sponsors'a abone olmak yetmez: Steam "yalnızca bu öge" düğmesini sunar ve o zaman hub kurulmaz.

EM26'da sponsorlar oyunun sözlüğünde anlatılıyor, ama hepsini akılda tutmak tam bir eziyet: takım puanını seviyelerle karşılaştırmak, Event Manager'a bağlı red ihtimalini hesaba katmak, görevleri kıyaslamak ve reddeden sponsorun bir yıl boyunca cevap vermediğini unutmamak. Bunu elle yapmaktan bıktım, ben de kendi kendine yapan bir mod yaptım.

## Kurulum

1. Auto Sponsors'a ve [MaxVolt Mods](https://steamcommunity.com/sharedfiles/filedetails/?id={HUB_ID})'a abonelik. Steam'in gerekli ögeler penceresinde ikisine birden abone olma seçeneği.
2. Bu satır Steam'e bir kez eklenir: Esports Manager 2026 → Özellikler → Başlatma Seçenekleri.
[code]"..\..\workshop\content\2749950\{HUB_ID}\MaxVolt.cmd" %command%[/code]
3. Bu kadar. İlk açılış biraz uzun sürer, sonrası her zamanki gibi.

Satır yalnızca bir kez yapıştırılır. Diğer MaxVolt modları sadece abonelikten ibaret, güncellemeler de kendiliğinden gelir.

## Ne yapar

- Her oyun gününde boş yer olup olmadığına bakar. Varsa bir sponsora ulaşır.
- Takım puanının izin verdiği en yüksek seviyeyi hedefler, zaten reddedecek sponsorları atlar.
- Aynı seviyede sponsorların görevlerini ve ne ödediklerini karşılaştırır. Turnuva MVP'si ya da playofflara kalmak gibi görevler varsa ve takım henüz o seviyede değilse, o sponsor sıranın sonuna gider. Tüm görevler bitmeden sponsor aylık hiçbir şey ödemez.
- Reddedilince aynı gün o kategorideki bir sonrakine geçer.
- Görev ödüllerini kendisi alır: para bütçeye, ekipman bootcamp'e.
- Oyun, sponsordan gelen ekipmanı envantere atıp orada bırakır. Mod onu kullanımdakiyle karşılaştırır, yenisi daha iyiyse hemen takar.
- Kariyer yüklenir yüklenmez kendiliğinden çalışır. F10 mevcut durumu gösterir: dolu yerler, ulaşılabilecek en yüksek seviye ve kabul ihtimali.
- Ayarlar ana menüde MAXVOLT MODS altında: her özellik orada açılıp kapatılabilir.

## Kısaca kurallar

- Her seviye minimum bir takım puanı ister: D 0, C 5, B 9, A 14, S 17.
- PR hiç kontrol edilmez.
- Red ihtimali = %40 eksi Event Manager'ın etkinlik organizasyonu bölü 50. Event Manager yoksa 10 tekliften 4'ü boşa gider. 20'de hiçbiri.
- Sponsor aylık ödemeye ancak tüm görevleri tamamlanınca başlar. Görevler hiç yenilenmez, yani görevleri biten sponsor sadece öder, o kadar.

## Tam otopilot (varsayılan olarak kapalı)

Sponsorlarla hiç uğraşmak istemeyenler için. Bir sponsorun görevleri bitip ödüller alındığında mod sözleşmeyi feshedip aynı ya da daha yüksek seviyeden yeni bir sponsorla anlaşır. Yeni görevler, yeni ödüller. Açıkçası bu, geliştiricilerin öngördüğünden epey fazla para getiriyor; bu yüzden otopilot asla kendiliğinden açılmaz.

## Diller

Bildirimler ve ayarlar oyunun dilini takip eder. Oyundaki 20 dilin hepsi destekleniyor.

## Uyumluluk

Eski kayıtlar çalışır. Mod hiçbir oyun kuralını değiştirmez: sadece sponsor penceresinde elle yapılabilecek şeyleri yapar. Kaldırmak için aboneliği iptal etmek yeterli, imzalanan sözleşmeler kalır. Kurulu diğer BepInEx modları çalışmaya devam eder.

## Destek

Mod biraz sinir tasarrufu sağladıysa [Ko-fi](https://ko-fi.com/maxvolt) üzerinden bir kahve her zaman makbule geçer (Ukrayna için [Donatello](https://donatello.to/maksymtsapok)). Atölye sayfasına bırakılan puan ve yorum da çok yardımcı oluyor.

Kaynak kodu [GitHub](https://github.com/maksymtsapok/maxvolt-mods) üzerinde açık.

MaxVolt
