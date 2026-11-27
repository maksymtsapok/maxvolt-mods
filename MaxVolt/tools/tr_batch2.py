from pathlib import Path
import sys
ROOT = Path(sys.argv[1])
CODE = r'[code]"..\..\workshop\content\2749950\{HUB_ID}\MaxVolt.cmd" %command%[/code]'
KOFI = "[Ko-fi](https://ko-fi.com/maxvolt)"
DON = "[Donatello](https://donatello.to/maksymtsapok)"
AS, HUB = {}, {}

# ---------------- PT-BR ----------------
AS["pt"] = f"""No EM26 os patrocinadores seguem regras que o jogo não explica em lugar nenhum. Fuçei o código do jogo e o resultado é este: PR não serve para nada. O que conta é a nota do time e o Event Manager. E um patrocinador que recusa passa um ano inteiro sem responder propostas.

Cansei de abrir a janela de patrocinadores e ficar chutando, então fiz um mod que faz isso sozinho.

## Instalação

1. Uma inscrição no Auto Sponsors. A Steam também oferece o MaxVolt Mods junto, o mod precisa dele.
2. Esta linha vai uma única vez na Steam: Esports Manager 2026 → Propriedades → Opções de inicialização.
@@CODE@@
3. Pronto. A primeira inicialização demora um pouco mais, depois é tudo como sempre.

A linha é colada só uma vez. Os outros mods MaxVolt são só uma inscrição, e as atualizações chegam sozinhas.

## O que ele faz

- Todo dia de jogo ele confere se há uma vaga livre. Se houver, entra em contato com um patrocinador.
- Vai no nível mais alto que a nota do time permite e pula quem ia recusar de qualquer jeito.
- Dentro de um nível, compara as missões de cada patrocinador e quanto pagam. Se tem coisa tipo MVP de torneio ou chegar aos playoffs e o time ainda não está nesse ponto, esse patrocinador vai para o fim da fila. Enquanto todas as missões não forem cumpridas, o patrocinador não paga nada por mês.
- Depois de uma recusa, no mesmo dia já passa para o próximo daquela categoria.
- Resgata sozinho as recompensas das missões: o dinheiro vai para o orçamento, os dispositivos para o bootcamp.
- O jogo só joga o dispositivo do patrocinador no inventário e deixa lá. O mod compara com o que está em uso e, se o novo for melhor, já equipa.
- Funciona sozinho assim que uma carreira é carregada. F10 mostra a situação: vagas ocupadas, o melhor nível disponível e a chance de um sim.
- As configurações ficam no menu principal, em MAXVOLT MODS: lá cada função pode ser ligada ou desligada.

## Como o jogo decide de verdade

- Cada nível exige uma nota mínima do time: D 0, C 5, B 9, A 14, S 17.
- PR não é verificado de jeito nenhum.
- Chance de recusa = 40% menos a organização de eventos do Event Manager dividida por 50. Sem Event Manager, 4 de cada 10 propostas falham. Com 20, nenhuma.
- Um patrocinador só começa a pagar por mês quando todas as missões dele estão cumpridas. As missões nunca se renovam, então um patrocinador concluído só paga e pronto.

## Piloto automático completo (desligado por padrão)

Para quem não quer saber de patrocinador nenhum. Quando um patrocinador fica sem missões e as recompensas já foram resgatadas, o mod encerra o contrato e assina um novo do mesmo nível ou maior. Missões novas, recompensas novas. Sinceramente, rende bem mais dinheiro do que os devs imaginaram, por isso o piloto automático nunca liga sozinho.

## Idiomas

Notificações e configurações seguem o idioma do jogo. Os 20 idiomas do jogo estão cobertos.

## Compatibilidade

Saves antigos funcionam. O mod não muda nenhuma regra do jogo: só faz o que dá para fazer na mão na janela de patrocinadores. Cancelar a inscrição já remove o mod, os contratos assinados ficam. Outros mods de BepInEx já instalados continuam funcionando.

## Apoiar

Se o mod poupou alguns nervos, um café é sempre bem-vindo no {KOFI} ({DON} para a Ucrânia). Uma avaliação e um comentário na página da Oficina também ajudam muito.

MaxVolt
"""
AS["pt"] = AS["pt"].replace("Fuçei", "Fucei")

HUB["pt"] = f"""MaxVolt Mods é a base de todos os meus mods para EM26. Sozinho, não muda nada no jogo: instala o carregador de mods e puxa todos os mods MaxVolt com inscrição. Fiz isso para ninguém precisar mexer com arquivos e pastas: configura uma vez e depois cada mod é só uma inscrição.

## Instalação

1. Uma inscrição neste item.
2. Esta linha vai uma única vez na Steam: Esports Manager 2026 → Propriedades → Opções de inicialização.
@@CODE@@
3. Pronto. A primeira inicialização demora um pouco mais, depois é tudo como sempre.

## O que tem dentro

- Uma opção MAXVOLT MODS no menu principal: a lista de mods, cada um com seu próprio interruptor e configurações.
- Os mods MaxVolt são puxados das inscrições sozinhos, as atualizações também. Depois da inscrição, o mod funciona a partir da próxima inicialização.
- Se já houver um BepInEx de outros mods, ele fica como está e nada quebra.
- Fala o idioma do jogo, todos os 20.

## Mods MaxVolt

- Auto Sponsors: assina os melhores patrocinadores que o time realmente pode conseguir, resgata as recompensas das missões e equipa dispositivos melhores.

## Como remover

Primeiro sai a linha de inicialização, depois a inscrição. Com a linha ainda lá e sem inscrição, a Steam não consegue iniciar o jogo. Para remover o próprio carregador, apagam-se winhttp.dll, doorstop_config.ini, .doorstop_version e as pastas BepInEx e dotnet na pasta do jogo.

## Apoiar

Se os mods pouparam alguns nervos, um café é sempre bem-vindo no {KOFI} ({DON} para a Ucrânia). Uma avaliação e um comentário na página da Oficina também ajudam muito.

MaxVolt
"""

# ---------------- ZH ----------------
AS["zh"] = f"""EM26 里的赞助商有一套游戏从来不解释的规则。我翻了游戏代码，结论是：PR 根本没用。真正起作用的是队伍评分和活动经理。而且被赞助商拒绝后，一整年都不会再回复报价。

每次都要打开赞助商窗口去猜，我实在受够了，于是做了一个自动处理的模组。

## 安装

1. 订阅 Auto Sponsors。Steam 会顺带提示订阅 MaxVolt Mods，模组需要它。
2. 把这一行粘贴到 Steam 一次：Esports Manager 2026 → 属性 → 启动选项。
@@CODE@@
3. 完成。第一次启动稍慢，之后一切照常。

这一行只需粘贴一次。之后的 MaxVolt 模组只要订阅就行，更新也会自动到位。

## 它做什么

- 每个游戏日检查有没有空位。有的话就联系一位赞助商。
- 选择队伍评分允许的最高等级，肯定会拒绝的赞助商直接跳过。
- 同一等级内比较每家赞助商的任务和奖励。如果有锦标赛 MVP、打进季后赛这类任务而队伍还没到那个水平，这家赞助商就排到队尾。任务没有全部完成之前，赞助商每月一分钱都不付。
- 被拒绝后，当天就联系同类别的下一家。
- 自动领取任务奖励：钱进预算，设备进训练营。
- 游戏只会把赞助商给的设备丢进库存。模组会和正在使用的设备比较，新的更好就立刻装上。
- 载入生涯后自动运行。按 F10 查看当前状态：已占用的位置、可签约的最高等级以及同意的概率。
- 设置在主菜单的 MAXVOLT MODS 里，每项功能都可以单独开关。

## 游戏到底怎么决定

- 每个等级都要求最低队伍评分：D 0、C 5、B 9、A 14、S 17。
- 完全不看 PR。
- 拒绝概率 = 40% 减去活动经理的活动组织能力除以 50。没有活动经理时，10 个报价里会失败 4 个。能力为 20 时一个都不会失败。
- 赞助商只有在全部任务完成后才开始按月付款。任务不会刷新，所以任务做完的赞助商就只是按月付钱而已。

## 全自动模式（默认关闭）

给完全不想管赞助商的人准备的。当某个赞助商的任务全部完成、奖励也已领取，模组会解除合同，改签同级或更高等级的新赞助商。新任务，新奖励。说实话，这样赚的钱比开发者设想的多不少，所以全自动模式绝不会自己开启。

## 语言

通知和设置跟随游戏语言，游戏的全部 20 种语言都已支持。

## 兼容性

旧存档可以正常使用。模组不改任何游戏规则，只做在赞助商窗口里手动也能做的事。取消订阅即可移除，已签的合同保留。已安装的其他 BepInEx 模组照常运行。

## 支持

如果这个模组帮你省了不少心，欢迎在 {KOFI} 请杯咖啡（乌克兰玩家可用 {DON}）。在创意工坊页面留个评分和评论也很有帮助。

MaxVolt
"""
AS["zh"] = AS["zh"].replace("帮你省了不少心", "省下了不少心力")

HUB["zh"] = f"""MaxVolt Mods 是我所有 EM26 模组的基础。它本身不改变游戏：负责安装模组加载器，并加载所有已订阅的 MaxVolt 模组。做它是为了不用再折腾压缩包和文件夹：设置一次，之后每个模组只需订阅。

## 安装

1. 订阅本物品。
2. 把这一行粘贴到 Steam 一次：Esports Manager 2026 → 属性 → 启动选项。
@@CODE@@
3. 完成。第一次启动稍慢，之后一切照常。

## 包含内容

- 主菜单中的 MAXVOLT MODS 入口：模组列表，每个模组都有自己的开关和设置。
- MaxVolt 模组会自动从订阅中加载，更新也一样。订阅后，下次启动即可生效。
- 如果已经装有其他模组的 BepInEx，会保持原样，什么都不会坏。
- 跟随游戏语言，20 种全部支持。

## MaxVolt 模组

- Auto Sponsors：自动签下队伍真正能拿到的最佳赞助商，领取任务奖励并装备更好的设备。

## 如何移除

先删掉启动选项里的那一行，再取消订阅。如果那一行还在而订阅已取消，Steam 将无法启动游戏。要连加载器一起移除，需在游戏文件夹中删除 winhttp.dll、doorstop_config.ini、.doorstop_version 以及 BepInEx 和 dotnet 文件夹。

## 支持

如果这些模组省下了不少心力，欢迎在 {KOFI} 请杯咖啡（乌克兰玩家可用 {DON}）。在创意工坊页面留个评分和评论也很有帮助。

MaxVolt
"""

# ---------------- SV ----------------
AS["sv"] = f"""Sponsorer i EM26 följer regler som spelet aldrig förklarar. Jag grävde i spelets kod, och så här ligger det till: PR gör ingenting. Det som räknas är lagets betyg och Event Managern. Och en sponsor som tackar nej svarar inte på erbjudanden på ett helt år.

Jag tröttnade på att öppna sponsorfönstret och gissa, så jag gjorde ett mod som sköter det själv.

## Installation

1. En prenumeration på Auto Sponsors. Steam erbjuder MaxVolt Mods samtidigt, moddet behöver det.
2. Den här raden läggs in i Steam en gång: Esports Manager 2026 → Egenskaper → Startalternativ.
@@CODE@@
3. Klart. Första starten tar lite längre tid, sedan är allt som vanligt.

Raden klistras in bara en gång. Andra MaxVolt-moddar är bara en prenumeration, och uppdateringar kommer av sig själva.

## Vad det gör

- Varje speldag kollar det om det finns en ledig plats. Finns det, kontaktar det en sponsor.
- Det siktar på den högsta nivån som lagets betyg tillåter och hoppar över sponsorer som ändå skulle säga nej.
- Inom en nivå jämför det sponsorernas uppdrag och vad de betalar. Finns det sådant som turnerings-MVP eller slutspel och laget inte är där än, hamnar den sponsorn sist i kön. Tills alla uppdrag är klara betalar en sponsor ingenting per månad.
- Efter ett nej går det vidare till nästa i samma kategori samma dag.
- Det hämtar uppdragsbelöningar själv: pengarna till budgeten, prylarna till bootcampet.
- Spelet lägger bara en sponsorpryl i förrådet och lämnar den där. Moddet jämför den med den som används, och är den nya bättre installeras den direkt.
- Det kör av sig självt så fort en karriär laddas. F10 visar läget: upptagna platser, högsta nivån som går att få och chansen till ett ja.
- Inställningarna finns i huvudmenyn under MAXVOLT MODS, där varje funktion kan slås på eller av.

## Hur spelet faktiskt bestämmer

- Varje nivå kräver ett lägsta lagbetyg: D 0, C 5, B 9, A 14, S 17.
- PR kontrolleras inte alls.
- Risk för nej = 40 % minus Event Managerns evenemangsorganisation delat med 50. Utan Event Manager går 4 av 10 erbjudanden bort. Vid 20 inga.
- En sponsor börjar betala varje månad först när alla dess uppdrag är klara. Uppdragen förnyas aldrig, så en färdig sponsor bara betalar och mer är det inte.

## Full autopilot (av som standard)

För den som inte vill hålla på med sponsorer alls. När en sponsor har slut på uppdrag och belöningarna är hämtade avslutar moddet avtalet och skriver på med en ny på samma eller högre nivå. Nya uppdrag, nya belöningar. Ärligt talat ger det betydligt mer pengar än utvecklarna tänkt sig, därför slår autopiloten aldrig på sig själv.

## Språk

Aviseringar och inställningar följer spelets språk. Alla 20 språk i spelet täcks.

## Kompatibilitet

Gamla sparfiler fungerar. Moddet ändrar inga spelregler: det gör bara det som går att göra för hand i sponsorfönstret. Att avsluta prenumerationen tar bort det, signerade avtal finns kvar. Andra BepInEx-moddar som redan är installerade fortsätter fungera.

## Stöd

Om moddet sparade lite nerver är en kaffe alltid välkommen på {KOFI} ({DON} för Ukraina). Ett betyg och en kommentar på Workshop-sidan hjälper också mycket.

MaxVolt
"""

HUB["sv"] = f"""MaxVolt Mods är grunden för alla mina moddar till EM26. På egen hand ändrar det inget i spelet: det installerar modd-laddaren och hämtar alla MaxVolt-moddar som det finns prenumeration på. Jag gjorde det för att slippa krångla med arkiv och mappar: ställ in en gång, sedan är varje modd bara en prenumeration.

## Installation

1. En prenumeration på det här objektet.
2. Den här raden läggs in i Steam en gång: Esports Manager 2026 → Egenskaper → Startalternativ.
@@CODE@@
3. Klart. Första starten tar lite längre tid, sedan är allt som vanligt.

## Vad som ingår

- En post MAXVOLT MODS i huvudmenyn: listan med moddar, var och en med egen brytare och egna inställningar.
- MaxVolt-moddar hämtas från prenumerationerna av sig själva, uppdateringar också. Efter prenumerationen fungerar en modd från nästa start.
- Finns BepInEx från andra moddar redan installerat får det vara som det är, och inget går sönder.
- Det talar spelets språk, alla 20.

## MaxVolt-moddar

- Auto Sponsors: skriver på de bästa sponsorerna laget faktiskt kan få, hämtar uppdragsbelöningar och installerar bättre prylar.

## Ta bort

Först bort med startraden, sedan prenumerationen. Med raden kvar och ingen prenumeration kan Steam inte starta spelet. För att ta bort själva laddaren raderas winhttp.dll, doorstop_config.ini, .doorstop_version och mapparna BepInEx och dotnet i spelmappen.

## Stöd

Om moddarna sparade lite nerver är en kaffe alltid välkommen på {KOFI} ({DON} för Ukraina). Ett betyg och en kommentar på Workshop-sidan hjälper också mycket.

MaxVolt
"""

# ---------------- TR ----------------
AS["tr"] = f"""EM26'da sponsorlar, oyunun hiçbir yerde açıklamadığı kurallara göre çalışıyor. Oyunun kodunu karıştırdım ve sonuç şu: PR hiçbir işe yaramıyor. Asıl belirleyici olan takım puanı ve Event Manager. Bir de reddeden sponsor, tam bir yıl boyunca tekliflere cevap vermiyor.

Her seferinde sponsor penceresini açıp tahmin yürütmekten bıktım, ben de bunu kendi kendine yapan bir mod yaptım.

## Kurulum

1. Auto Sponsors'a abonelik. Steam, MaxVolt Mods'u da birlikte önerir, mod onsuz çalışmaz.
2. Bu satır Steam'e bir kez eklenir: Esports Manager 2026 → Özellikler → Başlatma Seçenekleri.
@@CODE@@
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

## Oyun gerçekte nasıl karar veriyor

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

Mod biraz sinir tasarrufu sağladıysa {KOFI} üzerinden bir kahve her zaman makbule geçer (Ukrayna için {DON}). Atölye sayfasına bırakılan puan ve yorum da çok yardımcı oluyor.

MaxVolt
"""

HUB["tr"] = f"""MaxVolt Mods, EM26 için yaptığım tüm modların temeli. Tek başına oyunu değiştirmez: mod yükleyicisini kurar ve abone olunan tüm MaxVolt modlarını çeker. Arşiv ve klasörlerle uğraşmaya gerek kalmasın diye yaptım: bir kez ayarlanır, sonra her mod sadece bir abonelikten ibaret.

## Kurulum

1. Bu öğeye abonelik.
2. Bu satır Steam'e bir kez eklenir: Esports Manager 2026 → Özellikler → Başlatma Seçenekleri.
@@CODE@@
3. Bu kadar. İlk açılış biraz uzun sürer, sonrası her zamanki gibi.

## İçinde ne var

- Ana menüde MAXVOLT MODS girişi: modların listesi, her birinin kendi düğmesi ve ayarları.
- MaxVolt modları aboneliklerden kendiliğinden çekilir, güncellemeler de. Abonelikten sonra mod bir sonraki açılışta çalışır.
- Başka modlardan gelen bir BepInEx zaten kuruluysa olduğu gibi kalır, hiçbir şey bozulmaz.
- Oyunun dilini konuşur, 20 dilin hepsini.

## MaxVolt modları

- Auto Sponsors: takımın gerçekten alabileceği en iyi sponsorlarla anlaşır, görev ödüllerini alır ve daha iyi ekipmanları takar.

## Nasıl kaldırılır

Önce başlatma satırı silinir, sonra abonelik iptal edilir. Satır duruyor ama abonelik yoksa Steam oyunu başlatamaz. Yükleyicinin kendisini kaldırmak için oyun klasöründe winhttp.dll, doorstop_config.ini, .doorstop_version ile BepInEx ve dotnet klasörleri silinir.

## Destek

Modlar biraz sinir tasarrufu sağladıysa {KOFI} üzerinden bir kahve her zaman makbule geçer (Ukrayna için {DON}). Atölye sayfasına bırakılan puan ve yorum da çok yardımcı oluyor.

MaxVolt
"""

# ---------------- NL ----------------
AS["nl"] = f"""Sponsors in EM26 werken volgens regels die het spel nergens uitlegt. Ik ben in de code van het spel gedoken en dit is de uitkomst: PR doet helemaal niets. Wat telt zijn de teamrating en de Event Manager. En een sponsor die nee zegt, reageert een heel jaar lang niet meer op aanbiedingen.

Ik was het zat om steeds het sponsorvenster te openen en te gokken, dus heb ik een mod gemaakt die dat zelf doet.

## Installatie

1. Een abonnement op Auto Sponsors. Steam biedt MaxVolt Mods er meteen bij aan, de mod heeft het nodig.
2. Deze regel gaat één keer in Steam: Esports Manager 2026 → Eigenschappen → Opstartopties.
@@CODE@@
3. Dat was het. De eerste keer opstarten duurt iets langer, daarna gaat alles zoals altijd.

De regel wordt maar één keer geplakt. Elke andere MaxVolt-mod is gewoon een abonnement, en updates komen vanzelf.

## Wat hij doet

- Elke speldag kijkt hij of er een plek vrij is. Zo ja, dan benadert hij een sponsor.
- Hij gaat voor de hoogste tier die de teamrating toelaat en slaat sponsors over die toch nee zouden zeggen.
- Binnen een tier vergelijkt hij de quests van elke sponsor en wat ze opleveren. Staat er iets als toernooi-MVP of de play-offs halen in en is het team nog niet zo ver, dan gaat die sponsor achteraan in de rij. Zolang niet alle quests klaar zijn, betaalt een sponsor maandelijks helemaal niets.
- Na een nee gaat hij dezelfde dag door naar de volgende in die categorie.
- Hij haalt questbeloningen zelf op: geld naar het budget, apparatuur naar de bootcamp.
- Het spel gooit een sponsorapparaat alleen in de inventaris en laat het daar liggen. De mod vergelijkt het met het apparaat dat in gebruik is en zet het nieuwe er meteen in als het beter is.
- Hij draait vanzelf zodra een carrière geladen is. F10 toont de stand: bezette plekken, de hoogste haalbare tier en de kans op een ja.
- De instellingen staan in het hoofdmenu onder MAXVOLT MODS, waar elke functie aan of uit kan.

## Hoe het spel echt beslist

- Elke tier vraagt een minimale teamrating: D 0, C 5, B 9, A 14, S 17.
- PR wordt helemaal niet bekeken.
- Kans op nee = 40% min de evenementenorganisatie van de Event Manager gedeeld door 50. Zonder Event Manager mislukken 4 van de 10 aanbiedingen. Bij 20 geen enkele.
- Een sponsor gaat pas maandelijks betalen als al zijn quests klaar zijn. Quests worden nooit vernieuwd, dus een afgeronde sponsor betaalt gewoon en dat is het.

## Volledige autopilot (standaard uit)

Voor wie helemaal niet met sponsors bezig wil zijn. Heeft een sponsor geen quests meer en zijn de beloningen opgehaald, dan beëindigt de mod het contract en tekent hij een nieuwe van dezelfde of een hogere tier. Nieuwe quests, nieuwe beloningen. Eerlijk gezegd levert het flink meer geld op dan de ontwikkelaars bedoeld hebben, daarom gaat de autopilot nooit vanzelf aan.

## Talen

Meldingen en instellingen volgen de taal van het spel. Alle 20 talen van het spel worden ondersteund.

## Compatibiliteit

Oude saves werken. De mod verandert geen enkele spelregel: hij doet alleen wat ook met de hand in het sponsorvenster kan. Het abonnement opzeggen haalt hem weg, getekende contracten blijven. Andere BepInEx-mods die al geïnstalleerd zijn, blijven werken.

## Steunen

Als de mod wat zenuwen heeft gespaard, is een koffie altijd welkom op {KOFI} ({DON} voor Oekraïne). Een beoordeling en een reactie op de Workshop-pagina helpen ook veel.

MaxVolt
"""

HUB["nl"] = f"""MaxVolt Mods is de basis voor al mijn mods voor EM26. Op zichzelf verandert het niets aan het spel: het installeert de modloader en haalt alle MaxVolt-mods binnen waarop een abonnement is. Ik heb het gemaakt zodat niemand met archieven en mappen hoeft te klooien: één keer instellen, daarna is elke mod gewoon een abonnement.

## Installatie

1. Een abonnement op dit item.
2. Deze regel gaat één keer in Steam: Esports Manager 2026 → Eigenschappen → Opstartopties.
@@CODE@@
3. Dat was het. De eerste keer opstarten duurt iets langer, daarna gaat alles zoals altijd.

## Wat erin zit

- Een onderdeel MAXVOLT MODS in het hoofdmenu: de lijst met mods, elk met een eigen schakelaar en instellingen.
- MaxVolt-mods worden vanzelf uit de abonnementen gehaald, updates ook. Na het abonneren werkt een mod vanaf de volgende start.
- Staat BepInEx van andere mods al geïnstalleerd, dan blijft dat zoals het is en gaat er niets kapot.
- Het spreekt de taal van het spel, alle 20.

## MaxVolt-mods

- Auto Sponsors: tekent de beste sponsors die het team echt kan krijgen, haalt questbeloningen op en zet betere apparatuur in.

## Verwijderen

Eerst moet de opstartregel weg, pas daarna het abonnement. Met de regel er nog in en zonder abonnement kan Steam het spel niet starten. Om de loader zelf te verwijderen, worden winhttp.dll, doorstop_config.ini, .doorstop_version en de mappen BepInEx en dotnet in de spelmap gewist.

## Steunen

Als de mods wat zenuwen hebben gespaard, is een koffie altijd welkom op {KOFI} ({DON} voor Oekraïne). Een beoordeling en een reactie op de Workshop-pagina helpen ook veel.

MaxVolt
"""

for lang in AS:
    (ROOT / "AutoSponsors" / "store" / f"workshop.{lang}.md").write_text(AS[lang].replace("@@CODE@@", CODE), encoding="utf8")
    (ROOT / "MaxVolt" / "store" / f"hub.{lang}.md").write_text(HUB[lang].replace("@@CODE@@", CODE), encoding="utf8")
print("written:", ", ".join(AS))
