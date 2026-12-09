MaxVolt Mods は、EM26 向けに作っている MOD すべての土台です。単体ではゲームを変えません。MOD ローダーを導入し、購読中の MaxVolt MOD をすべて読み込みます。アーカイブやフォルダーをいじらずに済むように作りました。一度設定すれば、あとは MOD ごとに購読するだけです。

## 導入

1. このアイテムを購読。
2. 次の一行を Steam に一度だけ貼り付け：Esports Manager 2026 → プロパティ → 起動オプション。
[code]"..\..\workshop\content\2749950\{HUB_ID}\MaxVolt.cmd" %command%[/code]
3. 以上。初回起動は少し時間がかかりますが、その後はいつもどおりです。

## MaxVolt.cmd がすること

1. Modローダー（BepInEx）とハブを、このアイテムのフォルダーからゲームフォルダーへコピー、または更新します。
2. ゲームのバージョンを確認します。ゲームだけが更新されてModがまだの場合は、Modローダーを新しいバージョンに自動で合わせます。1回だけ、約1分で、小さなウィンドウが表示されます。このアイテムに同梱のツール（regenフォルダー）だけを使い、何もダウンロードしません。うまくいかなかった場合は、Modが更新されるまでクラッシュしないようModなしで起動します。
3. ゲームを起動します。

インターネットには接続せず、ゲームフォルダーの外は何も変更しません。ただのテキストファイルなので、右クリックしてメモ帳で開けば全行を確認できます。同じファイルは [GitHub](https://github.com/maksymtsapok/maxvolt-mods/blob/main/MaxVolt/Launcher/MaxVolt.cmd) にもあります。 regen\regen.ps1 も同様で、[GitHub](https://github.com/maksymtsapok/maxvolt-mods/blob/main/MaxVolt/Launcher/regen/regen.ps1) にあります。

## 中身

- メインメニューに MAXVOLT MODS の項目：MOD の一覧と、MOD ごとのスイッチ・設定。
- MaxVolt MOD は購読から自動で読み込まれ、更新も自動です。購読すれば次回起動から動きます。
- ほかの MOD の BepInEx がすでに入っていても、そのまま残し、何も壊しません。
- ゲームの言語で表示、全 20 言語に対応。

## MaxVolt MOD

- Auto Sponsors：チームが実際に獲得できる最良のスポンサーと契約し、クエスト報酬を受け取り、より良い機材を装備します。
- Rewind：いつでもキャリアをセーブ（F5）、数秒でロード（F9）、毎試合前に自動コピー。試合中にクラッシュしても「続ける」で不戦敗ではなく試合前に戻ります。
- Player Forge：キャリア内で好きな選手を作成（F7）、既存の選手を編集し、短いコードで共有できます。
- Auto Inbox：スパムメールとスカウトの推薦をなくし、航空券、ホテル、訴訟、OKだけのメール、余った資金を処理します。
- Cash Menu：お金のチートメニュー（F2）。チームとアカデミーのあらゆる予算を追加・設定できます。MAXVOLT MODS でオンにするまでは無効です。

## 削除方法

先に起動オプションの一行を消し、そのあとで購読を外します。一行が残ったまま購読だけ外すと、Steam がゲームを起動できなくなります。ローダー本体も削除する場合は、ゲームフォルダーの winhttp.dll、doorstop_config.ini、.doorstop_version と、BepInEx・dotnet フォルダーを削除します。

## 応援

これらの MOD で手間が省けたら、[Ko-fi](https://ko-fi.com/maxvolt) でコーヒーを一杯いただけるとうれしいです（ウクライナからは [Donatello](https://donatello.to/maksymtsapok)）。ワークショップでの評価やコメントも大きな励みになります。

ソースコードは [GitHub](https://github.com/maksymtsapok/maxvolt-mods) で公開しています。

MaxVolt
