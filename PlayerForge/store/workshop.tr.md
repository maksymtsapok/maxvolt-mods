**[MaxVolt Mods](https://steamcommunity.com/sharedfiles/filedetails/?id={HUB_ID}) ve başlatma seçeneklerindeki bir satır olmadan mod çalışmaz.** Sadece Player Forge'a abone olmak yetmez: Steam "yalnızca bu öge" düğmesini sunar ve o zaman hub kurulmaz.

Kadroda kendimi, bir arkadaşımı ya da sevdiğim yayıncıyı görmek istedim, EM26 bunu yapamıyor. Bu yüzden Player Forge'u yaptım: oyuncu doğrudan kariyerde oluşturuluyor, sonra kısa bir kodla paylaşılabiliyor.

## Kurulum

1. Player Forge'a ve [MaxVolt Mods](https://steamcommunity.com/sharedfiles/filedetails/?id={HUB_ID})'a abone olunur. Steam'in gerekli ögeler penceresinde ikisine birden abone olan seçenek seçilir.
2. Bu satır Steam'e bir kez yapıştırılır: Esports Manager 2026 → Özellikler → Başlatma Seçenekleri.
[code]"..\..\workshop\content\2749950\{HUB_ID}\MaxVolt.cmd" %command%[/code]
3. Oyun başlatılır. İlk açılış biraz uzun sürer, sonra her şey normal.

Satır başka bir MaxVolt modu için zaten eklendiyse abone olmak yeterli.

## Ne yapar

- F7 ya da üst çubuktaki "+ Player Forge" düğmesi modun penceresini açar.
- Takma ad, ad, soyad, ülke, doğum tarihi, cinsiyet, rol (AWPer, Rifler + ikinci rol), IGL, potansiyel ve 20 özelliğin hepsi. Quick level tüm özellikleri tek tıkla ayarlar.
- Oyuncu serbest oyuncu olarak, doğrudan takımımda ya da akademide çıkar.
- 1.1'de yeni: «Düzenle» sekmesi. Kariyerdeki herhangi bir oyuncunun — kadromdan, akademiden, serbest oyunculardan ya da aramayla bulunan herkesin — yukarıdaki her şeyi ve fotoğrafı değiştirilebilir. Oyuncu kendi kulübünde kalır; serbest oyuncuyu doğrudan takımıma ya da akademiye alabilirim.
- Fotoğraf diskten ya da bağlantıyla. Mod arka planı kendisi keser ve fotoğrafı baş ve omuzlara göre kırpar, böylece hem profilde hem maçta gerçek oyuncularınki gibi durur. Kesme işlemi bilgisayarda yapılır, hiçbir yere bir şey gönderilmez.
- Oluşturulan her oyuncunun bir kodu var: My players → Copy code. Arkadaş bunu Add by code'a yapıştırır ve aynı oyuncu fotoğrafıyla birlikte onun kariyerine gelir.
- Aynı oyuncu kariyerde zaten varsa mod ikizini yapmaz.

## Bağlantıyla fotoğraf

Fotoğrafın arkadaşlara ulaşması için internette olması gerekiyor. Ben imgbb'a yüklüyorum, hesapsız, "Don't autodelete" ile, ve bağlantıyı oradan alıyorum. imgbb gibi bir sayfa bağlantısı da olur, mod resmi sayfada kendisi bulur. Nasıl göründüğü ekran görüntülerinde var.

## Nasıl çalışır

Oyuncu oyunun kendi üreticisiyle oluşturulur ve sonra herhangi bir oyuncu gibi yaşar: gelişir, oynar, transfer olur. Fotoğraf oyunun fotoğraf klasöründe durur ve Steam Cloud ile eşitlenir. Mod kaldırılırsa oyuncular kariyerde kalır.

Arka planı küçük bir sinir ağı, U-2-Net, ONNX Runtime üzerinden kaldırıyor, mod bu yüzden ~16 MB. Bir bilgisayarda çalışmazsa fotoğraf sadece yumuşak kenarlı olur. Çizimler ve logolar için kesme kapatılabilir.

## Diller

Pencere, bildirimler ve ayarlar oyunun dilini izler, oyundaki 20 dilin hepsi desteklenir.

## Uyumluluk

Eski kayıtlar çalışır. Diğer BepInEx modları bozulmaz.

## Destek

Mod hoşuna gittiyse bir kahve iyi olur: [Ko-fi](https://ko-fi.com/maxvolt) (Ukrayna'dan [Donatello](https://donatello.to/maksymtsapok)). Atölyede bir puan ve yorum da çok yardımcı oluyor.

Kaynak kodu [GitHub](https://github.com/maksymtsapok/maxvolt-mods) üzerinde açık.

MaxVolt
