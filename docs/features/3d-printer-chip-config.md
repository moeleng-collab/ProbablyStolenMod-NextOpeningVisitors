# 3D打印机芯片配置

- 当前状态：**设计已按 2026-12-13（t306u）修订为「可编程芯片 + 已扫描 → 免放置配置；否则必须放入打印机」；源码已实现、规则测试与官方扫描通过；游戏内未验收**
- 目标游戏：《Probably Stolen》（本机 Managed 程序集日期 2026-12-13；对照反编译 ProgrammableChipHelper）
- 版本纪律：未升版本、未生成发布包、未上传、未提交 Git。游戏运行中时不要覆盖 Mods
- 技术手册：[3D打印机芯片配置技术手册](../technical/3d-printer-chip-config.md)
- 同日消息中的「弹药制作下线」由另一项工作负责；本文与实现**不**下线、不改弹药制作

## 动机与用户故事

原版新增 **可编程 3D 打印机芯片**（物品 ID programmable_printer_chip）：可扫描已拥有的普通打印芯片配方，再在芯片自身窗口里激活某一配方，仍需把该可编程芯片放进 3D 打印机芯片槽才能打印。官方「逐条激活 + 必须入槽」较麻烦。

经营有方原有「拖入登记 + 全店共用配置列表 + 选择」与上述能力重叠。按用户要求（t306u）调整本功能：

1. **拥有**可编程芯片，并且已经用它**扫描过**芯片（内存中有至少一条配方）之后：不必再把芯片放进 3D 打印机，即可用本模组原来的配置界面选择配方并打印。
2. **没有**可编程芯片时：仍然必须把芯片放在 3D 打印机中才能使用（恢复原版芯片槽用法）。
3. 配置列表交互仍用本模组原界面（化学制剂成型机风格的列表 +「选择」），不改成官方可编程芯片那套窗口操作来选配方开工。

## 范围与非目标

范围内：

- 官方 3D 打印机（物品 ID printer，PRINTER_TAG）。
- 功能开启时按三种运行时状态切换「免放置配置」与「必须入槽」。
- 配方列表来源：**仅**已拥有可编程芯片的扫描内存（与可编程窗口「已存配方」一致）。本店历史拖入登记（printer_chip_config.v1 UnlockedKeys）仍留在存档里供关闭功能时退还，**不再**并进配置列表（t308u）。
- 功能关闭时：完整恢复原版芯片槽与周期，并对历史解锁表执行既有退还逻辑。

非目标：

- 不改化学制剂成型机、瓶体打印机、模组制造机。
- 不改官方芯片产出种类、数量、耗材、模组、进度或品质公式。
- 不替代或禁用官方可编程芯片窗口（扫描 / 激活 / 删除仍可用）；本功能只在「已扫描」后提供更省事的打印机侧配置。
- 不在本项下线弹药制作，不改弹药芯片配方数据。
- 不升版本、不打包、不上传、不提交 Git。

## 已核对的原版可编程芯片事实

证据：对本机 Assembly-CSharp.dll（2026-12-13）反编译 ProgrammableChipHelper（分析目录 analysis/programmable-chip-v2）。

| 项目 | 值 |
| --- | --- |
| 物品 ID | programmable_printer_chip |
| 显示名键 | item_programmable_printer_chip_name（英：Programmable 3D Printer Chip） |
| 标签 | PRINTER_CHIP_TAG + PROGRAMMABLE_CHIP_TAG |
| 扫描内存 | PROGRAMMABLE_CHIP_MEMORY_STRING，分号分隔的芯片物品 ID |
| 当前激活配方 | PROGRAMMABLE_CHIP_ACTIVE_STRING |
| 复制来的进度标签列表 | PROGRAMMABLE_CHIP_COPIED_TAGS_STRING（换行分隔） |
| 「扫描全部已拥有芯片」 | ScanAllOwned → EmporiumEntry.GetAllOwnedItems()，对普通配方芯片写入其 identifier，对其他可编程芯片合并缺失内存 |
| 判定「可当作配方扫描」 | PRINTER_CHIP_TAG + PROGRESS_ITEM_TAG 且不是可编程芯片 |

### 「已扫描」如何判定（实现依据）

官方**没有**单独的「已执行过 Scan All」布尔标记。Scan / ScanAllOwned 的唯一持久结果是内存字符串变长。

因此本功能采用：

- **拥有可编程芯片**：当前店铺中，玩家拥有至少一件带 PROGRAMMABLE_CHIP_TAG 的物品（GetAllOwnedItemsByTag）。
- **已扫描**：上述可编程芯片中，PROGRAMMABLE_CHIP_MEMORY_STRING 解析后至少有 **1** 条非空芯片 ID（全店所有可编程芯片内存取并集计数）。

无法在数据层证明「已经扫完世界上每一种芯片」；用户文案中的「扫描所有芯片后」按「已对拥有的芯片做过扫描并写入内存」理解。未扫描（内存为空）时**不**开放免放置配置。

## 三种状态（玩家可见）

功能齿轮开关仍为「3D打印机芯片配置」（ModFeature.PrinterChipConfig = 20，默认开）。**关闭**时三种状态都不生效，打印机完全原版。

功能**开启**时：

### 状态 A：没有可编程芯片

- 行为：必须把芯片放进 3D 打印机芯片槽才能打印（原版槽可见、可用）。
- 不出现本模组「控制面板 / 配置列表」免放置 UI。
- 不再把拖到打印机上的芯片吃掉登记（避免与「必须放入」冲突）。历史解锁表仍保留在存档中，供日后再进入状态 C 时并入列表，或在功能关闭时按旧规则退还。

### 状态 B：有可编程芯片，但尚未扫描（内存为空）

- 行为与状态 A 相同：芯片槽原版用法，无免放置配置 UI。
- 玩家应使用官方可编程芯片：拖到其他芯片上扫描，或打开芯片窗口点「扫描全部已拥有芯片」。
- 未扫描时不提前放开免放置。

### 状态 C：有可编程芯片，且内存中已有至少一条配方

- 行为：所有 3D 打印机显示本模组原来的控制面板（「配置」+ 当前选择 + 材料/模组说明）；点「配置」打开原来的配置列表并「选择」。
- **不必**再把普通芯片或可编程芯片放进打印机即可按所选配方开工（仍走原版电源 / 输入 / 模组 / 自动周期；内部用代理芯片驱动官方进度逻辑）。
- 列表行 = 可编程芯片内存中的配方 ID（全店可编程芯片内存并集），过滤当前无法解析的定义（例如弹药制造关闭时的弹药芯片），排除 programmable_printer_chip 自身。**不再**并入历史 UnlockedKeys。
- 若隐藏槽里仍留有真实芯片，周期优先按原版使用该实体芯片；槽空时才用已选配方代理。

### 状态切换

- 买入/捡到可编程芯片并成功扫描 → A/B → C：立刻可出现配置 UI（进店、打开打印机或机器周期时重评）。
- 卖掉/失去全部可编程芯片，或删光内存 → C → A/B：配置 UI 拆除，芯片槽恢复；不因此自动退还历史解锁表（退还仍只在**关闭功能开关**时发生）。

## 开关

| 项目 | 值 |
| --- | --- |
| option id | feature.PrinterChipConfig |
| 枚举 | ModFeature.PrinterChipConfig = 20（不改编号） |
| 中文 / 英文 | 3D打印机芯片配置 / 3D Printer Chip Config |
| 默认 | 开启 |
| 关闭 | 无本功能 UI；原版芯片槽；并对历史解锁执行既有退还 |

## 与旧设计（2026-12-04）的关系

旧锁定：「去掉芯片槽，拖入唯一芯片消耗并登记，全店共用配置」。
本次在功能开启时改为由可编程芯片拥有/扫描门控；仅状态 C 使用免放置配置 UI。状态 A/B 恢复入槽。拖入消耗登记不再作为主要解锁手段（状态 C 以官方扫描内存为主，历史解锁表仅兼容旧档）。

## 失败与边界

| 情况 | 行为 |
| --- | --- |
| 功能关闭 | 原版；退还逻辑同既有手册 |
| 状态 A/B | 原版入槽；无配置窗 |
| 状态 C 列表为空 | 提示需先扫描；机器不自动打印 |
| 机器打印中 | 不可改选；不中断作业 |
| 可编程芯片在槽里打印中 | 视为忙碌，保持原版槽表现直至作业结束再切 UI |
| 弹药制造关闭 | 弹药芯片行不显示、不可选，不报错 |

## 验收清单（实现后；游戏内待测）

- [ ] 无可编程芯片：打印机有原版芯片槽，放入芯片可打印；无本配置按钮。
- [ ] 有可编程、内存空：同上；官方扫描后内存有配方。
- [ ] 有可编程且已扫描：配置 UI 出现；不放芯片也能选配方打印；列表含扫描到的芯片。
- [ ] 关掉齿轮：退还与原版槽恢复仍符合旧验收。
- [ ] 调试日志开关打开时有状态判定与模式切换日志。


## 验收失败与修复（t307u，2026-12-13）

### 现象

可编程芯片窗口显示「已存配方: 4」，但 3D 打印机仍显示原版「芯片」槽，没有配置按钮。

### 根因（Player.log 证据）

- 本地 Mods DLL 已加载（audit nextopeningvisitors v1.8.4，hash 与 20:55:49 安装一致）。
- 调试日志大量出现：scan-state owns=True scanned=0 freeSelect=False。
- 同一会话稍后也出现过：owns=True scanned=5 freeSelect=True 与 scanned=4 freeSelect=True。
- 从未出现 mode upgrade VanillaPhysical -> FreeSelect。

结论：

1. UI 未随扫描态切换：IsFreeSelectActive 在打印机窗口 Validate / MayAdd* 路径上频繁为 True，但只有 OnWrappedCycle 在 freeSelect 翻转时调用 ApplyCurrent。未进入机器周期时，界面一直停在 ApplyVanillaUi（芯片槽）。
2. 拥有/内存探测偶发漏检：仅用 GetAllOwnedItemsByTag；可编程窗口打开的那枚芯片有时短暂不在 owned 枚举里，若店里另有空的可编程芯片就会变成 owns=True scanned=0。

### 修复

- 新增 EnsureUiModeSynced：在 MayAddChip / MayAddInput / OnWrappedCycle，以及 ScanAllOwned / Scan / Delete 的 Harmony Postfix 中，FreeSelect 翻转时立刻 ApplyCurrent。
- CollectProgrammableScanState 改为遍历 GetAllOwnedItems（与原版 ScanAllOwned 一致），并额外并入 ProgrammableChipHelper 私有字段 openChip（正在打开的可编程芯片窗口）。
- 扫描态调试日志改为仅在状态变化时输出，避免刷屏。

### 未改

- 不恢复拖入消耗登记。
- 弹药制作下线（feature.AmmoManufacturing.v2）不动。
- 不升版本、不打包、不上传、不 commit。

## 问题与修复（t308u，2026-12-13）

### 现象

- 可编程芯片窗口「已存配方: 4」，条目为：铁铸10手枪框架、巢火紧凑型手枪框架、10毫米穿甲弹头、12号霰形弹头。
- 经营有方配置列表却显示 5 行，多出「“解放者”3D打印手枪」。
- 「所需物品」等说明文字在行宽内被截断，压到「选择」按钮一侧。

### 原因与证据

1. **多出来的解放者**
   - 产物物品 ID：`printed_gun`（本地化 item_printed_gun_name = “解放者”3D打印手枪）。
   - 对应芯片 ID：`printer_chip_pistol`（配置行标题走目标物显示名）。
   - 配置列表实现为 VisibleRows(UnlockedKeys, scannedMemory)：扫描内存与历史解锁表取并集。
   - 当前档 save_25.es3 的 printer_chip_config.v1 仍存有历史 UnlockedKeys；更早的 save_18 / save_23 明确含 printer_chip_pistol / printer_chip_pistol_double。
   - Player.log 在「已存配方 4」时为 scanned=4；多出的第 5 行来自并集里扫描内存之外的历史项。用户要求列表与已扫描一致。

2. **文字截断**
   - 实际打开的是化学制剂成型机风格官方面板克隆；volumeTMP / dryTMP 未开 TMP 自动换行。

### 修复

- FreeSelect 配置列表与可选集合改为仅扫描内存；UnlockedKeys 不删、不退还实体，只是不再显示。
- 官方面板 TMP 启用 enableWordWrapping；Machinery / Fallback 路径按行宽换行或加高。
- 调试日志：[printer-chip] config-rows scanned=… visible=… historicalUnlocked=…（走调试日志开关）。

## 问题与修复（t309u，2026-12-13）

### 现象

- 配置列表已正确只显示扫描到的 4 个配方（t308u 列表修复已确认）。
- 「所需物品：金属锭x1 需要…」仍在「选择」按钮之前被截断。
- 最后一张卡片下方露出「模组：金属打印模组，计算」「机数控模组」：换行后的内容画到了卡片外面。

### 原因

- 截图使用的是化学制剂成型机风格官方面板的克隆（_ChemFinisherConfigPanel / ChemFinisherElement）。
- 预制体中每张卡片 600×100；三块文字框固定宽度约 288 / 234 / 234，且关闭自动换行、开启自动字号。文字框右边缘离「选择」按钮左边缘（约 x=467.6）还有约 170–190 像素。
- t308u 只打开了 TMP 自动换行，没有加宽文字框，所以文字仍在约 234 宽处换行；文字框高度只有约 27–32，溢出模式为 Overflow，多出的行直接画在框外、卡片外，卡片高度固定 100 不变。

### 修复后的行为

- 每块文字（标题、产出、所需物品/模组）左边缘不变，右边缘延伸到该卡片「选择」按钮实际左边缘左侧 20 像素处；按按钮的实际位置测量，不用估算宽度。
- 关闭自动字号，保留当前字号并自动换行。
- 任一块文字换成多行时，该文字框高度增加到能容纳全部行；其下方的文字整体下移；卡片高度 = 卡片顶部到最后一块文字底部的距离 + 原底部留白，且不小于原来的 100。换行内容全部留在本卡片内，不压到下一张卡片，也不漏到列表下方。
- 没有换行的卡片保持原来的高度。
- 备用的机械风列表：文字宽度 = 列表宽 360 − 选择按钮 75 − 间距 4 − 20。备用自定义窗口的「选择」按钮在文字下方，文字高度按换行后的首选高度增加。
- 调试日志（受「调试日志」开关控制）：[printer-chip] card-wrap key=… buttonLeft=… targetRight=… baseHeight=… bottomPad=… cardHeightBefore=… cardHeightAfter=…，每块文字记录 left、width 前后、gapToButton、lines、height 前后。

### 未改

- FreeSelect 配置列表和可选芯片仍只来自可编程芯片扫描内存，历史 UnlockedKeys 不回到列表。
- 弹药制作下线 feature.AmmoManufacturing.v2 保持默认关。
- 版本仍为 1.8.4；不打包、不上传、不提交。
- 游戏内显示效果待用户完全退出并重启游戏后确认。

## 兼容补丁（2026-12-17）

与第三方 3D 打印机周期包装共存时，本功能仍把原版 `MachinePrinter` 周期回调留在 `onCycleEndSlotItemFunc` 调用列表上供对方发现，同时保证本模组芯片配置只执行一次周期（免放置功能开/关语义不变）。不依赖对方模组是否安装；卸载对方后本功能仍按原版+本模组逻辑工作。技术说明见 [技术手册](../technical/3d-printer-chip-config.md) 与 [compat 记录](../2026-12-17-printer-cycle-discoverability-compat.md)。

