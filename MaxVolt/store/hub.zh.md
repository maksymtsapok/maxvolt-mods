MaxVolt Mods 是我所有 EM26 模组的基础。它本身不改变游戏：负责安装模组加载器，并加载所有已订阅的 MaxVolt 模组。做它是为了不用再折腾压缩包和文件夹：设置一次，之后每个模组只需订阅。

## 安装

1. 订阅本物品。
2. 把这一行粘贴到 Steam 一次：Esports Manager 2026 → 属性 → 启动选项。
[code]"..\..\workshop\content\2749950\{HUB_ID}\MaxVolt.cmd" %command%[/code]
3. 完成。第一次启动稍慢，之后一切照常。

## MaxVolt.cmd 做什么

1. 把模组加载器（BepInEx）和 Hub 从本物品的文件夹复制到游戏文件夹，或更新它们。
2. 检查游戏版本。如果游戏已更新而模组还没更新，它会自动让模组加载器适配新版本：只需一次，大约一分钟，会有一个小窗口显示进度。它只使用本物品自带的工具（regen 文件夹），不下载任何东西。如果适配失败，就不带模组启动游戏，避免崩溃，直到模组更新。
3. 启动游戏。

它不联网，也不改动游戏文件夹以外的任何内容。它只是一个纯文本文件：右键用记事本打开，每一行都能看到。同一个文件也在 [GitHub](https://github.com/maksymtsapok/maxvolt-mods/blob/main/MaxVolt/Launcher/MaxVolt.cmd) 上。 regen\regen.ps1 也是如此，同样在 [GitHub](https://github.com/maksymtsapok/maxvolt-mods/blob/main/MaxVolt/Launcher/regen/regen.ps1) 上。

## 包含内容

- 主菜单中的 MAXVOLT MODS 入口：模组列表，每个模组都有自己的开关和设置。
- MaxVolt 模组会自动从订阅中加载，更新也一样。订阅后，下次启动即可生效。
- 如果已经装有其他模组的 BepInEx，会保持原样，什么都不会坏。
- 跟随游戏语言，20 种全部支持。

## MaxVolt 模组

- Auto Sponsors：自动签下队伍真正能拿到的最佳赞助商，领取任务奖励并装备更好的设备。
- Rewind：随时保存生涯（F5），几秒内读档（F9），每场比赛前自动备份。比赛中途崩溃时，「继续」会回到赛前而不是判负。
- Player Forge：在生涯中直接创建任意选手（F7），编辑已有选手，并用短代码分享选手。
- Auto Inbox：不再有垃圾邮件和球探推荐；机票、酒店、诉讼、只需确认的邮件和闲置资金都由模组处理。
- Cash Menu：金钱作弊菜单（F2），可增加或设定战队和青训的任意预算。默认关闭，需在 MAXVOLT MODS 中开启。

## 如何移除

先删掉启动选项里的那一行，再取消订阅。如果那一行还在而订阅已取消，Steam 将无法启动游戏。要连加载器一起移除，需在游戏文件夹中删除 winhttp.dll、doorstop_config.ini、.doorstop_version 以及 BepInEx 和 dotnet 文件夹。

## 支持

如果这些模组省下了不少心力，欢迎在 [Ko-fi](https://ko-fi.com/maxvolt) 请杯咖啡（乌克兰玩家可用 [Donatello](https://donatello.to/maksymtsapok)）。在创意工坊页面留个评分和评论也很有帮助。

源代码已在 [GitHub](https://github.com/maksymtsapok/maxvolt-mods) 开源。

MaxVolt
