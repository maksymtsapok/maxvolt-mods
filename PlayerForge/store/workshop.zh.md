**没有 [MaxVolt Mods](https://steamcommunity.com/sharedfiles/filedetails/?id={HUB_ID}) 和启动选项里的一行命令，这个模组无法运行。** 只订阅 Player Forge 不够：Steam 会给出「仅此物品」按钮，那样集线器不会被安装。

我想在阵容里看到自己、朋友或者喜欢的主播，可 EM26 做不到。所以做了 Player Forge：直接在生涯里创建选手，之后还能用一段短代码分享出去。

## 安装

1. 订阅 Player Forge 和 [MaxVolt Mods](https://steamcommunity.com/sharedfiles/filedetails/?id={HUB_ID})。在 Steam 关于必需物品的窗口里，选择两个都订阅。
2. 在 Steam 里把这一行粘贴一次：Esports Manager 2026 → 属性 → 启动选项。
[code]"..\..\workshop\content\2749950\{HUB_ID}\MaxVolt.cmd" %command%[/code]
3. 启动游戏。第一次启动会稍慢，之后一切照常。

如果之前因为其他 MaxVolt 模组已经填过这一行，订阅即可。

## 功能

- 按 F7 或顶部栏的「+ Player Forge」按钮打开模组窗口。
- 昵称、名、姓、国家、出生日期、性别、位置（AWPer、Rifler + 第二位置）、IGL、潜力以及全部 20 项属性。Quick level 一键设置所有属性。
- 选手可以作为自由球员出现，也可以直接进我的队伍或青训。
- 1.1 新增：「编辑选手」页。生涯中的任何选手——我的阵容、青训、自由球员，或通过搜索找到的任何人——都能修改上面的所有内容并换新照片。选手留在原俱乐部；自由球员可以直接签进我的队伍或青训。
- 照片可以从硬盘选，也可以用链接。模组会自动抠掉背景，并裁成头肩像，所以在资料页和比赛里都和真实选手一样。抠图在本机完成，不会上传任何东西。
- 每个创建的选手都有代码：My players → Copy code。朋友把它粘贴到 Add by code，就能在自己的生涯里得到同一个选手，照片也一起带过去。
- 如果生涯里已经有同一个选手，模组不会再造一个重复的。

## 用链接加照片

要让照片传到朋友那里，它得放在网上。我是传到 imgbb，不用注册，选「Don't autodelete」，然后复制链接。像 imgbb 这样的页面链接也可以，模组会自己在页面上找到图片。具体样子看截图。

## 原理

选手由游戏自己的生成器创建，之后和普通选手一样：成长、比赛、转会。照片存在游戏的照片文件夹里，并通过 Steam 云同步。卸掉模组后，选手仍留在生涯里。

背景由一个小型神经网络 U-2-Net 通过 ONNX Runtime 去除，所以模组大约 16 MB。如果在某台电脑上跑不起来，照片只会变成柔和边缘。卡通图和标志可以关掉抠图。

## 语言

窗口、提示和设置跟随游戏语言，支持游戏的全部 20 种语言。

## 兼容性

旧存档可以正常使用。其他 BepInEx 模组不受影响。

## 支持

如果喜欢这个模组，欢迎在 [Ko-fi](https://ko-fi.com/maxvolt) 请杯咖啡（乌克兰玩家可用 [Donatello](https://donatello.to/maksymtsapok)）。在创意工坊留个评分和评论也很有帮助。

源代码已在 [GitHub](https://github.com/maksymtsapok/maxvolt-mods) 开源。

MaxVolt
