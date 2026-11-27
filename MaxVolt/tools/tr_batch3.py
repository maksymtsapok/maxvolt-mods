from pathlib import Path
import sys
ROOT = Path(sys.argv[1])
CODE = r'[code]"..\..\workshop\content\2749950\{HUB_ID}\MaxVolt.cmd" %command%[/code]'
KOFI = "[Ko-fi](https://ko-fi.com/maxvolt)"
DON = "[Donatello](https://donatello.to/maksymtsapok)"
AS, HUB = {}, {}

# ---------------- HU ----------------
AS["hu"] = f"""Az EM26-ban a szponzorok olyan szabályok szerint működnek, amiket a játék sehol nem magyaráz el. Beleástam magam a játék kódjába, és ez jött ki: a PR semmit nem számít. Ami számít, az a csapat értékelése és az Event Manager. Ráadásul az a szponzor, amelyik nemet mond, egy teljes évig nem válaszol az ajánlatokra.

Elegem lett abból, hogy folyton megnyitom a szponzorablakot és találgatok, ezért csináltam egy modot, ami ezt magától intézi.

## Telepítés

1. Feliratkozás az Auto Sponsorsra. A Steam a MaxVolt Modsot is felajánlja mellé, a modnak szüksége van rá.
2. Ez a sor egyszer kerül be a Steambe: Esports Manager 2026 → Tulajdonságok → Indítási beállítások.
@@CODE@@
3. Ennyi. Az első indítás kicsit tovább tart, utána minden a megszokott.

A sort csak egyszer kell beilleszteni. A többi MaxVolt mod már csak egy feliratkozás, a frissítések maguktól jönnek.

## Mit csinál

- Minden játéknapon megnézi, van-e szabad hely. Ha van, megkeres egy szponzort.
- A csapat értékelése által engedett legmagasabb szintet célozza, és kihagyja azokat, akik úgyis nemet mondanának.
- Egy szinten belül összeveti a szponzorok küldetéseit és azt, mennyit fizetnek. Ha van köztük tornagyőztes MVP vagy rájátszásba jutás, és a csapat még nem tart ott, az a szponzor a sor végére kerül. Amíg nincs kész minden küldetés, a szponzor havonta semmit nem fizet.
- Elutasítás után még aznap továbblép a kategória következő szponzorára.
- A küldetésjutalmakat magától begyűjti: a pénz a költségvetésbe, az eszközök a bootcampbe mennek.
- A játék a szponzortól kapott eszközt csak bedobja a raktárba, és ott hagyja. A mod összeveti a használatban lévővel, és ha az új jobb, azonnal felszereli.
- Magától fut, amint betöltődik egy karrier. Az F10 mutatja az állást: foglalt helyek, elérhető legmagasabb szint és az igen esélye.
- A beállítások a főmenüben vannak, a MAXVOLT MODS alatt: ott minden funkció külön be- és kikapcsolható.

## Hogyan dönt valójában a játék

- Minden szint minimális csapatértékelést kér: D 0, C 5, B 9, A 14, S 17.
- A PR-t egyáltalán nem nézi.
- Elutasítás esélye = 40% mínusz az Event Manager rendezvényszervezése osztva 50-nel. Event Manager nélkül 10 ajánlatból 4 elbukik. 20-as értéknél egy sem.
- A szponzor csak akkor kezd havonta fizetni, ha minden küldetése kész. A küldetések soha nem frissülnek, így egy lezárt szponzor egyszerűen fizet, és ennyi.

## Teljes robotpilóta (alapból kikapcsolva)

Azoknak, akik egyáltalán nem akarnak szponzorokkal foglalkozni. Ha egy szponzornak elfogytak a küldetései, és a jutalmak be vannak gyűjtve, a mod felbontja a szerződést, és egy friss szponzort szerződtet ugyanabból vagy magasabb szintről. Új küldetések, új jutalmak. Őszintén szólva ez jóval több pénzt hoz, mint amit a fejlesztők elképzeltek, ezért a robotpilóta magától soha nem kapcsol be.

## Nyelvek

Az értesítések és a beállítások a játék nyelvét követik. A játék mind a 20 nyelve támogatott.

## Kompatibilitás

A régi mentések működnek. A mod nem változtat a játékszabályokon: csak azt csinálja, amit a szponzorablakban kézzel is meg lehet tenni. Leiratkozással eltávolítható, az aláírt szerződések megmaradnak. A már telepített többi BepInEx mod továbbra is működik.

## Támogatás

Ha a mod megspórolt néhány idegszálat, egy kávét mindig szívesen fogad a szerző a {KOFI} oldalon (Ukrajnából: {DON}). Egy értékelés és egy hozzászólás a Műhely oldalán szintén sokat segít.

MaxVolt
"""
AS["hu"] = AS["hu"].replace("tornagyőztes MVP", "torna-MVP")

HUB["hu"] = f"""A MaxVolt Mods az összes EM26-modom alapja. Önmagában nem változtat a játékon: telepíti a modbetöltőt, és behúzza az összes MaxVolt modot, amelyre van feliratkozás. Azért csináltam, hogy senkinek ne kelljen archívumokkal és mappákkal bajlódnia: egyszer be kell állítani, utána minden mod csak egy feliratkozás.

## Telepítés

1. Feliratkozás erre az elemre.
2. Ez a sor egyszer kerül be a Steambe: Esports Manager 2026 → Tulajdonságok → Indítási beállítások.
@@CODE@@
3. Ennyi. Az első indítás kicsit tovább tart, utána minden a megszokott.

## Mi van benne

- MAXVOLT MODS menüpont a főmenüben: a modok listája, mindegyiknek saját kapcsolóval és beállításokkal.
- A MaxVolt modok maguktól betöltődnek a feliratkozásokból, a frissítések is. Feliratkozás után a mod a következő indítástól működik.
- Ha más modokból már van telepítve BepInEx, az marad, ahogy van, és semmi nem romlik el.
- A játék nyelvén beszél, mind a 20-on.

## MaxVolt modok

- Auto Sponsors: leszerződik a legjobb szponzorokkal, amelyeket a csapat valóban megkaphat, begyűjti a küldetésjutalmakat, és felszereli a jobb eszközöket.

## Eltávolítás

Előbb az indítási sornak kell eltűnnie, utána jöhet a leiratkozás. Ha a sor még ott van, a feliratkozás viszont már nincs, a Steam nem tudja elindítani a játékot. Magát a betöltőt úgy lehet eltávolítani, hogy a játék mappájából törlődik a winhttp.dll, a doorstop_config.ini, a .doorstop_version, valamint a BepInEx és a dotnet mappa.

## Támogatás

Ha a modok megspóroltak néhány idegszálat, egy kávét mindig szívesen fogad a szerző a {KOFI} oldalon (Ukrajnából: {DON}). Egy értékelés és egy hozzászólás a Műhely oldalán szintén sokat segít.

MaxVolt
"""

# ---------------- IT ----------------
AS["it"] = f"""In EM26 gli sponsor seguono regole che il gioco non spiega da nessuna parte. Ho scavato nel codice del gioco e il risultato è questo: la PR non serve a niente. Quello che conta è la valutazione della squadra e l'Event Manager. E uno sponsor che dice di no non risponde più alle offerte per un anno intero.

Mi ero stufato di aprire la finestra degli sponsor e tirare a indovinare, così ho fatto una mod che se ne occupa da sola.

## Installazione

1. Un'iscrizione ad Auto Sponsors. Steam propone insieme anche MaxVolt Mods, la mod ne ha bisogno.
2. Questa riga va inserita una volta in Steam: Esports Manager 2026 → Proprietà → Opzioni di avvio.
@@CODE@@
3. Fatto. Il primo avvio dura un po' di più, poi tutto come sempre.

La riga si incolla una sola volta. Le altre mod MaxVolt sono solo un'iscrizione, e gli aggiornamenti arrivano da soli.

## Cosa fa

- Ogni giorno di gioco controlla se c'è un posto libero. Se c'è, contatta uno sponsor.
- Punta al livello più alto che la valutazione della squadra consente e salta gli sponsor che direbbero comunque di no.
- A parità di livello confronta le missioni di ogni sponsor e quanto pagano. Se ci sono cose come MVP del torneo o arrivare ai playoff e la squadra non è ancora a quel punto, quello sponsor finisce in fondo alla fila. Finché tutte le missioni non sono completate, uno sponsor non paga niente al mese.
- Dopo un no, lo stesso giorno passa al successivo della stessa categoria.
- Riscuote da sola le ricompense delle missioni: i soldi vanno nel budget, i dispositivi nel bootcamp.
- Il gioco mette il dispositivo dello sponsor nell'inventario e lo lascia lì. La mod lo confronta con quello in uso e, se il nuovo è migliore, lo monta subito.
- Funziona da sola appena si carica una carriera. F10 mostra la situazione: posti occupati, livello più alto raggiungibile e probabilità di un sì.
- Le impostazioni sono nel menu principale, alla voce MAXVOLT MODS: lì ogni funzione si accende o si spegne.

## Come decide davvero il gioco

- Ogni livello richiede una valutazione minima della squadra: D 0, C 5, B 9, A 14, S 17.
- La PR non viene controllata affatto.
- Probabilità di rifiuto = 40% meno l'organizzazione eventi dell'Event Manager diviso 50. Senza Event Manager falliscono 4 offerte su 10. Con 20, nessuna.
- Uno sponsor inizia a pagare ogni mese solo quando tutte le sue missioni sono completate. Le missioni non si rinnovano mai, quindi uno sponsor concluso paga e basta.

## Pilota automatico completo (disattivato di default)

Per chi non vuole proprio occuparsi degli sponsor. Quando uno sponsor finisce le missioni e le ricompense sono riscosse, la mod chiude il contratto e ne firma uno nuovo dello stesso livello o superiore. Nuove missioni, nuove ricompense. Sinceramente rende parecchi soldi in più di quanto previsto dagli sviluppatori, per questo il pilota automatico non si attiva mai da solo.

## Lingue

Notifiche e impostazioni seguono la lingua del gioco. Tutte le 20 lingue del gioco sono coperte.

## Compatibilità

I vecchi salvataggi funzionano. La mod non cambia nessuna regola del gioco: fa solo quello che si può fare a mano nella finestra degli sponsor. Basta annullare l'iscrizione per toglierla, i contratti firmati restano. Le altre mod BepInEx già installate continuano a funzionare.

## Supporto

Se la mod ha risparmiato qualche nervo, un caffè è sempre gradito su {KOFI} ({DON} per l'Ucraina). Anche un voto e un commento sulla pagina del Workshop aiutano molto.

MaxVolt
"""

HUB["it"] = f"""MaxVolt Mods è la base di tutte le mie mod per EM26. Da sola non cambia il gioco: installa il caricatore di mod e recupera tutte le mod MaxVolt a cui c'è un'iscrizione. L'ho fatta per non dover più armeggiare con archivi e cartelle: si imposta una volta, poi ogni mod è solo un'iscrizione.

## Installazione

1. Un'iscrizione a questo elemento.
2. Questa riga va inserita una volta in Steam: Esports Manager 2026 → Proprietà → Opzioni di avvio.
@@CODE@@
3. Fatto. Il primo avvio dura un po' di più, poi tutto come sempre.

## Cosa c'è dentro

- Una voce MAXVOLT MODS nel menu principale: l'elenco delle mod, ognuna con il suo interruttore e le sue impostazioni.
- Le mod MaxVolt vengono recuperate da sole dalle iscrizioni, gli aggiornamenti pure. Dopo l'iscrizione, una mod funziona dall'avvio successivo.
- Se c'è già un BepInEx di altre mod, resta com'è e non si rompe niente.
- Parla la lingua del gioco, tutte e 20.

## Mod MaxVolt

- Auto Sponsors: firma con i migliori sponsor alla reale portata della squadra, riscuote le ricompense delle missioni e monta dispositivi migliori.

## Come toglierla

Prima va tolta la riga di avvio, poi l'iscrizione. Con la riga ancora lì e senza iscrizione, Steam non riesce ad avviare il gioco. Per togliere anche il caricatore si cancellano winhttp.dll, doorstop_config.ini, .doorstop_version e le cartelle BepInEx e dotnet nella cartella del gioco.

## Supporto

Se le mod hanno risparmiato qualche nervo, un caffè è sempre gradito su {KOFI} ({DON} per l'Ucraina). Anche un voto e un commento sulla pagina del Workshop aiutano molto.

MaxVolt
"""

# ---------------- JA ----------------
AS["ja"] = f"""EM26 のスポンサーは、ゲーム内でどこにも説明されないルールで動いています。ゲームのコードを調べてみた結果、PR はまったく関係ありません。決め手はチーム評価とイベントマネージャーです。しかも一度断ったスポンサーは、まる一年オファーに返事をしなくなります。

毎回スポンサー画面を開いて当てずっぽうで選ぶのに疲れたので、自動でやってくれる MOD を作りました。

## 導入

1. Auto Sponsors を購読。Steam が MaxVolt Mods もあわせて提案します。この MOD には必須です。
2. 次の一行を Steam に一度だけ貼り付け：Esports Manager 2026 → プロパティ → 起動オプション。
@@CODE@@
3. 以上。初回起動は少し時間がかかりますが、その後はいつもどおりです。

この一行は一度だけ。ほかの MaxVolt MOD は購読するだけで、更新も自動で届きます。

## できること

- ゲーム内の毎日、空き枠があるか確認し、あればスポンサーに声をかけます。
- チーム評価で届く最高ランクを狙い、どうせ断るスポンサーには声をかけません。
- 同じランクの中では、各スポンサーのクエストと報酬を比較します。大会 MVP やプレーオフ進出のようなクエストがあり、チームがまだその水準にない場合、そのスポンサーは後回しになります。クエストがすべて終わるまで、スポンサーからの月額はゼロだからです。
- 断られたら、その日のうちに同じカテゴリーの次のスポンサーへ。
- クエスト報酬は自動で受け取り：資金は予算へ、機材はブートキャンプへ。
- ゲームはスポンサーの機材をインベントリに入れるだけで放置します。MOD は使用中の機材と比べ、新しいほうが良ければすぐに装備します。
- キャリアを読み込んだ瞬間から自動で動きます。F10 で現状を表示：埋まっている枠、届く最高ランク、承諾の確率。
- 設定はメインメニューの MAXVOLT MODS にあり、機能ごとにオン・オフできます。

## ゲームの実際の判定

- 各ランクにはチーム評価の下限があります：D 0、C 5、B 9、A 14、S 17。
- PR は一切見られません。
- 拒否率 = 40% − イベントマネージャーのイベント運営 ÷ 50。イベントマネージャーがいないと 10 件中 4 件が失敗、20 なら失敗ゼロ。
- スポンサーが月額を払い始めるのは、そのクエストがすべて終わってから。クエストは更新されないので、終わったスポンサーはただ払い続けるだけです。

## 完全オートパイロット（初期設定はオフ）

スポンサーのことを一切考えたくない人向け。スポンサーのクエストが尽きて報酬も受け取り済みになると、MOD は契約を解除し、同じかそれ以上のランクの新しいスポンサーと契約します。新しいクエスト、新しい報酬。正直、開発者の想定よりかなり多く稼げてしまうので、オートパイロットが勝手にオンになることはありません。

## 言語

通知と設定はゲームの言語に合わせて表示され、ゲームの全 20 言語に対応しています。

## 互換性

古いセーブもそのまま使えます。MOD はゲームのルールを変えず、スポンサー画面で手作業でもできることをするだけです。購読を外せば削除され、締結済みの契約は残ります。導入済みのほかの BepInEx MOD もそのまま動きます。

## 応援

この MOD で手間が省けたら、{KOFI} でコーヒーを一杯いただけるとうれしいです（ウクライナからは {DON}）。ワークショップでの評価やコメントも大きな励みになります。

MaxVolt
"""

HUB["ja"] = f"""MaxVolt Mods は、EM26 向けに作っている MOD すべての土台です。単体ではゲームを変えません。MOD ローダーを導入し、購読中の MaxVolt MOD をすべて読み込みます。アーカイブやフォルダーをいじらずに済むように作りました。一度設定すれば、あとは MOD ごとに購読するだけです。

## 導入

1. このアイテムを購読。
2. 次の一行を Steam に一度だけ貼り付け：Esports Manager 2026 → プロパティ → 起動オプション。
@@CODE@@
3. 以上。初回起動は少し時間がかかりますが、その後はいつもどおりです。

## 中身

- メインメニューに MAXVOLT MODS の項目：MOD の一覧と、MOD ごとのスイッチ・設定。
- MaxVolt MOD は購読から自動で読み込まれ、更新も自動です。購読すれば次回起動から動きます。
- ほかの MOD の BepInEx がすでに入っていても、そのまま残し、何も壊しません。
- ゲームの言語で表示、全 20 言語に対応。

## MaxVolt MOD

- Auto Sponsors：チームが実際に獲得できる最良のスポンサーと契約し、クエスト報酬を受け取り、より良い機材を装備します。

## 削除方法

先に起動オプションの一行を消し、そのあとで購読を外します。一行が残ったまま購読だけ外すと、Steam がゲームを起動できなくなります。ローダー本体も削除する場合は、ゲームフォルダーの winhttp.dll、doorstop_config.ini、.doorstop_version と、BepInEx・dotnet フォルダーを削除します。

## 応援

これらの MOD で手間が省けたら、{KOFI} でコーヒーを一杯いただけるとうれしいです（ウクライナからは {DON}）。ワークショップでの評価やコメントも大きな励みになります。

MaxVolt
"""

# ---------------- KO ----------------
AS["ko"] = f"""EM26의 스폰서는 게임 어디에도 설명되지 않은 규칙으로 움직입니다. 게임 코드를 뜯어본 결과, PR은 아무 영향이 없습니다. 중요한 건 팀 평점과 이벤트 매니저입니다. 게다가 한 번 거절한 스폰서는 꼬박 1년 동안 제안에 답하지 않습니다.

매번 스폰서 창을 열고 감으로 고르는 게 지겨워서, 알아서 처리해 주는 모드를 만들었습니다.

## 설치

1. Auto Sponsors 구독. Steam이 MaxVolt Mods도 함께 제안하며, 모드에 꼭 필요합니다.
2. 아래 한 줄을 Steam에 한 번만 붙여 넣기: Esports Manager 2026 → 속성 → 실행 옵션.
@@CODE@@
3. 끝. 첫 실행은 조금 오래 걸리고, 그 뒤로는 평소와 같습니다.

이 한 줄은 딱 한 번만. 다른 MaxVolt 모드는 구독만 하면 되고, 업데이트도 알아서 들어옵니다.

## 하는 일

- 게임 속 매일, 빈 자리가 있는지 확인하고 있으면 스폰서에게 연락합니다.
- 팀 평점으로 가능한 최고 등급을 노리고, 어차피 거절할 스폰서는 건너뜁니다.
- 같은 등급 안에서는 스폰서별 퀘스트와 보상을 비교합니다. 대회 MVP나 플레이오프 진출 같은 퀘스트가 있는데 팀이 아직 그 수준이 아니라면, 그 스폰서는 뒤로 밀립니다. 퀘스트를 전부 끝내기 전까지 스폰서의 월 지급은 0이기 때문입니다.
- 거절당하면 그날 바로 같은 카테고리의 다음 스폰서로 넘어갑니다.
- 퀘스트 보상은 자동으로 받습니다: 돈은 예산으로, 장비는 부트캠프로.
- 게임은 스폰서 장비를 인벤토리에 넣기만 하고 그대로 둡니다. 모드는 사용 중인 장비와 비교해서 새 장비가 더 좋으면 바로 장착합니다.
- 커리어를 불러오는 순간부터 자동으로 돌아갑니다. F10으로 현재 상태를 확인: 채워진 자리, 가능한 최고 등급, 수락 확률.
- 설정은 메인 메뉴의 MAXVOLT MODS에 있으며, 기능마다 켜고 끌 수 있습니다.

## 게임이 실제로 결정하는 방식

- 등급마다 최소 팀 평점이 있습니다: D 0, C 5, B 9, A 14, S 17.
- PR은 전혀 보지 않습니다.
- 거절 확률 = 40% − 이벤트 매니저의 이벤트 기획 ÷ 50. 이벤트 매니저가 없으면 제안 10건 중 4건이 실패하고, 20이면 하나도 실패하지 않습니다.
- 스폰서는 모든 퀘스트가 끝나야 월 지급을 시작합니다. 퀘스트는 새로 생기지 않으니, 다 끝난 스폰서는 그냥 돈만 낼 뿐입니다.

## 완전 자동 모드 (기본값 꺼짐)

스폰서 신경을 아예 끄고 싶은 분들을 위한 기능. 스폰서의 퀘스트가 바닥나고 보상까지 받으면, 모드가 계약을 해지하고 같은 등급 이상의 새 스폰서와 계약합니다. 새 퀘스트, 새 보상. 솔직히 개발자가 의도한 것보다 훨씬 많은 돈이 들어오기 때문에, 자동 모드는 절대 저절로 켜지지 않습니다.

## 언어

알림과 설정은 게임 언어를 따르며, 게임의 20개 언어를 모두 지원합니다.

## 호환성

예전 세이브도 그대로 됩니다. 모드는 게임 규칙을 바꾸지 않고, 스폰서 창에서 손으로도 할 수 있는 일만 합니다. 구독을 해제하면 제거되고, 체결된 계약은 남습니다. 이미 설치된 다른 BepInEx 모드도 계속 작동합니다.

## 후원

이 모드 덕분에 신경 쓸 일이 줄었다면, {KOFI}에서 커피 한 잔 후원은 언제나 환영입니다 (우크라이나는 {DON}). 창작마당 페이지의 평가와 댓글도 큰 힘이 됩니다.

MaxVolt
"""

HUB["ko"] = f"""MaxVolt Mods는 EM26용으로 만드는 모든 모드의 기반입니다. 그 자체로는 게임을 바꾸지 않습니다. 모드 로더를 설치하고, 구독 중인 MaxVolt 모드를 모두 불러옵니다. 압축 파일이나 폴더를 만질 필요 없도록 만들었습니다. 한 번 설정하면, 그 뒤로는 모드마다 구독만 하면 됩니다.

## 설치

1. 이 아이템 구독.
2. 아래 한 줄을 Steam에 한 번만 붙여 넣기: Esports Manager 2026 → 속성 → 실행 옵션.
@@CODE@@
3. 끝. 첫 실행은 조금 오래 걸리고, 그 뒤로는 평소와 같습니다.

## 구성

- 메인 메뉴의 MAXVOLT MODS 항목: 모드 목록과 모드별 스위치, 설정.
- MaxVolt 모드는 구독에서 자동으로 불러오고, 업데이트도 자동입니다. 구독하면 다음 실행부터 작동합니다.
- 다른 모드의 BepInEx가 이미 설치돼 있으면 그대로 두며, 아무것도 망가지지 않습니다.
- 게임 언어로 표시되며, 20개 언어를 모두 지원합니다.

## MaxVolt 모드

- Auto Sponsors: 팀이 실제로 얻을 수 있는 최고의 스폰서와 계약하고, 퀘스트 보상을 받고, 더 좋은 장비를 장착합니다.

## 제거 방법

먼저 실행 옵션의 그 한 줄을 지우고, 그다음 구독을 해제합니다. 한 줄이 남은 채로 구독만 해제하면 Steam이 게임을 실행하지 못합니다. 로더까지 지우려면 게임 폴더에서 winhttp.dll, doorstop_config.ini, .doorstop_version과 BepInEx, dotnet 폴더를 삭제합니다.

## 후원

이 모드들 덕분에 신경 쓸 일이 줄었다면, {KOFI}에서 커피 한 잔 후원은 언제나 환영입니다 (우크라이나는 {DON}). 창작마당 페이지의 평가와 댓글도 큰 힘이 됩니다.

MaxVolt
"""

# ---------------- RO ----------------
AS["ro"] = f"""În EM26 sponsorii merg după reguli pe care jocul nu le explică nicăieri. Am săpat prin codul jocului și iată ce iese: PR-ul nu contează deloc. Ce contează sunt ratingul echipei și Event Managerul. Iar un sponsor care spune nu nu mai răspunde la oferte un an întreg.

M-am săturat să deschid fereastra sponsorilor și să ghicesc, așa că am făcut un mod care se ocupă singur de asta.

## Instalare

1. Un abonament la Auto Sponsors. Steam oferă odată cu el și MaxVolt Mods, modul are nevoie de el.
2. Rândul acesta se pune o singură dată în Steam: Esports Manager 2026 → Proprietăți → Opțiuni de lansare.
@@CODE@@
3. Gata. Prima pornire durează puțin mai mult, apoi totul e ca de obicei.

Rândul se lipește o singură dată. Orice alt mod MaxVolt e doar un abonament, iar actualizările vin singure.

## Ce face

- În fiecare zi de joc verifică dacă e vreun loc liber. Dacă e, contactează un sponsor.
- Țintește cel mai înalt nivel pe care îl permite ratingul echipei și sare peste sponsorii care oricum ar spune nu.
- În cadrul unui nivel compară misiunile fiecărui sponsor și cât plătesc. Dacă sunt chestii precum MVP de turneu sau calificare în playoff, iar echipa încă nu e acolo, sponsorul respectiv ajunge la coada listei. Până nu sunt gata toate misiunile, un sponsor nu plătește nimic lunar.
- După un refuz, trece în aceeași zi la următorul din aceeași categorie.
- Încasează singur recompensele misiunilor: banii merg în buget, dispozitivele în bootcamp.
- Jocul doar aruncă dispozitivul de la sponsor în inventar și îl lasă acolo. Modul îl compară cu cel folosit acum și, dacă cel nou e mai bun, îl montează imediat.
- Merge singur imediat ce se încarcă o carieră. F10 arată situația: locuri ocupate, cel mai înalt nivel posibil și șansa unui da.
- Setările sunt în meniul principal, la MAXVOLT MODS: acolo fiecare funcție se poate porni sau opri.

## Cum decide de fapt jocul

- Fiecare nivel cere un rating minim al echipei: D 0, C 5, B 9, A 14, S 17.
- PR-ul nu e verificat deloc.
- Șansa de refuz = 40% minus organizarea de evenimente a Event Managerului împărțită la 50. Fără Event Manager eșuează 4 oferte din 10. La 20, niciuna.
- Un sponsor începe să plătească lunar doar după ce toate misiunile lui sunt gata. Misiunile nu se reînnoiesc niciodată, deci un sponsor terminat doar plătește și atât.

## Pilot automat complet (oprit implicit)

Pentru cine nu vrea deloc să se ocupe de sponsori. Când un sponsor rămâne fără misiuni și recompensele sunt încasate, modul reziliază contractul și semnează cu unul nou de același nivel sau mai sus. Misiuni noi, recompense noi. Sincer, aduce mult mai mulți bani decât au gândit dezvoltatorii, de aceea pilotul automat nu pornește niciodată singur.

## Limbi

Notificările și setările urmează limba jocului. Toate cele 20 de limbi ale jocului sunt acoperite.

## Compatibilitate

Salvările vechi funcționează. Modul nu schimbă nicio regulă a jocului: face doar ce se poate face de mână în fereastra sponsorilor. Anularea abonamentului îl elimină, contractele semnate rămân. Celelalte moduri BepInEx deja instalate merg mai departe.

## Susținere

Dacă modul a scutit câțiva nervi, o cafea e mereu binevenită pe {KOFI} ({DON} pentru Ucraina). O notă și un comentariu pe pagina din Workshop ajută și ele mult.

MaxVolt
"""

HUB["ro"] = f"""MaxVolt Mods e baza tuturor modurilor mele pentru EM26. Singur nu schimbă nimic în joc: instalează încărcătorul de moduri și aduce toate modurile MaxVolt la care există abonament. L-am făcut ca nimeni să nu mai umble cu arhive și foldere: se setează o dată, apoi fiecare mod e doar un abonament.

## Instalare

1. Un abonament la acest element.
2. Rândul acesta se pune o singură dată în Steam: Esports Manager 2026 → Proprietăți → Opțiuni de lansare.
@@CODE@@
3. Gata. Prima pornire durează puțin mai mult, apoi totul e ca de obicei.

## Ce conține

- O intrare MAXVOLT MODS în meniul principal: lista modurilor, fiecare cu comutatorul și setările lui.
- Modurile MaxVolt se încarcă singure din abonamente, actualizările la fel. După abonare, un mod merge de la următoarea pornire.
- Dacă BepInEx de la alte moduri e deja instalat, rămâne cum e și nu se strică nimic.
- Vorbește limba jocului, toate cele 20.

## Moduri MaxVolt

- Auto Sponsors: semnează cu cei mai buni sponsori la care echipa are cu adevărat acces, încasează recompensele misiunilor și montează dispozitive mai bune.

## Cum se elimină

Întâi trebuie scos rândul de lansare, abia apoi abonamentul. Cu rândul încă acolo și fără abonament, Steam nu poate porni jocul. Pentru a elimina și încărcătorul, se șterg din folderul jocului winhttp.dll, doorstop_config.ini, .doorstop_version și folderele BepInEx și dotnet.

## Susținere

Dacă modurile au scutit câțiva nervi, o cafea e mereu binevenită pe {KOFI} ({DON} pentru Ucraina). O notă și un comentariu pe pagina din Workshop ajută și ele mult.

MaxVolt
"""

for lang in AS:
    (ROOT / "AutoSponsors" / "store" / f"workshop.{lang}.md").write_text(AS[lang].replace("@@CODE@@", CODE), encoding="utf8")
    (ROOT / "MaxVolt" / "store" / f"hub.{lang}.md").write_text(HUB[lang].replace("@@CODE@@", CODE), encoding="utf8")
print("written:", ", ".join(AS))
