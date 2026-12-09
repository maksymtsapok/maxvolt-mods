MaxVolt Mods, EM26 için yaptığım tüm modların temeli. Tek başına oyunu değiştirmez: mod yükleyicisini kurar ve abone olunan tüm MaxVolt modlarını çeker. Arşiv ve klasörlerle uğraşmaya gerek kalmasın diye yaptım: bir kez ayarlanır, sonra her mod sadece bir abonelikten ibaret.

## Kurulum

1. Bu öğeye abonelik.
2. Bu satır Steam'e bir kez eklenir: Esports Manager 2026 → Özellikler → Başlatma Seçenekleri.
[code]"..\..\workshop\content\2749950\{HUB_ID}\MaxVolt.cmd" %command%[/code]
3. Bu kadar. İlk açılış biraz uzun sürer, sonrası her zamanki gibi.

## MaxVolt.cmd ne yapar

1. Mod yükleyiciyi (BepInEx) ve hub'ı bu öğenin klasöründen oyun klasörüne kopyalar ya da günceller.
2. Oyun sürümünü kontrol eder. Oyun güncellenmiş ama modlar henüz güncellenmemişse, mod yükleyicisini yeni sürüme kendisi uyarlar: bir kez, yaklaşık bir dakika, küçük bir pencere bunu gösterir. Yalnızca bu öğeyle gelen araçları kullanır (regen klasörü) ve hiçbir şey indirmez. Bu işe yaramazsa, modlar güncellenene kadar çökmemesi için oyun modsuz başlar.
3. Oyunu başlatır.

İnternete bağlanmaz ve oyun klasörü dışında hiçbir şeyi değiştirmez. Düz bir metin dosyasıdır: sağ tıkla, Not Defteri ile aç, her satırı görünür. Aynı dosya [GitHub](https://github.com/maksymtsapok/maxvolt-mods/blob/main/MaxVolt/Launcher/MaxVolt.cmd) üzerinde de var. Aynısı regen\regen.ps1 için de geçerli, o da [GitHub](https://github.com/maksymtsapok/maxvolt-mods/blob/main/MaxVolt/Launcher/regen/regen.ps1) üzerinde var.

## İçinde ne var

- Ana menüde MAXVOLT MODS girişi: modların listesi, her birinin kendi düğmesi ve ayarları.
- MaxVolt modları aboneliklerden kendiliğinden çekilir, güncellemeler de. Abonelikten sonra mod bir sonraki açılışta çalışır.
- Başka modlardan gelen bir BepInEx zaten kuruluysa olduğu gibi kalır, hiçbir şey bozulmaz.
- Oyunun dilini konuşur, 20 dilin hepsini.

## MaxVolt modları

- Auto Sponsors: takımın gerçekten alabileceği en iyi sponsorlarla anlaşır, görev ödüllerini alır ve daha iyi ekipmanları takar.
- Rewind: kariyeri istenen an kaydetme (F5), saniyeler içinde yükleme (F9), her maçtan önce kopya. Oyun maç ortasında çökerse Devam, hükmen yenilgi yerine maçtan öncesine döndürür.
- Player Forge: kariyerde istediğin oyuncuyu oluşturma (F7), var olanları düzenleme ve oyuncuları kısa bir kodla paylaşma.
- Auto Inbox: spam ve scout önerisi yok; bilet, otel, davalar, sadece onay isteyen mektuplar ve boştaki para modda.
- Cash Menu: para hile menüsü (F2), takımın ve akademinin her bütçesine ekleme yapar ya da bütçeyi ayarlar. MAXVOLT MODS'tan açana kadar kapalıdır.

## Nasıl kaldırılır

Önce başlatma satırı silinir, sonra abonelik iptal edilir. Satır duruyor ama abonelik yoksa Steam oyunu başlatamaz. Yükleyicinin kendisini kaldırmak için oyun klasöründe winhttp.dll, doorstop_config.ini, .doorstop_version ile BepInEx ve dotnet klasörleri silinir.

## Destek

Modlar biraz sinir tasarrufu sağladıysa [Ko-fi](https://ko-fi.com/maxvolt) üzerinden bir kahve her zaman makbule geçer (Ukrayna için [Donatello](https://donatello.to/maksymtsapok)). Atölye sayfasına bırakılan puan ve yorum da çok yardımcı oluyor.

Kaynak kodu [GitHub](https://github.com/maksymtsapok/maxvolt-mods) üzerinde açık.

MaxVolt
