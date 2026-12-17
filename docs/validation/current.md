# 当前验证记录

## 2026-12-17 1.8.9 正式包（用户 t388u「帮我打包，我要上传到steam中」）

版本从 **1.8.8** 升到 **1.8.9**。清单 ModVersion、Properties/AssemblyInfo.cs、初始化日志、README.md 与 docs/README.md 均为 1.8.9。清单 ID 仍为 nextopeningvisitors。未上传 Workshop，未提交或推送 Git。

- python build.py：编译成功并安装到 Mods/NextOpeningVisitors/。构建、安装、两个发布目录和 ZIP 内 DLL 均为 713728 字节，SHA-256 114D021FF28588A365F5F89AB740BCCE94B79C329BCB90577436BC7E7D7013F4。
- python run_tests.py：PASS: 6092 assertions。
- python run_scan.py：Error none，Refused False，MethodsScanned 1827，Capabilities none，HardFlags 0，Findings 0。
- ZIP：release/NextOpeningVisitors-1.8.9.zip，272996 字节，2026-12-17 13:25:14，SHA-256 DE1B8CB0379672548147808FA0CD1F01F38AA199CF6815B0410C345F3C2D2FC7，27 个文件，清单 1.8.9。25 张贴图与 1.8.8 正式包一致。
- 正式发布目录：D:\steam\steamapps\common\Probably Stolen\release\NextOpeningVisitors。
- 详见 docs/v1.8.9-update.md。
## 2026-12-15 1.8.8 正式包（用户 t355u「帮我把模组制造商和经营有方都打一个正式包」）

版本从 **1.8.7** 升到 **1.8.8**。清单 ModVersion、Properties/AssemblyInfo.cs（FileVersion 1.8.8.0、InformationalVersion 1.8.8、AssemblyVersion 1.8.8.0）、初始化日志 Initialized: Probably Managed / 经营有方 v1.8.8、README.md 与 docs/README.md 均为 1.8.8。清单 ID 仍为 nextopeningvisitors。未上传 Workshop，未提交或推送 Git，未改 Module Crafter。

- 相对 1.8.7 正式包：双击上锁物资箱自动开锁扩展，没有对应实体钥匙卡时，可用存有该锁种次数的空白钥匙卡（已破解）hacked_blank_keycard 开箱，扣该锁种 1 次，卡保留。源码改动仅 LockedCrateAutoUnlockRules.cs、LockedCrateAutoUnlockAdapter.cs（及测试）。见 docs/v1.8.8-update.md。
- 机器兼容废料打包材料仅有设计文档，src 中无实现，未列入更新说明。
- 1.8.7 产物备份：release/backup-1.8.7-before-1.8.8/。
- python build.py 编译成功并安装到 Mods/NextOpeningVisitors/。已安装清单 1.8.8，已安装 DLL 与构建一致。
- python run_tests.py：PASS: 5928 assertions。
- python run_scan.py：Error none，Refused False，MethodsScanned 1649，Capabilities none，HardFlags 0，Findings 0。
- 打包：python analysis/pack-188.py（与 1.8.7 的 analysis/pack-187.py 同结构）。
- 发布 DLL：648,704 字节，SHA-256 3bfc56a86310cd18da5c0651ac76a1d5665c8ba4e59a5eb4316555a067381daf。
- 两处发布目录与 ZIP 逐文件哈希一致，各 27 个文件；与 1.8.7 相比只有清单与 DLL 不同，25 张贴图一致。
- ZIP：release/NextOpeningVisitors-1.8.8.zip，255,535 字节，2026-12-15 17:41:19（Asia/Shanghai），SHA-256 6277d91c8e8f8cf43375d558f6136db84124f30056e550d5731458ed679c3d8e，根目录 NextOpeningVisitors/，27 个文件。
- 玩家更新说明：release/NextOpeningVisitors-1.8.8-changelog.txt。工坊介绍草稿：release/NextOpeningVisitors-1.8.8-workshop-description-bbcode.txt。更新说明：docs/v1.8.8-update.md。
- 游戏内验收：本次打包未进游戏；已破解空白钥匙卡扣次扩展仍为游戏内未验证。


## 2026-12-14 1.8.7 正式包（用户 t344u「帮我打个正式包」）

版本从 **1.8.6** 升到 **1.8.7**。清单 ModVersion、Properties/AssemblyInfo.cs（FileVersion 1.8.7.0、InformationalVersion 1.8.7、AssemblyVersion 1.8.7.0）、初始化日志 Initialized: Probably Managed / 经营有方 v1.8.7、README.md 与 docs/README.md 均为 1.8.7。清单 ID 仍为 nextopeningvisitors。未上传 Workshop，未提交或推送 Git。

- 相对 1.8.6 正式包：杰克逊周三扩容上门；案值预测单独兼容熟练度系统与王尔德人脉拓展。见 docs/v1.8.7-update.md。
- 1.8.6 产物备份：release/backup-1.8.6-before-1.8.7/。
- 游戏正在运行（PID 15300，19:26:45 启动）。python build.py 编译成功，但复制到 Mods/NextOpeningVisitors/ 时失败：OSError [WinError 1224] 请求的操作无法在使用用户映射区域打开的文件上执行。改用 python build.py --no-install。已安装清单仍为 1.8.6，已安装 DLL 仍为 14:22:54 的开发构建（SHA-256 EECB21C1…16C5，初始化日志 v1.8.6）。
- python run_tests.py：PASS: 5919 assertions。
- python run_scan.py：Error none，Refused False，MethodsScanned 1635，Capabilities none，HardFlags 0，Findings 0。
- 打包：python analysis/pack-187.py（与 1.8.6 的 analysis/pack-186.py 同结构）。
- 发布 DLL：645,632 字节，SHA-256 aa115c0959d509552d894424539ff02dfa03ee3e877865c43bef3887236a711a。
- 两处发布目录与 ZIP 逐文件哈希一致，各 27 个文件（清单、DLL、25 张 Textures/Items）；无 .bak、pdb、源码。
- ZIP：release/NextOpeningVisitors-1.8.7.zip，254,569 字节，2026-12-14 20:46:54（Asia/Shanghai），SHA-256 770abcc572739a272519d8064117624b0fc6f0cce9c27754df4dfdfcca5807bb，根目录 NextOpeningVisitors/，27 个文件。
- 玩家更新说明：release/NextOpeningVisitors-1.8.7-changelog.txt。工坊介绍草稿：release/NextOpeningVisitors-1.8.7-workshop-description-bbcode.txt。更新说明：docs/v1.8.7-update.md。
- 游戏内验收：本次打包未进游戏。


## 2026-12-14 1.8.6 正式包（用户 t332u 要求重新升版本打包）

版本从 **1.8.5** 升到 **1.8.6**。清单 ModVersion、Properties/AssemblyInfo.cs（FileVersion 1.8.6.0、InformationalVersion 1.8.6、AssemblyVersion 1.8.6.0）、初始化日志 Initialized: Probably Managed / 经营有方 v1.8.6、README.md 与 docs/README.md 均为 1.8.6。清单 ID 仍为 nextopeningvisitors。未上传 Workshop，未提交或推送 Git，未改 Module Crafter，未改官方反应堆升级窗口。

- 相对 1.8.5 正式包：简易反应堆增强适配 2026-12-13 官方升级图；地下交易所增强修复同一类型一晚只能兑换一次。垃圾桶满导致兑换回报被销毁的问题未修复。见 docs/2026-12-14-reactor-exchange-compat.md。
- 1.8.5 产物备份：release/backup-1.8.5-before-1.8.6/。
- 游戏正在运行（PID 16684，10:45:41 启动），故 python build.py --no-install，未安装到 Mods/NextOpeningVisitors/。已安装清单仍为 1.8.5，已安装 DLL 仍为 10:43:54 的构建。
- python run_tests.py：PASS: 5831 assertions。
- python run_scan.py：Error none，Refused False，MethodsScanned 1578，Capabilities none，HardFlags 0，Findings 0。
- 打包：python analysis/pack-186.py（与 1.8.5 的 analysis/pack-185.py 同结构）。
- 发布 DLL：629,760 字节，SHA-256 d556f79566eb17718b6db35cc0e7e312d53d537340e01505956d43829695164e。
- 两处发布目录逐文件哈希一致，各 27 个文件（清单、DLL、25 张 Textures/Items）。
- ZIP：release/NextOpeningVisitors-1.8.6.zip，249,360 字节，2026-12-14 11:12:53（Asia/Shanghai），SHA-256 1299b900a8b2f8df28920861d62a151959f7604662721bf9c99ef7d474370945，根目录 NextOpeningVisitors/，27 个文件。
- 玩家更新说明：release/NextOpeningVisitors-1.8.6-changelog.txt。工坊介绍草稿：release/NextOpeningVisitors-1.8.6-workshop-description-bbcode.txt。更新说明：docs/v1.8.6-update.md。
- 游戏内验收：本次打包未进游戏。


## 2026-12-11 1.8.4 重新打包（用户 t290u 要求打包；t294u 确认保持 1.8.4）

版本保持 **1.8.4**，未升到 1.8.5，也未改回 1.8.1。清单 `ModVersion`、`Properties/AssemblyInfo.cs`（FileVersion 1.8.4.0、InformationalVersion 1.8.4、AssemblyVersion 1.8.4.0）和初始化日志 `Initialized: Probably Managed / 经营有方 v1.8.4` 均为 1.8.4。未上传 Workshop，未新建项目，未提交或推送 Git，未改 Module Crafter。清单 ID 仍为 `nextopeningvisitors`，`<Capabilities />` 为空。

- 包含 1.8.4 正式包（2026-12-10）之后的两项本地改动：
  1. 化学入门指南配方补充：去掉挂在 `UnityEngine.Localization.Settings.LocalizedStringDatabase.GenerateLocalizedString` 上的 Harmony 补丁（启用框反射权限提示的来源），改为在 `MultiPageUIManager.ShowPage` 之后直接写入四处 `BookChemistry` TMP 文本；删除 `src/ChemistryGuideReferenceText.cs`。
  2. 营养果酿造努特加：成功后除 1 个原版努特加外，原酒瓶不再 `Destroy()`，改为调用 `WineHelper.ResetToEmptyBottle(bottle)` 并清除努特加酿造标记，保留为空瓶（`wine_bottle`）。
- 旧 1.8.4 产物备份：`release/backup-1.8.4-before-repack-20261211/`，含旧 `NextOpeningVisitors-1.8.4.zip`（SHA-256 `eb7eb1558c063f8e2ed8b8987a655b79a84aa00004c52470d90f646e83c28893`）、`NextOpeningVisitors-1.8.4-changelog.txt` 和旧 `release/NextOpeningVisitors/`（DLL SHA-256 `51a04e86f96b76e34defe34d5f2907361027294f37f64f3ed9189c9e994ededb`）。
- `python build.py`：编译成功，并安装到 `Mods/NextOpeningVisitors/`。`build` 与已安装 DLL 的 SHA-256 均为 `78ab16668f4f15fc500e6d5e616d806e3881f4c25e734195fc081f5c237715ff`，605,696 字节。
- 规则回归：`PASS: 5800 assertions`。
- Pending 扫描（`PendingScan.dll`，Scanner VERSION 4）：build DLL 与 ZIP 解压出的 DLL 均为 Error `<none>`，Refused `False`，MethodsScanned `1500`，Capabilities `<none>`，Findings `0`，HardFlags `0`，Pending `0`，DeprecatedCapabilities `<none>`。官方 `tests/ScanMod.dll` 与 `python run_scan.py`：Capabilities `<none>`，Findings `0`，Refused `False`。
- 对照：备份的旧 1.8.4 ZIP 内 DLL 扫描仍为 Pending `1`、DeprecatedCapabilities `reflection-external`，点名 `ChemistryGuideTextAdapter/GenerateLocalizedStringPatch`。
- 发布 DLL 引用程序集中没有 `Unity.Localization`；DLL 字符串中没有 `LocalizedStringDatabase`；有 `ResetToEmptyBottle`。源码中营养果成功路径唯一的 `Destroy()` 是放置失败时销毁新建的努特加，不是酒瓶。
- 发布目录 `release/NextOpeningVisitors/`：`manifest.xml`、`NextOpeningVisitors.dll`、25 张 `Textures/Items/*.png`，无 PDB、源码、analysis、tests。贴图与项目 `Textures/` 逐文件哈希一致，清单与项目清单一致。
- ZIP：`release/NextOpeningVisitors-1.8.4.zip`，238,639 字节，2026-12-11 11:31:57（Asia/Shanghai），SHA-256 `b92055dab58133668d73ae8e921030312ecae3b6d57df2f4be56d4ef156c404a`，deflate，根目录 `NextOpeningVisitors/`，27 个文件。ZIP 内 DLL 与 build DLL 哈希一致。
- 玩家更新说明：`release/NextOpeningVisitors-1.8.4-changelog.txt` 与 `docs/v1.8.4-update.md` 本次未改。changelog 中营养果一条仍写“完成后酒瓶变为原版努特加”，未写保留空瓶；是否更新由用户决定。
- 游戏内验收：本次打包未进游戏。用户此前已确认化学入门指南改动“没问题了”，营养果保留空瓶“可以”。Workshop 订阅目录仍是旧 DLL `51a04e86…`，本地 `Mods/NextOpeningVisitors/` 同 ID 会优先于 Workshop。

## 2026-12-10 1.8.4 正式包（用户 t282u 要求重新打包；用户自行上传）

版本 **1.8.4**。清单、程序集版本、初始化日志此前已是 1.8.4。本次把 `README.md` 与 `docs/README.md` 的当前版本从 1.8.3 同步为 1.8.4，并把清单描述中的齿轮开关数量从 23 改为 29（目录 `FeatureCatalog.All` 现为 29 项）。未上传 Workshop，未新建项目，未提交或推送 Git。清单 ID 仍为 `nextopeningvisitors`，`<Capabilities />` 为空。

- 相对 1.8.3 正式包 ZIP：恢复配给站夜间前往、地下交易所增强（无限兑换、垃圾桶贴边彩虹、解锁后清单直显）、简易反应堆增强、调试日志、营养果酿造努特加、化学反应加速（10 倍）、化学入门指南配方补充（非反射写法）。营养果酿造努特加在待办中仍记为未测试（t258u）。
- `python build.py`：编译成功，安装到 `Mods/NextOpeningVisitors/` 失败，因为游戏正在运行并锁住了安装 DLL（WinError 1224）。`build/NextOpeningVisitors.dll` 与已安装 DLL 的 SHA-256 相同，均为 `51a04e86f96b76e34defe34d5f2907361027294f37f64f3ed9189c9e994ededb`。发布目录使用 `build` DLL。
- 规则回归：`PASS: 5809 assertions`。
- 官方扫描：Error `<none>`，Refused `False`，MethodsScanned `1500`，Capabilities `<none>`，HardFlags `0`，Findings `0`。
- 发布 DLL：606,208 字节，SHA-256 `51a04e86f96b76e34defe34d5f2907361027294f37f64f3ed9189c9e994ededb`。DLL 内无 `Traverse`、无 `Unity.Localization`。
- ZIP：`release/NextOpeningVisitors-1.8.4.zip`，241,190 字节，SHA-256 `eb7eb1558c063f8e2ed8b8987a655b79a84aa00004c52470d90f646e83c28893`，27 个文件（清单、DLL、25 张 `Textures/Items`）。
- 更新说明：`docs/v1.8.4-update.md`。玩家双语 BBCode：`release/NextOpeningVisitors-1.8.4-changelog.txt`。
- 游戏内验收：化学入门指南改写后的钩子未在本轮进游戏核对。Hook／UI 的 DLL 改动需要完全退出并重启游戏。


## 2026-12-10 调试日志开关（t246u，本地构建，已安装）

版本仍为 **1.8.3**。官方齿轮新增「调试」分组与「调试日志」开关（`ModFeature.DebugLogging = 27`，配置键 `feature.DebugLogging`，默认开启）。新增统一调试入口 `DebugLog.Log`（前缀 `[debug] `），只在该开关开启时写入。地下交易所／垃圾桶高亮的 5 处诊断日志（pending=True、pending=False、cleared、Exchange delivery recorded、shown／hidden）改走该入口；失败警告与初始化日志不变。垃圾桶贴边彩虹发光未改。未打包、未上传、未提交。

- 规则回归：`PASS: 5486 assertions`，含新增 `tests/DebugLogRulesTests.cs`（开关开启写入 1 条带前缀；关闭写入 0 条；前缀不重复；id 27 默认开启；中英文标签与分组）。
- 官方扫描：Error `<none>`，Refused `False`，MethodsScanned `1373`，Capabilities `<none>`，HardFlags `0`，Findings `0`。
- 构建并安装 DLL：`build/NextOpeningVisitors.dll` 与 `Mods/NextOpeningVisitors/NextOpeningVisitors.dll` 均为 550,400 字节，2026-12-10 06:38:37（Asia/Shanghai），SHA-256 `50f8dec0eb0f725863b2a069f8f455d8f36361c4bd284a094602bd4829658d95`。
- 游戏内验收未执行：须完整退出游戏再进，在齿轮「调试」分组确认「调试日志」开关，分别在开启与关闭时查看 F8 日志。

## 2026-12-07 恢复配给站夜间前往（1.8.3 正式包之后的本地构建，已安装）

版本仍为 **1.8.3**（未再升版）。新增齿轮开关「恢复配给站夜间前往」／`ModFeature.CommissaryNightAccess`（默认开）：上层区通过 `IsBannedCommissary` 隐藏官方配给站（Id `commissary`）时，在未选真实 `banned_commissary` 特性且已介绍邮票或夜间外出的情况下，把官方配给站重新显示在夜间目的地列表；关闭开关则完全按上层区隐藏。不修改上层区／天赋商店 DLL，不伪造第二处配给站。未打包、未上传 Workshop。

- 规则回归：`PASS: 5301 assertions`。官方扫描：Error `<none>`，Refused `False`，MethodsScanned `1290`，Capabilities `<none>`，HardFlags `0`，Findings `0`。
- 构建并安装 DLL：`build/NextOpeningVisitors.dll` 与 `Mods/NextOpeningVisitors/NextOpeningVisitors.dll` 均为 527,360 字节，SHA-256 `f89f2e290c9a4b1e4646f22c59e44979773cbc9e5f25e0d63f318a6c9c00079e`。清单 ID 仍为 `nextopeningvisitors`。
- 游戏内验收未执行：须完全重启后，在上层区存档中确认夜间列表出现配给站、其它上层区地点保留，到达后天赋商店按 PerkShop 自身逻辑出现。

## 2026-12-07 1.8.3 正式包（用户自行上传）

版本判定：既有创意工坊项目 `3829299781` 此前已发布至 1.8.2，本版升为 **1.8.3**。范围见 [1.8.3 更新说明](../v1.8.3-update.md)。未上传 Workshop，未新建项目，清单 ID 仍为 `nextopeningvisitors`。不含淫魔行商冷却兼容。

- 相对 1.8.2：一键上货对官方多样性顾客按目录 `identifier` 去重；双击上锁物资箱自动开锁（新齿轮开关，默认开）；优先到店改为动态发现电话簿官方 Supplier 的 `alias`。
- 规则回归：`PASS: 5263 assertions`。官方扫描：Error `<none>`，Refused `False`，MethodsScanned `1287`，Capabilities `<none>`，HardFlags `0`，Findings `0`。
- 发布 DLL：525,312 字节，SHA-256 `44b46549057ace1b6fa20761e473027210b4f048a630cf06d1e63b1be254f3e6`。ZIP：`release/NextOpeningVisitors-1.8.3.zip`（目录已 gitignore），209,214 字节，SHA-256 `d0d117996ea2c39f61eac2605857d2aa7d75754e08ada3e8ef747ce5387a34b6`。
- 游戏当时未在运行，已覆盖安装本地 `Mods/NextOpeningVisitors/`。完整游戏内验收待用户进行。

## 2026-12-04 1.8.2 正式包（用户自行上传）

版本判定：既有创意工坊项目 `3829299781` 此前已发布至 1.8.1，本版升为 **1.8.2**。范围见 [1.8.2 发布记录](v1.8.2.md) 与 [1.8.2 更新说明](../v1.8.2-update.md)。正式包已拆除临时打印机退还诊断日志。GitHub `main` 发布提交 `6be64f4b083703af724d15cddd943a43a6e686d4`。未上传 Workshop，未新建项目，清单 ID 仍为 `nextopeningvisitors`。

- 规则回归：`PASS: 5189 assertions`。官方扫描：Error `<none>`，Refused `False`，MethodsScanned `1253`，Capabilities `<none>`，HardFlags `0`，Findings `0`。
- 构建、发布与已安装 DLL：513,536 字节，SHA-256 `0a622eee191163628229240e3aa2bc19307317e6da75ee2aff337a534fe56642`。
- ZIP：`release/NextOpeningVisitors-1.8.2.zip`，204,172 字节，SHA-256 `76cb01f549f30ca976dad4515ef732aaacfe3cec3aa59ac3c72b5c07c6209def`，27 个文件。
- 游戏未在运行，已覆盖安装本地 `Mods/NextOpeningVisitors/`。未启动游戏。完整游戏内验收待用户进行。

## 2026-12-04 3D打印机芯片配置界面修正（已安装，待再验收）

用户 playtest 反馈：打印机窗口「配置」下列仍露出芯片槽和「尚未选择芯片」，配置窗是深色自定义列表且每行同时有「选择」和「收回」。用户已退出游戏并允许安装。未升版本、未打包、未上传、未提交 Git，未改模组制造机。

- 打印机窗口：`chip` 列改用官方成型机「控制」列名（`mech_chem_finisher_label_control`），只保留官方 `MachineryButton`「配置」（`mech_chem_finisher_btn_configure`）。原版芯片槽仍留在布局树中但 `Hide()`，不再显示槽框、背景图标或状态文字；功能关闭时 `Show()` 并恢复原槽。隐藏槽仍参与窗口投放与打印周期中的隐形代理芯片。
- 配置窗：去掉「收回」按钮。注销不再是该窗中的玩家操作；关掉齿轮「3D打印机芯片配置」时仍把已登记芯片退还到背包，再试柜台后仓。尝试复用成型机 UGUI 预制件时，官方扫描因未列入清单的引擎模块和计算类型反射拒绝，改为官方 `PixelWindow(WindowStyle.Machinery)` + `MachineryText` / `MachineryButton` / `MachineryStack`（与机器窗口同一套样式），失败时回退到无「收回」的 CustomUI 列表。
- 规则回归：`PASS: 4956 assertions`。
- 官方扫描：Error: `<none>`，Refused: `False`，MethodsScanned: `1022`，Capabilities: `<none>`，HardFlags: `0`，Findings: `0`。
- `build\NextOpeningVisitors.dll` 与已安装 `Mods\NextOpeningVisitors\NextOpeningVisitors.dll`：462,336 字节，SHA-256 `80bd80706a9331df2fe38dac02d51440b6852af57052369eb87f880e64b14221`。`manifest.xml` ID 仍为 `nextopeningvisitors`，版本仍为 1.8.1。未启动游戏。


## 2026-12-04 3D打印机芯片配置（已实现，未验收）

用户确认「按建议默认实现」后，已按 `docs/features/3d-printer-chip-config.md` 与 `docs/technical/3d-printer-chip-config.md` 实现该新功能。未升版本、未打包、未上传、未提交 Git，未改模组制造机。游戏仍在运行，**未覆盖 Mods**。

- 齿轮开关：「3D打印机芯片配置」／`feature.PrinterChipConfig`（`ModFeature.PrinterChipConfig = 20`），「物品与制造」分组，默认开启；关闭后恢复原版芯片槽，开关本身始终可见。
- 规则回归：`PASS: 4956 assertions`（此前 4773）。
- 官方扫描：Error: `<none>`，Refused: `False`，MethodsScanned: `1015`，Capabilities: `<none>`，HardFlags: `0`，Findings: `0`。
- 构建 DLL：`Modding/NextOpeningVisitors/build/NextOpeningVisitors.dll`，460,800 字节，SHA-256 `8ba2924409abd3dbe6f7405aa86e0d6b3afddbd462a45db4c382bc268400e24f`。未安装到 `Mods`。
- 游戏内配置列表、投放、存档切换与打印流程**尚未验收**。

## 2026-12-04 1.8.1 正式包（用户自行上传）

用户于约 13:05 CST Asia/Shanghai 要求打正式包并给出更新说明 BBCode，由用户自行上传。未调用 `SubmitItemUpdate` 或 `CreateItem`，未新建 Workshop 项目，未提交或推送 Git，未改模组制造机。

版本判定：本地工坊订阅 `3829299781` 的 DLL 与 2026-11-30 的 1.8.0 发布包逐字节相同（416,256 字节，SHA-256 `d02e63780c723b191bb19379e2da40c7025f50c63ddbc832d4dc02328a41e21b`），远程页面亦为 Version 1.8.0。因此已升为 **1.8.1**。范围是 1.8.0 发布之后的背包提示／开关修复、金属锭说明句，以及一键上货拆分、按钮灰态、食品标签材料和官方总计超限退回。正式包已拆除临时诊断日志且不改变上货行为；公开 BBCode 不提及该日志。不含精准吸附／滤芯对换。

- 规则回归：`PASS: 4773 assertions`。
- 官方扫描：Error: `<none>`，Refused: `False`，MethodsScanned: `870`，Capabilities: `<none>`，HardFlags: `0`，Findings: `0`。
- 构建与发布 DLL：425,984 字节，SHA-256 `28cad6ee76bab0ae020009854f921c23034241ba853005e550ec4b1c756ec06e`。ZIP：`release/NextOpeningVisitors-1.8.1.zip`，166,110 字节，SHA-256 `b91494f1e9144caa7defacf3a7de9f386ebfbecf40f5b6ac74c6e4606b75fa19`，23 个文件。清单 `ID` 仍为 `nextopeningvisitors`，`ModVersion` 为 `1.8.1`。
- **未安装 Mods**（游戏当时正在运行）。当前 Mods DLL 仍为 442,368 字节、`5c6a9627…`，与正式包不同（正式包已去掉诊断日志）。详见[1.8.1 发布记录](v1.8.1.md)。

## 2026-12-04 背包升级提示增加金属锭说明

用户于约 12:57 CST Asia/Shanghai 要求在背包升级说明文字中加一句「使用金属锭进行背包扩容」，并附上「背包（大）」的中文提示截图。本句加在升级说明块里、紧挨尺寸／档位行之后、下一档之前，不替换现有行；扩建套件仍用原来的「储藏区扩建套件：再增加 1 页」。英文对照为 `Use Metal Ingots to expand backpack size`，写入既有 `BackpackUpgradeLocalization` 的 11 种语言表，未知语言回退英文。该句属于既有升级说明，受同一条 `ShouldShowUpgradeInfo` 约束：功能关闭时不显示。不改升级公式、尺寸表、页数、读档恢复、金属锭／套件升级行为或一键上货逻辑；临时诊断日志未动。本轮不升版、不打包、不上传、不提交 Git，也不安装 Mods（游戏很可能仍在运行）。

手册已同步：`docs/technical/backpack-upgrade.md`、`docs/features/feature-settings.md`、`docs/v1.8.0-update.md`、`docs/validation/v1.8.0.md`。

- 规则回归：`PASS: 4773 assertions`，由上一构建的 4757 增加 16 条（11 种语言新键非空，以及中文原句、英文对照、未知语言回退英文、功能开启显示／关闭隐藏）。
- 官方扫描：Error: `<none>`，Refused: `False`，MethodsScanned: `898`，Capabilities: `<none>`，HardFlags: `0`，Findings: `0`。
- 构建 DLL：`Modding\\NextOpeningVisitors\\build\\NextOpeningVisitors.dll`，442,368 字节，SHA-256 `5c6a962796749e3e8f80add7c403f4fab8483705255ebf237635354fab2b6aa3`。**未安装 Mods**。`Mods\\NextOpeningVisitors\\NextOpeningVisitors.dll` 仍为上一修复的 441,344 字节，SHA-256 `fd34be0511b0db49917f3e394c0d513a16e518f36de947be044be75a99a1cff6`。清单 `ID` 仍为 `nextopeningvisitors`，`ModVersion` 仍为 `1.8.0`。未打包、未上传、未升版、未提交 Git。
- 游戏内验收：未执行。须用户完全退出后再把该 `build` DLL 装进 Mods 并完全重启。读档后悬停普通背包，升级说明块应变为：当前尺寸与等级、「使用金属锭进行背包扩容」、下一档（或尺寸满级）、页数、扩建套件行（或页数满级）。关闭「普通背包升级」后整块说明（含这一句）应隐藏。

## 2026-12-03 背包升级说明文字未随功能开关关闭

用户于约 20:44 CST Asia/Shanghai 反馈：关闭模组管理齿轮中的「普通背包升级」后，该功能的信息说明文字仍显示。已确认一键上货超额保留修复可用；用户已完全退出，并允许直接安装本修复。

根因：`BackpackUpgradeUI.CreateTooltip` 只要物品属于 9 种普通背包，就在提示中追加尺寸等级、当前／下一档尺寸、页数和扩建套件说明，没有读取 `ModFeature.BackpackUpgrade`。同时 `BackpackNativeStorageTooltipPatch` 在功能关闭时仍拦截原版 `StorageExpansionHelper.CreateTooltip`，原版提示也被挡住。金属锭与扩建套件的「可否升级」判定原先已看开关；升级公式、尺寸表、页数和读档恢复未改。

实现：新增纯规则 `BackpackUpgradeRules.ShouldShowUpgradeInfo`，仅在功能开启且目标受支持时为真。说明文字、原版提示拦截、扩建套件目标拦截和金属锭处理拦截都改走该规则。功能关闭时不再显示升级说明、不再显示升级控件，背包窗口恢复原版提示；齿轮开关本身始终可见。本轮不升版、不打包、不上传、不提交 Git。临时一键上货诊断日志未拆除，以免改到已确认可用的上货逻辑。

手册已同步：`docs/technical/backpack-upgrade.md`、`docs/features/feature-settings.md`、`docs/v1.8.0-update.md`、`docs/validation/v1.8.0.md`。

- 规则回归：`PASS: 4757 assertions`，由上一构建的 4755 增加 2 条：功能开启且目标受支持时显示说明；功能关闭或不支持物品时隐藏说明与升级 UI。既有尺寸表、页数、容量和上货规则回归通过。
- 官方扫描：Error: `<none>`，Refused: `False`，MethodsScanned: `897`，Capabilities: `<none>`，HardFlags: `0`，Findings: `0`。
- 构建并安装 DLL：`Modding\\NextOpeningVisitors\\build\\NextOpeningVisitors.dll` 与 `Mods\\NextOpeningVisitors\\NextOpeningVisitors.dll` 均为 441,344 字节，SHA-256 `fd34be0511b0db49917f3e394c0d513a16e518f36de947be044be75a99a1cff6`，二者一致。清单 `ID` 仍为 `nextopeningvisitors`，`ModVersion` 仍为 `1.8.0`。未打包、未上传、未升版、未提交 Git。
- 游戏内验收：未执行。须完全重启游戏后，在载入存档前于齿轮中关闭「普通背包升级」并应用，确认背包提示不再出现尺寸／页数说明、不能再用金属锭或扩建套件升级、原版背包行为保留，且齿轮开关仍可见；再打开开关并应用，确认说明文字与升级入口恢复。只读档不够。

## 2026-12-03 一键上货超额后保留能装下的件数（大型韧棉纤维）

用户安装 16:15 诊断日志 DLL（436,736 字节，SHA-256 `c26110a210fdacb6610ea4fcf50ccf5a2db3dbbc8aa62dbd01813c27cb7ca143`）后，发回 `stocking-debug.log`。根因已由该日志证实，不是目的地指错：

顾客杰克逊博士 / 发明家，预算 316，档位不高于预算，官方后柜台当时为空（`officialSale=0`）。候选在「储藏区（扩建）」：大型韧棉纤维 / `kotton_fiber`，8 件，规划单价 61，`plannedTake=5`。一次放入 5 件后官方总计 0→380（380÷5=76，与交易加成 +25% 相符），整批撤回，来源回到 8 件，`placedUnits=0`，且 `reverted=False` 与件数已还原不符。同一次点击（或同一秒）写了约 7 段几乎相同的会话。

手册已先更新：`docs/features/one-click-stocking-and-profit.md`、`docs/technical/one-click-stocking-and-profit.md`。实现改为：上柜后以官方总计为上限真相源；优先每次接受 1 件并在学到官方单价后收紧规划；超限只撤回装不下的件数（本例保留 4、退 1）。临时诊断日志保留，并修正 `reverted` 误报；同一帧的 `StockOnce` 重入只记日志、不再跑第二遍。本轮不升版，不改锁定出售、模组制造机或吸附剂/灌水器，不加新开关。

- 规则回归：`PASS: 4755 assertions`，含规划单价 61、上柜后官方单价 76、预算 316、规划 5 件必须保留 4、退回 1，而不是保留 0；4×76=304 允许，5×76=380 不允许。该用例在「超限则撤回整步 5 件」的旧规则下会失败。
- 官方扫描：Error: `<none>`，Refused: `False`，MethodsScanned: `896`，Capabilities: `<none>`，HardFlags: `0`，Findings: `0`。
- 构建 DLL：`Modding\\NextOpeningVisitors\\build\\NextOpeningVisitors.dll`，441,344 字节，SHA-256 `ba529d87b6dcabb02d681144406122b2056d3b2e13577513e005622dbff94112`。**不安装 Mods**（即使用户当时不在游戏中，本轮也只把 DLL 留在 `build\\`）。未打包、未上传、未升版、未提交 Git。游戏内复验须完全退出后再把该 `build` DLL 装进 Mods 并重启；只读档不够。请点一次一键上货，确认柜台上留有 4 件大型韧棉纤维、官方总计 ≤ 316、储藏区留 4 件，并核对 `stocking-debug.log`：有保留件数、总计不超上限、不是整批超额撤回；同一点击不应再出现约 7 段完整搬运会话。

## 2026-12-03 一键上货临时诊断日志（大型韧棉纤维移位未上柜）

用户完全退出并安装 15:16 的 FOOD / `UnitSaleForPlanning` DLL（421,376 字节，SHA-256 `3d3f3211255d48238407627c740347439cebad0c4d0a22e3437653474ea80d9b`）后复验。反馈：点击一键上货，大型韧棉纤维在「储藏区（扩建）」里位置变化，但没有上到柜台；并要求用日志精确排查。

场景：第 54 天周五，顾客杰克逊博士（官方发明家），买卖页，预算 316，官方总计 41，利润 23，柜台上已有一件电子元件（整洁）议价 41，「出售 1 件商品」可点，「一键上货」可点（非灰）。悬停物：大型韧棉纤维（帕斯泰尔公司），仅 `[材料]`，单价 60、总价 240（4 件堆），提示「议价（种植）」。官方 identifier 为 `kotton_fiber`（`CreateLargeKotton`，`unitValue` 60）。

本轮以临时诊断日志为主要交付，不改移动逻辑、不升版、不加开关。静态代码显示 `Counter()` 指向官方 `backInvinvElement`（与 `GetBackInvItems` 相同），尚未被日志证实或证伪「目的地其实是储藏区」或「拆分/回滚把物品放回了另一个格子」。日志路径与字段见技术手册第 11 节。

- 规则回归：`PASS: 4741 assertions`
- 官方扫描：Error: `<none>`，Refused: `False`，MethodsScanned: `883`，HardFlags: `0`，Findings: `0`。
- 构建 DLL：`Modding\\NextOpeningVisitors\\build\\NextOpeningVisitors.dll`，436,736 字节，SHA-256 `c26110a210fdacb6610ea4fcf50ccf5a2db3dbbc8aa62dbd01813c27cb7ca143`。构建时不安装 Mods（用户可能仍在游戏中）。未打包、未上传、未升版、未提交 Git。请完全退出后再安装该 DLL 并重启，点一次一键上货，然后把 `C:\\Users\\lkk\\AppData\\LocalLow\\Questing Goose Studio\\Probably Stolen\\ModData\\nextopeningvisitors\\stocking-debug.log` 发回。

用户已发回该日志；根因已证实为上柜后官方单价被交易加成抬高后整批撤回。后续修复与新构建见上文 2026-12-03「超额后保留能装下的件数」。

## 2026-12-03 带食物标签的韧棉织物无法一键上货（候选）

用户于 14:28 CST Asia/Shanghai 完全退出后，安装并试玩了 14:08 的拆堆循环 + `RefreshNow` 按钮修复 DLL（420,352 字节，SHA-256 `afa4f2e05e6bdf67f350009ded69a1c76ebd670e16330a6ca8e1fd03efd2eb1e`）。随后反馈：只有标签里带「食物」的韧棉无法一键上货，不带食物标签的可以。截图为开着的「储藏区（扩建）」窗口，提示为韬棉织物 / `kotton_fabric`，`[材料][过滤器][食物]`，单价 65、总价 11570（=178×65），「议价（餐饮）」，100 kcal，耐久 1000/1000，堆数 178。

根因（对照活代码、0.46D 官方 API，以及同局装载的熟练度模组字符串/IL，不是猜测）：

1. 官方发明家只把 MATERIAL 加入购买标签，不会把 FOOD 加入黑名单。`SetGameItemType("FOOD")` 只追加类型，不删除 MATERIAL。`IsClientBuyingThisItem` 与官方出售按钮同一套判定，材料买家对这件织物应为 true。模组收集路径也没有「有 FOOD 就跳过」的过滤器；锁定出售按 `identifier`，会同时排除带食物与不带食物的韧棉，不能解释本次差异。
2. 官方 `GetNegociatedValue()` 不乘 `unitCount`。提示里的 65 / 11570 来自另一套 `GetValue(..., singleValue)`。若规划把 11570 当成单价，剩余额度大约 171 时 `PlannedTakeCount` 为 0，整堆被跳过；不带食物标签、议价数字仍是 65 的同类堆则能上。提示行「议价（餐饮）」是熟练度系统餐饮分类的议价特征文案（`prof_feat_markup`），该模组在 `GetNegociatedValue` 前会挂百分比加成，本身不应把单价变成 11570；但规划必须能抵御「运行时读到堆叠总价」这一跳过方式。
3. 扩建储物箱是官方 `STORAGE`，不是机器；`MachineryPanelRow.CollectStorage` 会收集所有页签。不得把本次差异单独解释成「只是少扫了一页」——用户给出的差异是食物标签。

手册已先更新：`docs/features/one-click-stocking-and-profit.md`、`docs/technical/one-click-stocking-and-profit.md`。实现增加 `UnitSaleForPlanning` / `OfficialBuyerAcceptsItemTypes` / `IsEdibleProduceStockableForMaterialBuyer`，收集候选时写入还原后的规划单价；运行时仍调用官方 `IsClientBuyingThisItem`。本轮不升版，不改锁定出售文件，不改模组制造机。

- 规则回归：`PASS: 4741 assertions`，含 MATERIAL+FILTER+FOOD、178 件、11570/65、材料买家、剩余 171 必须可上货；真单价 65 不得被误除；官方黑名单含 FOOD 或额度不够一件时仍不可上。该用例在用 11570 当单价时会失败。
- 官方扫描：Error: `<none>`，Refused: `False`，MethodsScanned: `854`，HardFlags: `0`，Findings: `0`。
- 构建 DLL：`Modding\\NextOpeningVisitors\\build\\NextOpeningVisitors.dll`，421,376 字节，SHA-256 `3d3f3211255d48238407627c740347439cebad0c4d0a22e3437653474ea80d9b`。`构建时游戏未在运行，build.py 已同时安装到 Mods\\NextOpeningVisitors\\，与 build 哈希一致。` 未打包、未上传、未升版、未提交 Git。游戏内复验须完全退出后再安装并重启；只读档不够。请复验：带食物标签的韧棉能按额度一键上柜；不带食物标签的韧棉、一次点击拆够件数、满额取回后按钮可点、锁定出售与机器排除仍正常。

## 2026-12-03 一键上货拆堆：一次点击件数与满额取回后按钮（候选）

用户于 13:43 CST Asia/Shanghai 完全退出重启并验收了装进 `Mods\NextOpeningVisitors\` 的拆堆一键上货 DLL（418,304 字节，SHA-256 `a9473e837247621738b858b9fd9b625cb066b5124523b36331458e523dfe91b1`）。13:54 反馈两个实机问题：点一次一键上货只会拆一件上去；价格到顶后若从柜台收回物品，一键上货按钮一直灰色不可点。

根因（对照活代码与 0.46D 官方 API，不是猜测）：

1. 规划本身已是对应件数（`PlannedTakeCount(34, 65, 1, 200, 72) == 3`，规则测试已覆盖）。搬运路径把单次 `GraphUtils.TryAcceptAll(counter, item, planned)` 的 leftover==0 当成唯一成功条件，leftover>0 就撤回并可能提前结束本轮。官方 `GameItem.MaxNumAdd` 在库存与物品都没有 `maxSlotAmountItemFunc` 时默认每槽 1 件；后柜台 `EmporiumEntry.backInvinvElement` 只设置了 `slotPriorityFunc`。因此 `TryAcceptAll(..., 3)` 常常只放入 1 件并返回 leftover=2。撤回 `GetSplitItem` 新件若无法并回原堆，1 件会留在柜台，适配器因官方总计已变而 `return`，玩家看到点一次只上一件。
2. 按钮 `SetInteractable` 原先只写在 `BuildBuying` 后缀。官方 `RefreshNow` 仅当 `BuildSignature` 变化时才 `Rebuild`；该签名含柜台物品哈希与 `GetNegociatedValue()`（不乘 `unitCount`），不含件数。从柜台取回物品后若 Rebuild 被跳过，满额时写入的灰色状态会一直留下。

手册已先更新：`docs/features/one-click-stocking-and-profit.md`、`docs/technical/one-click-stocking-and-profit.md`。实现改为循环官方转入直到规划件数用尽，未超上限的部分转入保留；并在 `RefreshNow` 后缀重算共享按钮可点状态。本轮不升版，不改锁定出售文件。

- 规则回归：`PASS: 4728 assertions`，含（a）34x65、额度 200 在官方每次只收 1 件时累计落实 3 件而不是 1 件；（b）满额后移走柜台物品、剩余额度与可上货品仍在时按钮可点状态重新为真，且不要求先官方 Rebuild。
- 官方扫描：Error: `<none>`，Refused: `False`，MethodsScanned: `850`，Capabilities: `<none>`，HardFlags: `0`，Findings: `0`。
- 构建 DLL：`Modding\\NextOpeningVisitors\\build\\NextOpeningVisitors.dll`，420,352 字节，SHA-256 `afa4f2e05e6bdf67f350009ded69a1c76ebd670e16330a6ca8e1fd03efd2eb1e`。构建时游戏正在运行（Probably Stolen.exe PID 27580），未覆盖安装 Mods（Mods 仍为 13:43 验收的 418,304 字节，`a9473e83…`）。游戏内复验须完全退出后再把该 DLL 装进 Mods 并重启；只读档不够。未打包、未上传、未升版、未提交 Git。

## 2026-12-03 stack split stocking

User request 13:27 CST Asia/Shanghai: one-click stocking should split stacked items to the needed quantity on the counter. Planner uses official unit GetNegociatedValue times take count; move uses GraphUtils.TryAcceptAll(counter, item, take) / GetSplitItem. No new toggle, no version bump. Lock-for-sale files were not edited (live hook is the standalone window, later than PlanLockRow). The 13:43 install was playtested at 13:54 and found the two regressions above; do not treat that hash as the current fix candidate.


## 2026-11-30 1.8.0 最终正式包

用户明确要求打 `1.8.0` 正式包并自行更新 Steam。最终范围包含普通背包尺寸／页数升级、1ml 滴管精准计量与 µl 显示、一键上货组合与可调搜索上限、堆叠预算撤回修复、18 项独立开关及 36×36 夜猫子图标。中英双语完整工坊文本和更新说明 BBCode 已同步。

- 规则回归：`PASS: 4700 assertions`。
- 官方扫描：Error: `<none>`，Refused: `False`，MethodsScanned: `825`，Capabilities: `<none>`，HardFlags: `0`，Findings: `0`。
- 构建、安装与发布 DLL：416,256 字节，SHA-256 `d02e63780c723b191bb19379e2da40c7025f50c63ddbc832d4dc02328a41e21b`，三者一致。
- 项目、安装与发布清单：2459 字节，SHA-256 `555606077408a0c4970aeeb512772a69ec3a039bf6287f612434b1c725e62feb`，三者一致。
- 发布目录：`release/NextOpeningVisitors/`，23 个文件、427,914 字节，仅含清单、DLL 和 21 张必需贴图。
- ZIP：`release/NextOpeningVisitors-1.8.0.zip`，159,126 字节，SHA-256 `dea3332811a2b501a4b52e689a253efee843bb4bd1365cf4fa9e6fd4bf004579`；完整性和 23 个条目逐字节核对通过。
- 更新说明：`release/NextOpeningVisitors-1.8.0-changelog.txt`，中英双语 BBCode，不进入 ZIP。完整工坊文本：`WORKSHOP_DESCRIPTION_BBCode.txt` 与 `WORKSHOP_DESCRIPTION.md`。
- 用户已复测一键上货堆叠预算修复并反馈「暂时没问题了」。其他未逐项场景不因正式打包自动视为通过，详见[最终发布记录](v1.8.0.md)。
- Workshop：未上传，未调用 `CreateItem` 或 `SubmitItemUpdate`，由用户自行更新既有项目 `3829299781`。GitHub：已推送 `main` 到 `moeleng-collab/ProbablyStolenMod-NextOpeningVisitors`，发布提交 `44dd613f239f8cab13f81c979468e3da68030fb2`，远程哈希已核对一致。

## 2026-11-30 夜猫子图标替换（本地资源）

按用户提供的新图片替换 `Textures/Items/night_owl_icon.png`：36×36 绿色像素猫头鹰，210 字节，SHA-256 `4fc43da2d07ba7764712397a25f0b421f1169eedd749e5c82f90c1daeb6f662e`。未缩放、未改颜色，加载路径与代码不变；旧 19×19 月亮图标仅作工作区临时备份。

- 游戏未运行，已执行 `build.py` 完成本地安装；源文件与安装图标逐字节一致，上述哈希相同。
- 构建和安装 DLL 保持 SHA-256 `d02e63780c723b191bb19379e2da40c7025f50c63ddbc832d4dc02328a41e21b`，本次未改程序逻辑，未重复执行规则测试或官方扫描。
- 版本保持 `1.8.0`，未生成发布目录或 ZIP，未上传 Workshop，未提交或推送 Git。
- 游戏内验收：未执行。需在开局特性页确认新图标实际显示、清晰度、透明背景及无默认人物回退；文件安装一致不证明游戏内像素已通过。

## 2026-11-30 一键上货堆叠合并超预算修复（候选构建）

用户实机截图显示默认「不高于顾客预算」下，预算 `1947`、官方总计 `1959`，超出 `12`。定位到最后的穿甲弹并入柜台已有弹药堆叠：官方 `SlotMarker.StackItemUnchecked` 全部合并后来源 `unitCount` 变为 `0` 并从原库存 Expel，旧代码以来源 `IsOnCounter(item) == false` 误判为摆放失败，跳过官方总计复核。配置解析与预算公式不是本次根因。

修复后，直接放入、部分／全部堆叠合并和分裂克隆都执行同一预算检查。超额或部分摆放时，按差额只退回本次堆叠新增量，撤回新增根物品和分裂克隆，不动柜台原有堆叠；复核回到操作前总额，撤回不完整则警告并停止本回合后续移动。

- 规则回归：`PASS: 4700 assertions`，新增截图 `1881 ≤ 1947`、`1959 > 1947` 边界、完整堆叠成功判定、部分摆放拒绝及仅撤回新增堆叠数量用例；全部既有功能回归通过。
- 官方扫描：Error: `<none>`，Refused: `False`，MethodsScanned: `825`，Capabilities: `<none>`，HardFlags: `0`，Findings: `0`。
- 构建与安装 DLL：416,256 字节，SHA-256 `d02e63780c723b191bb19379e2da40c7025f50c63ddbc832d4dc02328a41e21b`；项目与安装清单逐字节一致，SHA-256 `555606077408a0c4970aeeb512772a69ec3a039bf6287f612434b1c725e62feb`。
- 本地安装：游戏未运行，已完成；构建与安装逐字节一致，版本保持 `1.8.0`。未生成发布目录或 ZIP。
- 游戏内验收：**用户于 2026-11-30 21:27 复测后反馈「暂时没问题了」**，记录为该用户场景下修复生效。未提供逐项数据，因此完整堆叠边界、部分堆叠、分裂克隆、撤回失败保护及 1%/5%/10% 档位仍未单独验收；编译、扫描和纯规则不替代这些场景。
- Workshop：未上传，未新建项目；由用户自行更新既有项目 `3829299781`。Git：未提交或推送。

## 2026-11-30 滴管双击提示与 µl 容量显示（候选构建）

根据实机截图，原版 `WaterHelper.CreateWaterContainerTooltip` 用 `F0` 格式化 ml，导致不足 1ml 显示为 `0 ml / 1 ml`。现仅对功能开启的 `1ml_dropper` 替换该容量行：实际量 `<1000` 时显示整数 `µl`，如 `250 µl / 1 ml`，满管显示 `1 ml / 1 ml`；原进度条、扫描结果和调试信息保留，异常或其他物品回退原版。中英文计量提示由右键「使用」改为「双击调整」，原版双击激活路径已核对；右键「使用」入口仍保留。

- 规则回归：`PASS: 4696 assertions`，新增 `0 / 1 / 250 / 999 / 1000 µl` 容量格式、负数与非整数 ml 格式、中英文双击提示断言；既有滴管转移与全部功能回归通过。
- 官方扫描：Error: `<none>`，Refused: `False`，MethodsScanned: `822`，Capabilities: `<none>`，HardFlags: `0`，Findings: `0`。
- 构建与安装 DLL：415,232 字节，SHA-256 `e7d4ef0f74d8c15cbecc3dafd78defb72113cd98be86219a1c0380acd9637b4a`；项目与安装清单逐字节一致，SHA-256 `555606077408a0c4970aeeb512772a69ec3a039bf6287f612434b1c725e62feb`。
- 本地安装：游戏未运行，已完成；构建与安装逐字节一致，版本保持 `1.8.0`。未生成发布目录或 ZIP。
- 游戏内验收：未执行。需分别查看空管、`250 µl`、`999 µl` 和满管 tooltip，确认不再显示 `0 ml / 1 ml`，并验证双击打开窗口、右键入口、扫描信息、功能关闭回退及其他容器显示。
- Workshop：未上传，未新建项目；由用户自行更新既有项目 `3829299781`。Git：未提交或推送。

## 2026-11-30 一键上货搜索上限改为数字输入框（候选构建）

根据实机截图，官方 `ModConfigWindow` 会把带 `HasRange` 的整数配置画成不显示当前值的滑条。`stockingExactCandidateLimit` 和 `stockingExactStateLimit` 已改为官方原生数字输入框，直接显示并编辑当前数值。实现不再向官方 `Define(int)` 传范围，改由模组在登记、变更和应用配置时钳制：候选 `0–100000`、状态 `0–10000000`；非整数输入由官方恢复当前值，超界值自动回到边界。默认 `96 / 5000`、任一 `0` 关闭精确搜索、全局保存和立即生效规则不变。

- 规则回归：`PASS: 4693 assertions`，新增输入上限钳制；既有精确组合、零值回退、滴管计量及全部功能回归通过。
- 官方扫描：Error: `<none>`，Refused: `False`，MethodsScanned: `818`，Capabilities: `<none>`，HardFlags: `0`，Findings: `0`。
- 构建与安装 DLL：413,696 字节，SHA-256 `42ed1171fce52c5843a3f5f3321f93990feafca3df7ee60061ebcfccbceb6824`；项目与安装清单逐字节一致，SHA-256 `555606077408a0c4970aeeb512772a69ec3a039bf6287f612434b1c725e62feb`。
- 本地安装：游戏未运行，已完成；构建与安装逐字节一致，版本保持 `1.8.0`。未生成发布目录或 ZIP。
- 游戏内验收：未执行。需打开齿轮确认两个输入框可见当前值，分别输入 `0`、`32 / 1000`、边界值、超界值和非数字，检查应用、重启保存与恢复默认。编译和扫描不证明实际输入体验已通过。
- Workshop：未上传，未新建项目；由用户自行更新既有项目 `3829299781`。Git：未提交或推送。

## 2026-11-30 1ml 滴管精准计量（候选构建）

仅对原版 `1ml_dropper` 增加精准计量：右键原生「使用」打开窗口，整数滑条和数值输入均为 `1–1000 µl`，同时显示三位小数 ml。计量标签 `NEXTOPENING_DROPPER_AMOUNT_UL` 按滴管实例保存，缺省 `1000 µl`；空滴管吸取和非空滴管挤出都不超过设定，来源余量与目标空间仍优先限制。齿轮新增第 18 项独立开关「1ml 滴管精准计量」，默认开启；关闭后移除入口和 tooltip、关闭窗口并恢复原版转移。5ml 滴管和其他容器不改。原版成分拆分、过滤、温度、特征和音效路径保留。

- 规则回归：`PASS: 4692 assertions`，覆盖物品精确匹配、`1 / 999 / 1000 µl`、非法输入、双向转移、来源不足、目标空间不足、双滴管来源设定、开关回退、默认原版行为、18 项功能目录和 11 语文本。
- 官方扫描：Error: `<none>`，Refused: `False`，MethodsScanned: `808`，Capabilities: `<none>`，HardFlags: `0`，Findings: `0`。
- 构建与安装 DLL：412,160 字节，SHA-256 `37b5b3f764f3090d3e8727cfe160b63a3b4c5cd8f1156a0e3c4314cef50568cd`；项目与安装清单逐字节一致，SHA-256 `555606077408a0c4970aeeb512772a69ec3a039bf6287f612434b1c725e62feb`。
- 本地安装：游戏未运行，已完成；构建与安装逐字节一致，版本保持 `1.8.0`。未生成发布目录或 ZIP。
- 游戏内验收：未执行。需验证右键入口、滑条拖动、数值输入、四种刻度下的真实液体差量、混合液体与过滤、连续拖放、存档恢复、开关清理、5ml 排除、11 语言和 UI 缩放。编译与扫描不证明滑条像素或液体守恒已通过。
- Workshop：未上传，未新建项目；由用户自行更新既有项目 `3829299781`。Git：未提交或推送。功能与技术细节见[滴管精准计量](../features/dropper-measurement.md)。

## 2026-11-30 一键上货搜索上限可配置（候选构建）

一键上货先精确匹配当前档位允许的剩余额度，找不到精确组合才按占格从大到小；超预算 1%/5%/10% 的精确目标是各自向下取整后的上限。齿轮「交易与柜台」新增候选上限 `stockingExactCandidateLimit`（默认 `96`，范围 `0–100000`）和状态上限 `stockingExactStateLimit`（默认 `5000`，范围 `0–10000000`）。默认组合最坏约 48 万次状态检查；任一设为 `0` 都直接关闭精确搜索，只按大格优先回退。两项全局保存、对所有存档生效，「应用」后立即生效，无需重启；恢复默认回到 `96 / 5000`，「全部关闭」不改数值。工具箱内工具仍排除，工具箱本体和真正机器保护逻辑不变。背包 1.8.1 页签候选修复也包含在本构建中。

- 规则回归：`PASS: 4535 assertions`，覆盖精确组合优先、大格回退、零空间、零预算、确定性、工具箱排除、默认与动态搜索上限、任一上限为零时关闭精确搜索、负数钳制，以及四个新标签／提示的 11 语言非空和英文回退。
- 官方扫描：Error: `<none>`，Refused: `False`，MethodsScanned: `765`，Capabilities: `<none>`，HardFlags: `0`，Findings: `0`。
- 构建与安装 DLL：397,312 字节，SHA-256 `7d90b7a180cbfa93e10863cf939d6cfcda1fcefcbef9a02d2b9abfbf178320e3`；项目与安装清单逐字节一致，SHA-256 `6520b1fb67585ae3c8787539040b5c514c9165d5be5b5a6a9ce9635818a305f1`。
- 本地安装：已完成，构建与安装逐字节一致，版本保持 `1.8.0`。未生成发布目录或 ZIP。
- 游戏内验收：未执行。需在齿轮中确认两个整数项及提示，修改并应用后验证立即生效、重启后保留、恢复默认回到 `96 / 5000`，并分别设为 `0` 验证大格优先；同时复验精确组合、工具箱排除和背包第一页。卡顿是否改善尚未得到实机确认。
- Workshop：未上传，未新建项目；由用户自行更新既有项目 `3829299781`。Git：未提交或推送。详见[一键上货候选构建验证记录](v1.8.0-stocking.md)。

## 2026-11-30 1.8.0 普通背包尺寸与页数升级

仅 9 种普通背包开放升级：金属锭按独立尺寸表升级 3 次；储藏区扩建套件每套 +1 页、最多 5 页。所有页共享尺寸，升级顺序不影响容量；等级、页数与页名按实例保存。齿轮新增独立开关，关闭后禁止新升级但继续恢复既有状态。加页背包在一键上货中不再被误判为机器，原版金属锭与储物区套件行为不新增或缩减。

- 规则回归：`PASS: 4430 assertions`，覆盖 9×4 档尺寸、27 次升级增量、宽高不降、累计扩容顺序、1–5 页、满级容量、排除项、11 语言、设置和加页背包机器判定。
- 官方扫描：Error: `<none>`，Refused: `False`，MethodsScanned: `737`，Capabilities: `<none>`，HardFlags: `0`，Findings: `0`。
- 构建、安装与发布 DLL：386,048 字节，SHA-256 `c5abb03227dc9e7394cc11ac3ec453ae5d41de4f1e5e15c8f0df91f146da7b6e`，三者逐字节一致。
- 项目、安装与发布清单：2109 字节，SHA-256 `6520b1fb67585ae3c8787539040b5c514c9165d5be5b5a6a9ce9635818a305f1`，三者逐字节一致。
- 发布目录：23 个文件、397,363 字节，仅含清单、DLL 与 21 张必需贴图；源贴图、安装贴图与发布贴图一致。
- ZIP：`release/NextOpeningVisitors-1.8.0.zip`，149,197 字节，SHA-256 `d57059b9c127234b4782039a4733f305dbad95a8836ecdd64ae7a29db4a83fd2`；完整性通过，23 个条目与发布目录逐字节一致。
- 本地安装：**已完成**。用户退出游戏后已备份旧安装至 `.kimi-tmp/backpack-upgrade/pre-1.8.0-install/`，并覆盖 `Mods/NextOpeningVisitors/`；安装 DLL 与清单哈希同上。
- 游戏内验收：未执行。启动游戏后需复查 9 种尺寸表、5 页上限、材料不消耗边界、页名和各页物品存档恢复、开关、11 语言、一键上货及原版金属锭／套件行为。
- Workshop：未上传，未新建项目；由用户自行更新既有项目 `3829299781`。Git：未提交或推送。详见[1.8.0 发布记录](v1.8.0.md)。

## 2026-11-29 动态电话冷却兼容

冷却清除不再按电话号码白名单判断目标：`phoneClientType == Supplier` 或 `alias` 非空的官方／第三方联系人均可纳入。原版五人的预约映射仅作回退；第三方 `alias` 直接匹配未来到访 ID。无别名 Supplier 在未来队列非空时因预约归属无法验证而保守跳过，队列为空时可重置；Wild 等非商人不受影响。第三方完全绕过 `StorePhoneClient` 私有实现的兼容性不作承诺。

- 规则回归：PASS: 4144 assertions，覆盖动态 Supplier、别名商人、非商人排除、未知预约保护、重复重置与原版回退。
- 官方扫描：Error: none，Refused: False，MethodsScanned: 684，Capabilities: none，HardFlags: 0，Findings: 0。
- 构建：368,640 字节，SHA-256 `edb2b8fc0a880695f36d8f082b77d5ed55f74056f0e455744cf12c1d4ef3113a`。
- 本地安装：已完成。用户退出游戏后于 2026-11-29 覆盖 `Mods/NextOpeningVisitors/NextOpeningVisitors.dll`，构建与安装均为 368,640 字节，SHA-256 均为 `edb2b8fc0a880695f36d8f082b77d5ed55f74056f0e455744cf12c1d4ef3113a`。
- 版本与发布：清单仍为 1.7.6；未更新发布目录或 ZIP，未上传 Workshop，未提交或推送 Git。
- 游戏内验收：未执行。安装后需复查原版冷却清除，并使用一个按官方 `StorePhoneClient` 注册、带 Supplier 或 alias 的第三方电话商人验证；未知别名且队列非空时应保留冷却。

## 2026-11-28 1.7.6 发布

清单、程序集与初始化日志已同步为 1.7.6 / 1.7.6.0 / v1.7.6，目标游戏仍为 0.46D。纳入扩建储物箱内日用品一键上货修复。用户于 20:44 在升版前构建中实机反馈“没问题了”；升版后的完整游戏内回归未重新执行。

- 升版后规则回归：PASS: 4135 assertions。
- 官方扫描：Error: none，Refused: False，MethodsScanned: 680，Capabilities: none，HardFlags: 0，Findings: 0。
- 构建、安装与发布 DLL：367,616 字节，SHA-256 `d66a0fb1fecae34d70e5cdf2b54f438867223e41f916ea070406daf90fc70b7e`，三者逐字节一致。
- 项目、安装与发布清单：1727 字节，SHA-256 `fa195bd2436e29ca064be092485082b43d3d23d8b04059285e103130cf637135`，三者逐字节一致。
- 发布目录：23 个文件、378,549 字节，仅含清单、DLL 与 21 张必需贴图；活源、安装和发布贴图一致。
- ZIP：`release/NextOpeningVisitors-1.7.6.zip`，142,501 字节，SHA-256 `42e2b7afc0b6e37d4aaeea25a6150e2512ad6361d099c6bfef1de5b587e5b9ad`；完整性通过，23 个条目与发布目录逐字节一致。
- Workshop：未上传，未调用 `SubmitItemUpdate` 或 `CreateItem`，未新建项目；由用户自行更新既有项目 `3829299781`。Git：未提交或推送。详见[1.7.6 发布记录](v1.7.6.md)。

## 2026-11-28 储物箱日用品上货修复

用户截图中的日用品位于扩建储物区。官方 `ShipSystemDirectory` 的储物箱类型为 `STORAGE`，扩建后窗口会变成 `MachineryPanelRow`；原机器保护逻辑把任何该窗口类型都当成机器，导致储物箱内物品整箱跳过。现仅对 `STORAGE` 类型豁免窗口判定，允许递归其中商品；`machinery` / `STANDARD_MACHINE_TAG` / `MACHINE` / `RAS_TAG` 仍优先排除，机器内部件保护不变。

- 规则回归：PASS: 4135 assertions，新增 STORAGE 扩建面板可递归，以及机器标签、MACHINE 类型仍优先的回归用例。
- 官方扫描：Error: none，Refused: False，MethodsScanned: 680，Capabilities: none，HardFlags: 0，Findings: 0。
- 本地安装：游戏当时未运行，已覆盖 `Mods/NextOpeningVisitors/NextOpeningVisitors.dll`，构建与安装 SHA-256 均为 `6de88d8636ccda3fc8f3578a413d8885e0846d4774064c3bad04f3e161742db1`。
- 版本与发布：清单仍为 1.7.5；未更新发布目录或 ZIP，未上传 Workshop，未提交或推送 Git。
- 游戏内验收：未执行。需完全重启后，在同一收购日用品场景中确认储物箱内商品可一键上柜，并复查 RAS 水箱等机器内部件仍不被取走。

## 2026-11-28 1.7.5 发布

清单、程序集与初始化日志已同步为 1.7.5 / 1.7.5.0 / v1.7.5，目标游戏仍为 0.46D。纳入独立原生右键锁定窗口及实际占格高亮外轮廓。用户于 19:26 在升版前独立窗口构建中实机反馈“没问题了”；升版后的完整游戏内回归未重新执行。

- 升版后规则回归：PASS: 4131 assertions。
- 官方扫描：Error: none，Refused: False，MethodsScanned: 680，Capabilities: none，HardFlags: 0，Findings: 0。
- 构建、安装与发布 DLL：367,616 字节，SHA-256 `ae635c359ddaf7ddeb8ad5f603074bdf251dd088526e4d53f9eda573248b4012`，三者逐字节一致。
- 项目、安装与发布清单：1727 字节，SHA-256 `96085b9b5885a81765b016290fefec18e7e38edf7b07be2fdab2cb4bdd2e7561`，三者逐字节一致。
- 发布目录：23 个文件、378,549 字节，仅含清单、DLL 与 21 张必需贴图；活源、安装和发布贴图一致。
- ZIP：`release/NextOpeningVisitors-1.7.5.zip`，142,444 字节，SHA-256 `3fd481b0236679efa7fed9097d2394c363d06ff48b97e9140d38a511172111f9`；完整性通过，23 个条目与发布目录逐字节一致。
- Workshop：未上传，未调用 `SubmitItemUpdate` 或 `CreateItem`，未新建项目；由用户自行更新既有项目 `3829299781`。详见[1.7.5 发布记录](v1.7.5.md)。
- GitHub：已推送 `main` 到 `moeleng-collab/ProbablyStolenMod-NextOpeningVisitors`，发布提交 `bd0a5c3386a762dbcb877d47ab3ba44dda55f6d1`；远程清单已确认 `ModVersion` 为 1.7.5。

## 2026-11-28 17:27 standalone lock window

17:26:22 日志显示 `The official item context grid was not extended to 9 rows`，因此 17:20 版本在读取槽位之前就已退出，按钮从未创建。现彻底移除网格 Transpiler、槽位读取和落位规则，改为本功能自己的原生单行 `PixelWindow` + `RichTextElement`：初始化时只读取官方窗口引用，官方 `PixelWindow.Show` 后缀把本功能窗口显示在整个官方菜单下方，`PixelWindow.Hide` 后缀同步关闭。官方网格、官方 `childElement` 和全部已有按钮均不修改。点击继续由 `TriggerButton` 前缀处理。

- 规则回归：PASS: 4131 assertions，覆盖独立窗口策略、防重入、对象身份与按官方实测高度计算下方平移。
- 官方扫描：Error: none，Refused: False，MethodsScanned: 680，Capabilities: none，HardFlags: 0，Findings: 0。
- 构建 DLL：367,616 字节，SHA-256 `6a48cca49f8f8e9b1df815d555c815db5a41f8b5335e1fa3f89bb700c7469452`。
- 本地安装：游戏当时未运行，已覆盖 `Mods/NextOpeningVisitors/NextOpeningVisitors.dll`，构建与安装哈希一致。清单仍为 1.7.4 / 0.46D；未更新发布包，未上传 Workshop，未提交或推送 Git。
- 游戏内验收：未执行。初始化应记录 `standalone window prepared`，右键应记录 `standalone row shown below the official menu` 及实际宽高、激活状态。仍需用户确认像素可见、位置与点击；编译和扫描不证明 UI 正确。

## 2026-11-28 17:20 lock-row append-after-pin

17:19:16 重启后的最新日志仍进入“无安全空位”分支，证明 17:13 的“前七行恰有一个空位便压缩”假设不足以覆盖真实布局。现放弃全部槽位搬移：Transpiler 将物品菜单扩为 1×9，完整读取槽位，按 `nodeButtonPin` 找到固定，只把 `nodeButtonLockStocking` 追加到固定之后第一个 `null` 空槽；已有锁定行则复用。官方和其他 Mod 的按钮均不移动、不拆卸、不销毁，未使用的末尾行由官方布局折叠。失败与成功日志均包含带行号的完整 9 槽快照。

- 规则回归：PASS: 4145 assertions，覆盖普通第 8 行、固定位于第 8 行时使用第 9 行、多个空位、其他 Mod 占位、已有锁定行复用、未命名占用者和完整槽位诊断。
- 官方扫描：Error: none，Refused: False，MethodsScanned: 679，Capabilities: none，HardFlags: 0，Findings: 0。
- 构建 DLL：367,616 字节，SHA-256 `3a46e70ba9dcda8f90853fa902fc49c9f931af35287b02ea1227d826d057dd57`。
- 本地安装：游戏当时未运行，已覆盖 `Mods/NextOpeningVisitors/NextOpeningVisitors.dll`，构建与安装哈希一致。清单仍为 1.7.4 / 0.46D；未更新发布包，未上传 Workshop，未提交或推送 Git。
- 游戏内验收：未执行。完全重启后应出现 `锁定出售 context row prepared at (0, N)` 日志；需确认「固定」下方实际显示「锁定出售」，并检查反复右键、关闭一键上货后的折叠及官方七行完整性。自动化结果不等于真实 UI 已通过。

## 2026-11-28 17:13 lock-row compact

本次按钮缺失的直接原因由 16:59:55 实机日志确认：`(0, 6)` 为 `nodeButtonUnload`，`(0, 7)` 为 `nodeButtonPin`，前七行中存在更早空位；旧规则只在第 7 行为空时移动第 8 槽占用者，两槽均占用便进入 `LeaveVanilla`，因此没有创建锁定按钮。现改为完整读取 8 槽，在恰有一个更早空位且其余占用者均为官方按钮时，按原顺序前移官方行，再把固定归位到 `(0, 6)`，最后将 `nodeButtonLockStocking` 接到 `(0, 7)`。多个空位、未知占用者或移动失败仍保持锁定行禁用，不拆除、销毁或替换官方网格。

- 规则回归：PASS: 4154 assertions，包含与 16:59 日志一致的错位布局、多个空位、未知／未命名占用者及无空位用例。
- 官方扫描：Error: none，Refused: False，MethodsScanned: 681，Capabilities: none，HardFlags: 0，Findings: 0。
- 构建 DLL：369,664 字节，SHA-256 `eb5f63138926b7e8096e695883c8647a38fe52f92078b9c871f31a89b06399e3`。
- 本地安装：游戏当时未运行，已覆盖 `Mods/NextOpeningVisitors/NextOpeningVisitors.dll`，构建与安装哈希一致。清单仍为 1.7.4 / 0.46D；未更新发布包，未上传 Workshop，未提交或推送 Git。
- 游戏内验收：未执行。需完全重启游戏后确认官方「固定」在第 7 行、「锁定出售」在其下出现，反复右键不卡，关闭一键上货后锁定行折叠且官方七行完整。编译、扫描和安装不证明真实 UI 已修复。

## 2026-11-28 16:25 lock-row relocate

Playtest 16:25 CST Asia/Shanghai: 固定 restored, 锁定出售 missing. Root cause: OnEventInit postfix skipped the lock row because the 8th slot already held an official button (GameLog 16:24:03). Fix: move that official occupant to empty (0, 6) by rewriting grid slot arrays + SetParent, without Detach/Destroy/replace, then Attach nodeButtonLockStocking at (0, 7). Stay on 1.7.4. Highlights unchanged.


- 代码版本：`1.7.6`
- 目标游戏：《Probably Stolen》`0.46D`
- 右键「固定」回归与高亮占格贴合（2026-11-28 CST Asia/Shanghai，未升版本）：锁定出售钩子不再把第 8 槽里的官方按钮（含「固定」）当成锁定行，只识别自建 `nodeButtonLockStocking`；物品高亮改为沿官方 `modifiedShape.Get != 0` 的实际占格画外轮廓，不再使用外接矩形。不新增齿轮开关，清单仍为 1.7.4 / 0.46D。规则测试 PASS: 4139 assertions；官方扫描 Error: none，Refused: False，MethodsScanned: 676，Capabilities: none，HardFlags: 0，Findings: 0。DLL 366,592 字节，SHA-256 `622ea9f2d214615eafc6345f1300a3dcfbccb61ca97ca960f8310154af6beb21`。游戏当时未运行，已覆盖安装到 Mods/NextOpeningVisitors/，构建与安装哈希一致。清单仍为 1.7.4，未打发布包，未上传 Workshop，未提交或推送 Git，未改模组制造机。钩子与 UI 已变，用户需完全退出并重启游戏，而不是只重读存档。游戏内「固定」是否恢复、细长／异形高亮是否贴合，待用户复验。
- 1.7.4 发布（2026-11-27 17:24 CST（Asia/Shanghai））：把 1.7.3 发布包之后的本地交易柜台改动升为 1.7.4 并打入发布包。纳入「一键上货」与「利润」行、独立齿轮开关、总价值上限、右键锁定出售、不得取走机器内物品、按钮/页脚布局修正，以及右键菜单卡死修复。版本升级后于游戏根目录重新执行规则测试与官方扫描：PASS: 4102 assertions；Error: <none>，Refused: False，MethodsScanned: 653，Capabilities: <none>，HardFlags: 0，Findings: 0。构建 DLL 363,008 字节，SHA-256 `7bb92cf1039a26d7c26e9172fd303c5ed8e9985ba8f2209d4484bdf7de3072bd`。清单 ID 仍为 `nextopeningvisitors`，GameVersions 0.46D，Workshop ID `3829299781` 未改。游戏当时未运行，已覆盖安装到 `Mods/NextOpeningVisitors/`。构建、安装与发布 DLL 均为 363,008 字节，SHA-256 `7bb92cf1039a26d7c26e9172fd303c5ed8e9985ba8f2209d4484bdf7de3072bd`。项目、安装和发布清单均为 1727 字节，SHA-256 `bdb9a6ba6e9096fc8a3510d7991fb8c943a84a9f482fa886ad4997d4c596f256`。详情见[1.7.4 发布记录](v1.7.4.md)。本次未上传 Workshop，未调用 `SubmitItemUpdate` 或 `CreateItem`，未提交或推送 Git，未改模组制造机，未改远程商店介绍。
- 自动化执行日期：2026-11-27 00:20 CST（Asia/Shanghai，1.7.3 版本升级后复验）；1.7.2 版本升级后复验为 2026-11-26 16:44；此前本地弹药／高亮实现自动化日期同日；1.7.1 发布候选自动化日期为 2026-11-21；用户验收反馈日期：2026-11-20（夜猫子）与 2026-11-26（弹药内容与配件高亮）
- 后续本地实现（2026-11-27 14:43 CST Asia/Shanghai，未升版本）：按先文档后编码的流程，为「一键上货」和「交易利润栏」各增加独立齿轮开关（`ModFeature.OneClickStocking = 16`、`TradeProfitRow = 17`，默认开启），可开关功能由 14 项增至 16 项。源码已实现；规则测试 PASS: 3855 assertions；`python build.py --no-install` 成功（DLL 339,456 字节，SHA-256 `a812e8efeab11c3fe1ac8ad3d548a0f648ed685228e6fa18656b6aceed4e1a3d`）；官方扫描 Error: <none>，Refused: False，MethodsScanned: 575，Capabilities: <none>，HardFlags: 0，Findings: 0。当时《Probably Stolen》正在运行，故未覆盖安装 `Mods/NextOpeningVisitors/`，未打发布包，未上传 Workshop，未改 Workshop ID，未提交或推送 Git，未改模组制造机。清单版本仍为 1.7.3。齿轮面板、真实收购顾客上货、鉴定/改装隐藏按钮、修饰后的利润与预算、拥挤柜台、与模组制造机同开等游戏内场景均未测试。
- 上述 14:43 构建的后续安装（2026-11-27 14:46 CST Asia/Shanghai）：用户关闭游戏后，将同一 DLL（339,456 字节，SHA-256 `a812e8efeab11c3fe1ac8ad3d548a0f648ed685228e6fa18656b6aceed4e1a3d`）覆盖安装到 `Mods/NextOpeningVisitors/`，构建与安装哈希一致。清单仍为 1.7.3。
- 交易平板布局修正（2026-11-27 14:58 CST Asia/Shanghai，未升版本）：用户实机试玩后反馈「一键上货」比出售按钮更窄且按钮组偏左，以及增加利润行后「顾客预算」与议价块下分隔线重叠。已按现有功能修正：显示上货按钮时改用官方批发双按钮坐标（256×42，x=19 与 x=287，成组居中）；隐藏时出售保持官方 x=153 居中。显示利润行时同步上移 `separatorBottom`（448→413）与 footer（466→431，高度 70→105），`bodyBottom` 仍为 397；关闭利润栏时还原官方 432/448/466/70。公式与上货逻辑未改。规则测试 PASS: 3855 assertions；构建并覆盖安装到 Mods/NextOpeningVisitors/（游戏当时未运行；DLL 339,968 字节，SHA-256 `f0d09279c63c63791ea88cad24c2dea03fb4583373e686276a1481cf9a129d38`）；官方扫描 Error: <none>，Refused: False，MethodsScanned: 577，Capabilities: <none>，HardFlags: 0，Findings: 0。构建与安装 DLL、清单哈希一致（清单 SHA-256 `aa50561bdb70d9bf2a77b6b55369b5ffa83f51f103e4c0e89c7e590b25a69f48`，1389 字节，版本仍 1.7.3，GameVersions 0.46D）。未打发布包，未上传 Workshop，未改 Workshop ID，未提交或推送 Git，未改模组制造机。修正后的双按钮居中、三行页脚间距、隐藏上货按钮后出售居中、关闭利润栏后的官方两行布局，以及此前未测的上货/开关场景，仍待游戏内复验。
- 一键上货总价值上限（2026-11-27 15:10 CST Asia/Shanghai，未升版本）：在现有「一键上货」上增加齿轮可调节项 `stockingBudgetAllowance`（不是第 17 个开关），位于「交易与柜台」，四档为不高于顾客预算（默认）、高于 1%、高于 5%、高于 10%。上限为 `floor(GetBudget() × (1+p/100))`，比较口径仍为上柜后官方总计 Σ `(int)GetNegociatedValue()`；官方不使用预算时不加价值上限。选择/撤回改用该上限。利润公式未改（官方总计 − Σ GetBaseValue）。规则测试 PASS: 4001 assertions；构建并覆盖安装到 Mods/NextOpeningVisitors/（游戏当时未运行；DLL 349,184 字节，SHA-256 `7f0cd114318ed4efdd9b420404774a3e9c1dd3cbd18624ef4d5925e6968c08e0`）；官方扫描 Error: <none>，Refused: False，MethodsScanned: 592，Capabilities: <none>，HardFlags: 0，Findings: 0。构建与安装 DLL、清单哈希一致（清单 SHA-256 `aa50561bdb70d9bf2a77b6b55369b5ffa83f51f103e4c0e89c7e590b25a69f48`，1389 字节，版本仍 1.7.3，GameVersions 0.46D）。未打发布包，未上传 Workshop，未改 Workshop ID，未提交或推送 Git，未改模组制造机。齿轮四档下拉、高于预算后的原版确认框、隐藏上货按钮后出售居中、三行页脚及上货逻辑的游戏内复验仍待进行。
- 利润公式修正（2026-11-27 15:52 CST Asia/Shanghai，未升版本）：按用户反馈，已购买物品的利润成本改为官方 `BOUGHT_PRICE_TAG` 实付（可低于或高于 `GetBaseValue()`）；自制及官方未记录买入价的物品仍用 `GetBaseValue()`。售价侧仍为官方总计。规则测试 PASS: 4015 assertions；`python build.py --no-install` 成功（DLL 350,720 字节，SHA-256 `de86e45f3e45989fd727969c768317a9fbbc87e5aeca5a0fbef77d757a69553f`）；官方扫描 Error: <none>，Refused: False，MethodsScanned: 599，Capabilities: <none>，HardFlags: 0，Findings: 0。当时《Probably Stolen》正在运行（PID 20692），故未覆盖安装 `Mods/NextOpeningVisitors/`（Mods 仍为 15:10 的上限构建，349,184 字节，SHA-256 `7f0cd114318ed4efdd9b420404774a3e9c1dd3cbd18624ef4d5925e6968c08e0`）。清单版本仍为 1.7.3，GameVersions 0.46D。未打发布包，未上传 Workshop，未提交或推送 Git，未改模组制造机。安装后需复验：廉价买入再出售、自制/无买入价物品、以及布局与上限未回归。
- 买空瓶再自灌的混合成本（2026-11-27 16:14 CST Asia/Shanghai，未升版本）：按用户 16:08 锁定，空瓶按买入价、自灌的水按官方基础价值。官方模型为同一件 `GameItem` 上的液体标签，不是子物。成本 = `BOUGHT_PRICE_TAG` 实付 + `max(0, GetBaseValue() - WaterHelper.GetContainerPrice())`，且仅当判定该实付是空容器买入时才加水基价（实付 ≤ 官方空瓶基础，或严格更接近空瓶基础而不是当前灌满基础；距离相等则视为买的是已灌装容器，只用实付）。截图同类：实付 9、空瓶基础 9、灌满基础 89，水基价 80，成本 9+80=89；若官方总计/预估为 214，利润为 125。买的是已灌装瓶则只用实付。规则测试 PASS: 4026 assertions；`python build.py` 编译成功，但默认安装因游戏占用 DLL 失败（WinError 1224），官方扫描 Error: <none>，Refused: False，MethodsScanned: 602，Capabilities: <none>，HardFlags: 0，Findings: 0。构建产物在 `Modding/NextOpeningVisitors/build/NextOpeningVisitors.dll`（351,232 字节，SHA-256 `8db8d59dc1d48c245bd5d852e539bee2ded2fe84e05f7aa6e102932e61c4cb29`）。当时《Probably Stolen》正在运行（PID 20692，约 15:42 启动），故未覆盖安装 `Mods/NextOpeningVisitors/`（Mods 仍为 15:10 的上限构建，349,184 字节，SHA-256 `7f0cd114318ed4efdd9b420404774a3e9c1dd3cbd18624ef4d5925e6968c08e0`）。15:52 尚未含本条的 DLL（350,720 字节，`de86e45f3e45989fd727969c768317a9fbbc87e5aeca5a0fbef77d757a69553f`）不得再安装。清单仍为 1.7.3，GameVersions 0.46D，SHA-256 `aa50561bdb70d9bf2a77b6b55369b5ffa83f51f103e4c0e89c7e590b25a69f48`，1389 字节。未打发布包，未上传 Workshop，未提交或推送 Git，未改模组制造机。关闭游戏后应安装 16:14 这份 DLL，并复验：买 9 再自灌满的瓶装水（大）成本应为 89（不是 9，也不是忽略瓶子的 80）；空瓶买得更便宜时成本应低于 89；未灌空瓶只用实付；买的是已灌装瓶只用实付；以及此前的廉价买入、自制/无买入价、布局与上限未回归。
- 锁定出售（一键上货附加，2026-11-27 16:40 CST Asia/Shanghai，未升版本）：按用户 16:27 / 16:31 口径，在官方右键菜单增加「锁定出售／解锁出售」，按 `GameItem.identifier` 排除后续一键上货。不新增齿轮开关或 `FeatureCatalog` id（仍为 16 项），只跟现有 `OneClickStocking`。关闭上货时菜单不加该行、也不排除。名单用官方 `ModHelper.SetModData("nextopeningvisitors", "lock_for_sale.types", …)` 写入 `PlayerStore.modData`，随当前存档保存。规则测试 PASS: 4073 assertions；`python build.py --no-install` 成功（DLL 360,448 字节，SHA-256 `5297acfa3bacc07dd648c328cbb76675eb8be43eb04ea2afcd15c8d43684aaca`）；官方扫描 Error: <none>，Refused: False，MethodsScanned: 638，Capabilities: <none>，HardFlags: 0，Findings: 0。当时《Probably Stolen》仍在运行（PID 20692），故未覆盖安装 `Mods/NextOpeningVisitors/`（Mods 仍为 15:10 的上限构建，349,184 字节，SHA-256 `7f0cd114318ed4efdd9b420404774a3e9c1dd3cbd18624ef4d5925e6968c08e0`）。本构建同时包含 16:14 的混合利润公式与本附加能力；15:52 与 16:14 的旧 DLL 都不要再安装。清单仍为 1.7.3，GameVersions 0.46D，SHA-256 `aa50561bdb70d9bf2a77b6b55369b5ffa83f51f103e4c0e89c7e590b25a69f48`，1389 字节。未打发布包，未上传 Workshop，未提交或推送 Git，未改模组制造机。关闭游戏后安装本 DLL，并复验：右键锁定/解锁某一种类、一键上货跳过该种类、仍可手摆并原版出售、关闭一键上货后面菜单恢复原版七行；以及此前未安装因而仍待复验的利润（含买 9 再自灌的瓶装水（大）成本 89）、布局与上限。
- 锁定出售右键卡死修复（2026-11-27 16:52 CST Asia/Shanghai，未升版本）：用户实机反馈 16:40 构建右键物品后游戏卡住，回主菜单再读档后官方右键选项也不再出现。根因是 hook 拆掉并 `Destroy` 了官方 `GridPixelElement(1, 7)`，随后每帧 `InputActionManager.Update` 空引用（GameLog 16:43:36 起约 2660 条 `NullReferenceException`，栈顶 `Update_Patch3`）。已改为 Transpiler 把官方物品菜单网格扩成 1×8，第 8 行隐藏时高度为 0；不再替换或销毁官方网格。规则测试 PASS: 4082 assertions；官方扫描 Error: <none>，Refused: False，MethodsScanned: 647，Capabilities: <none>，HardFlags: 0，Findings: 0。游戏已关闭，已覆盖安装 `Mods/NextOpeningVisitors/NextOpeningVisitors.dll`（361,472 字节，SHA-256 `0abd304100c6c9094c915b7db45370e87ddee1f914d201126e5b35d3c7a72926`，与构建哈希一致）。清单仍为 1.7.3 / 0.46D。请复验：右键必须出现官方选项加「锁定出售／解锁出售」、反复右键不卡、主菜单再读档后菜单完整、锁定仍排除一键上货、关闭上货恢复七行、利润/布局/上限不变。
- 一键上货不得取走机器内物品（2026-11-27 17:01 CST Asia/Shanghai，未升版本）：用户实机反馈收购客人买水时，一键上货把循环水养殖系统里已安装的水箱拽到了后柜台。现有收集会从主库存递归进入任何带 `contentWindow` 的物品，因而进入官方机器（`InitMachinery` 的 `machinery` / `MACHINE`，窗口为 `MachineryPanelRow`）。官方 RAS 水箱槽 `mayInventoryRemoveItemFunc` 为 false，但上货的 `TryAcceptAll` 仍能拆下 `ras_water_tank`。已改为：机器宿主不再向内递归；父级链上有机器的物品（水箱、鱼、滤芯、饲料、电池、加工中的输入输出等）不得作为候选。不是把机器加为来源。规则测试 PASS: 4102 assertions；官方扫描 Error: <none>，Refused: False，MethodsScanned: 653，Capabilities: <none>，HardFlags: 0，Findings: 0。构建 DLL 363,008 字节，SHA-256 `f0f4cba99540b96bd4244ab7b03606f29522700e04905a484922c8f4b0e7487e`。当时《Probably Stolen》正在运行（PID 1628），故未覆盖安装 `Mods/`（Mods 仍为 16:52 的菜单修复构建，361,472 字节，SHA-256 `0abd304100c6c9094c915b7db45370e87ddee1f914d201126e5b35d3c7a72926`）。清单仍为 1.7.3 / 0.46D。关闭游戏后安装本 DLL，并复验：买水时养殖系统水箱留在机内；机器内其他物品不被上货；主库存与普通容器、锁定出售、上限、右键菜单与利润不回归。
- 源码状态：清单、程序集与初始化日志已同步为 1.7.3。模组名称 `Probably Managed / 经营有方`，内部 ID `nextopeningvisitors` 与 Workshop ID `3829299781` 保持不变。已更新本地 `release/NextOpeningVisitors/` 与备份 ZIP。本次未上传 Workshop，未提交或推送 Git，未改模组制造机。
- 1.7.3 发布（2026-11-27 00:20 CST Asia/Shanghai）：把 1.7.2 发布包之后的本地设置改动升为 1.7.3 并打入发布包。功能开关改到官方模组管理齿轮，一套全局设置对所有存档生效；新增「弹药制造／Ammo manufacturing」（默认开启，关闭后不登记弹药、火药、打印芯片和弹药盒）；已移除游戏内 F8 设置窗口，按 F8 不再打开本模组设置。登记配置时仍只用 `LocHelper.ResolveStartupLocale()`。规则测试 PASS: 3720 assertions；构建并覆盖安装到 Mods/NextOpeningVisitors/（游戏当时未运行；DLL 326,144 字节，SHA-256 `cb9e3325499206cd30b261b1012f4ec16e10a6a09720fcfc78e51c92aa3f8d85`）；官方扫描 Error: <none>，Refused: False，MethodsScanned: 513，Capabilities: <none>，HardFlags: 0，Findings: 0。构建、安装与发布 DLL 及清单、以及 `Textures/Items/` 下 21 张贴图均逐字节一致（清单 SHA-256 `aa50561bdb70d9bf2a77b6b55369b5ffa83f51f103e4c0e89c7e590b25a69f48`，1389 字节）。发布目录共 23 个文件、336739 字节。备份 ZIP `release/NextOpeningVisitors-1.7.3.zip` 为 126821 字节，SHA-256 `6142cb2ce62d45a1afa969abae60e369b9c67da9712deb1cd72cf019eb230a9b`。贴图哈希与 1.7.2 发布包相同。清单 ID 仍为 `nextopeningvisitors`，GameVersions 仍为 0.46D。未上传 Workshop，未调用 `SubmitItemUpdate` 或 `CreateItem`，未改 Workshop ID，未提交或推送 Git，未改模组制造机。齿轮面板、「关闭弹药制造后再进档」、主菜单语言切换的游戏内验收仍未执行。详见[1.7.3 发布记录](v1.7.3.md)。
- 后续本地修订（2026-11-26 23:51 CST Asia/Shanghai，未升版本）：把 14 项功能开关改为官方全局 `ModConfig`（模组管理齿轮 + F8 共用同一存储），新增「弹药制造／Ammo manufacturing」（`ModFeature.AmmoManufacturing = 15`），默认开启。关闭后不登记弹药、火药、12 张打印芯片和弹药盒，打印与货表补丁直接返回。旧每档 `feature_settings.v1` 键只忽略、不作为数据源，也不会导致读档失败。规则测试 PASS: 3720 assertions；构建并覆盖安装到 Mods/NextOpeningVisitors/（游戏当时未运行；DLL 330,240 字节，SHA-256 `007d4ff9b70ff59ff8383403641e0e810dc4405c3f5fc490a3ceedf252b45980`）；官方扫描 Error: <none>，Refused: False，MethodsScanned: 532，Capabilities: <none>，HardFlags: 0，Findings: 0。构建 DLL 与安装 DLL、源码清单与安装清单均逐字节一致（清单 SHA-256 `78b3c8d674abff3d41e1e7e8de5966e88630f2383fd2c72083b8b2104c4c327f`）。清单 ID 仍为 `nextopeningvisitors`，版本仍为 1.7.2，GameVersions 仍为 0.46D；仅更新了说明中的开关数量。未打新发布包，未上传 Workshop，未改 Workshop ID，未提交或推送 Git，未改模组制造机。齿轮面板、F8 与「关闭弹药制造后再进档」的游戏内验收仍未执行。
- 移除游戏内 F8 设置窗口（2026-11-27 00:14 CST Asia/Shanghai，未升版本）：设置只保留在官方模组管理齿轮面板。已删除 `src/FeatureSettingsUI.cs`（含 `FeatureSettingsInputHandler` 与覆盖层窗口），不再向 `InputActionManager` 注册或消费 F8。全局 `ModConfig`、14 项开关（含「弹药制造」，默认开启，关闭后不登记物品、打印与货表补丁直接返回）以及 `RegisterConfig` / 标签回调只用 `LocHelper.ResolveStartupLocale()` 的语言锁定修复均予保留。规则测试 PASS: 3720 assertions；构建 DLL 326,144 字节，SHA-256 `bb10127af596dba1b1bdc93512640d3bb83fa856444c8f1bac755684ca9555ce`；官方扫描 Error: <none>，Refused: False，MethodsScanned: 513，Capabilities: <none>，HardFlags: 0，Findings: 0。当时未发现游戏进程，已覆盖安装到 Mods/NextOpeningVisitors/，构建与安装 DLL、清单哈希一致（清单 SHA-256 `04ae41daa4f7dc58456962989322233df91433b33186fab409d0e00fe941e7d6`）。清单 ID 仍为 `nextopeningvisitors`，版本仍为 1.7.2，GameVersions 仍为 0.46D。未打新发布包，未上传 Workshop，未改 Workshop ID，未提交或推送 Git，未改模组制造机。用户需重新启动游戏后再确认：按 F8 不再打开本模组设置、齿轮面板仍可用、主菜单语言正常。齿轮面板与「关闭弹药制造后再进档」的游戏内验收仍未执行。
- 语言回归修复（2026-11-27 00:02 CST Asia/Shanghai）：23:51 安装后，用户在 23:56 反馈主菜单保持英文、下拉框虽勾选简体中文但切换无效。Player.log 在本模组 OnEnable 之后立即出现 Unity Localization `Attempting to use an invalid operation handle`，随后其他模组的 `LocHelper.GetLocalized*` / `GetTable` 失败；上一局 Player-prev.log 在同一加载顺序下无此错误。原因是 `RegisterConfig` 在官方 `LocHelper.SetLocale` 的 `InitializationOperation` 完成前调用了 `GetCurrentLocaleCode()`（读取 `LocalizationSettings.SelectedLocale`）。已改为只用 `ResolveStartupLocale()`（读 ES3 已存语言，不碰 `SelectedLocale`）。规则测试 PASS: 3720 assertions；构建 DLL 330,240 字节，SHA-256 `b65bd1e54aaa3a700b277fa156008e827a7787e4644f01eadb268e47e050bba0`；官方扫描 Error: <none>，Refused: False，MethodsScanned: 533，Capabilities: <none>，HardFlags: 0，Findings: 0。当时未发现游戏进程，已覆盖安装到 Mods/NextOpeningVisitors/，构建与安装 DLL、清单哈希一致。用户需重新启动游戏后再验主菜单语言。游戏内语言切换仍待用户确认。
- 真实游戏内验收：用户于 2026-11-20 确认 1.7.0“夜猫子”功能测试无问题；于 2026-11-26 确认弹药、火药、芯片与弹药盒“测试完毕，暂时没发现什么问题”，随后确认配件高亮改进“没问题了”。两项均为用户验收，未提供逐项场景清单。存档读写、11 语言显示、与模组制造机同开及全局加载／禁用清单仍未单独确认。
- 1.7.2 自动化与安装（2026-11-26 16:44 CST Asia/Shanghai）：规则测试 PASS: 3637 assertions；构建并覆盖安装到 Mods/NextOpeningVisitors/（游戏当时未运行；DLL 323,072 字节，SHA-256 1252e8e4f30bf17b7cf39725776466e8051192fe3c954edd3718cdb3150fe917）；官方扫描 Error: <none>，Refused: False，MethodsScanned: 497，Capabilities: <none>，HardFlags: 0，Findings: 0。构建、安装与发布 DLL 及清单逐字节一致。
- 发布包：`release/NextOpeningVisitors/` 含 1.7.2 manifest、DLL 和 `Textures/Items/` 下 21 张贴图（20 张新增物品图 + `night_owl_icon.png`），共 23 个文件、333499 字节。备份 ZIP `release/NextOpeningVisitors-1.7.2.zip` 为 125242 字节，SHA-256 `6108b142c36cf60bf9561ca02f69eb37b08c96394a626ea1a638743d96f61699`。创意工坊上传由用户自行完成，详见[1.7.2 发布记录](v1.7.2.md)。

本文是当前自动化数字和全局验证状态的唯一记录。功能级覆盖范围与游戏内清单见[总索引](../README.md#功能手册)，不要在本文件复制各功能全文。

以下 1.0–1.0.3 各节保留当天在 1.7.1 身份下的本地实现过程；这些内容已于同日随 1.7.2 纳入发布包，工坊上传由用户自行完成。

## 1.0 弹药、火药与打印芯片本地实现（2026-11-26）

- 在 1.7.1 身份不变的前提下，于活源新增 6 种弹药、火药和 12 张 3D 打印芯片，源码位于 `src/ammo/`，图标来自设计包 `pack/Textures/Items/`（19 张），未打包预览目录中的原版对照图。未与模组制造机合并，也未改其源码或 Workshop。
- 纯规则测试由 2790 条增至 3531 条，覆盖物品 ID、售价、口径与违禁标签、芯片配方常量、11 语言和「（穿甲）」命名。构建脚本改为递归编译 `src/**/*.cs`，并支持 `--no-install`。
- 官方扫描通过（459 个方法，无权限、0 硬标记、0 发现）。本结果不证明打印机、客人货表、货箱、存档或与模组制造机同开正确。
- 切图尚未当作用户验收通过的出荷美术。未升版本、未更新 `release/`、未上传创意工坊。

## 1.0.1 火药占位锁成 3×2（2026-11-26）

- 用户反馈 `gunpowder` 背包占位少一格。未改设计师 `gunpowder.png`。官方 `SetSpriteAndShapeFromMod` 按每格中心像素取样；当前 48×32 图标经 `LoadImage` 翻转后，左上格中心透明，会建成 5 格而不是 3×2。
- `CreateGunpowder` 在设完精灵后显式调用官方 `SetShape(new GridShapeBuilder().SetData(..., 3))`，把占位锁成完整 3×2。纯规则测试增加对这一约定的断言（现为 3540 条）。
- 构建、本地安装和官方扫描已完成（见上）。游戏内占位仍为 untested，直到用户再验收。未升版本、未更新 `release/`、未上传创意工坊。

## 1.0.3 打开改装面板与改造订单配件分阶段高亮（2026-11-26）

- 在 1.7.1 身份不变、也不改模组制造机的前提下，按锁定合同调整物品高亮：打开可改装枪内容窗口时高亮当前空槽能装的配件；改造订单只针对 `GunOrderData.ResolveOrderGun()`，必选未完成时只提示能满足基本需求且可安装的配件，全部达标后再提示其余可安装配件；盘查不叠加；收购与打开面板取并集。兼容性调用原版 `TryFindOneValidInventorySlot`，不使用 `MayTarget`。未升版本、未提交、未上传 Workshop。
- 规则测试由 3603 条增至 3637 条，覆盖无顾客开／关面板、盘查排他、收购并集、已安装／满槽不提示、未放置订单枪、必选优先与达标后的其余可安装配件，以及自定义／维修基础武器规则不变。构建与安装 DLL 均为 323,072 字节，SHA-256 `12E39BE4A19A75D6AA4AF0598BF909045C1FEA7DF7AE62DD8561A074153FA389`。官方扫描 MethodsScanned: 497，Error: <none>，Refused: False，HardFlags: 0，Findings: 0。游戏当时未运行，已覆盖安装到 Mods/NextOpeningVisitors/（15:15 Asia/Shanghai）。上述游戏内高亮场景均为 untested。

## 1.0.2 弹药盒 `ammo_case`（2026-11-26）

- 在已安装的弹药／火药／芯片活源上新增本模组物品 `ammo_case`（不是原版 `ammo_box`）。官方 `CreateInventoryWindow(5, 3)` + Machinery 窗口，容量 15，只接受已拥有的 1×1 弹药；占位在代码里锁成 3×3。12 张弹药芯片改为产出 1 个装满 15 发对应弹药的新盒子，不消耗已有空盒。单一口径时给盒子打上 `AMMUNITION` 与 `AMMO_BOX_CONTENT_CALIBER_TAG`，空盒或混装则去掉，便于原版弹药买家按口径收购。空盒不上货表，也不使用官方打包／拆包。
- 规则测试由 3540 条增至 3603 条。构建与安装 DLL 均为 320,512 字节，SHA-256 `D7D66199EF3C0D16FE400DB09F3F48709C6BD3684417491DAE78CC1705A9B513`。官方扫描 MethodsScanned: 481，Error: <none>，Refused: False，HardFlags: 0，Findings: 0。游戏当时未运行，已覆盖安装到 Mods/NextOpeningVisitors/（14:24 Asia/Shanghai）。游戏内占位、打印装满的盒子、出售、嵌套、存档和 11 语言显示仍为 untested。未升版本、未更新 `release/`、未上传创意工坊。

## 1.1 夜猫子图标修复（2026-11-20）

- 用户截图显示夜猫子在特性页回退到默认大立绘。原生 `StartingPerkIconLoader.Start()` 会在场景启动时清空并重建 `perkIcons`，仅在 `Register()` 中写入字典会被覆盖。现在保留幂等字典注册，同时对 `StartingPerkIconLoader.GetIcon` 增加仅匹配 `nextopeningvisitors_night_owl` 的 Postfix，每次直接从当前 `LoadedMod.Sprites` 返回专用图标，其他特性不受影响。
- 2026-11-20 美术审阅后，夜猫子采用 19×19 圆形月亮徽章；18:29 按用户要求将所有不透明像素统一为其他正面特性使用的绿色 RGB(156,219,115)，解决深色图标在特性页过暗的问题。构建与安装图标的 SHA256 均为 `def85af5320d9c18d8ddcff0abbde1b720e84eea10c3be11cc1707f032d29d52`。
- 18:22 实机截图仍显示默认人物，日志确认根目录资源只加载为 `Texture`，而图标解析读取 `LoadedMod.Sprites`。图标现已移到 `Textures/Items/night_owl_icon.png`，根目录旧文件已移除，安装目录只保留正确的 Item Sprite 路径。
- 规则回归：`PASS: 2790 assertions`。无警告编译与本地安装成功。官方扫描：`Refused: False`、`MethodsScanned: 387`、`Capabilities: <none>`、`HardFlags: 0`、`Findings: 0`。
- 构建与安装 DLL 均为 268,288 字节，SHA256 `002cfaa25702fda61174dcec3c809d2227a1192d9fba477efcb5dcc23738fad5`；新版 19×19 图标为 199 字节，构建与安装文件一致。
- 实际特性页尺寸仍需用户重启后确认；构建和扫描不替代该视觉验收。

## 1. 证据分层

| 层级 | 目的 | 能否证明游戏内完整正确 |
| --- | --- | --- |
| 纯规则测试 | 验证调度、冷却、文案、预测公式、报价状态、高亮、鉴定、夜猫子规则与本地化 | 否 |
| 编译 | 验证源码与当前游戏引用可构建 | 否 |
| 官方扫描 | 检查程序集能力与加载器拒绝项 | 否 |
| 加载检查 | 验证发现、启用、初始化和日志 | 部分 |
| 游戏内验收 | 验证真实 UI、时序、结算、存档与交互 | 是，限实际执行场景 |

任何发布都不能只依赖编译或扫描结果。此前版本的结果不作为当前版本证据。

## 2. 当前自动化结果

在游戏根目录执行：

```bash
python Modding/NextOpeningVisitors/run_tests.py
python Modding/NextOpeningVisitors/build.py
python Modding/NextOpeningVisitors/run_scan.py
```

最终执行结果：

```text
右键「固定」回归与高亮占格贴合（2026-11-28 16:14 CST Asia/Shanghai，未升版本，已安装到 Mods）：
PASS: 4139 assertions; visitor, forecast, automatic offer, highlighting, appraisal, night owl, ammo, stocking, profit and localization rules verified.
Error: none
Refused: False
MethodsScanned: 676
Capabilities: none
HardFlags: 0
Findings: 0
真实游戏内验收：未执行。需用户完全退出并重启后复验：右键菜单「固定／取消固定」仍在原版最后一行；锁定出售在其下方；关闭上货时无锁定行且「固定」仍在；细长工具与异形物品高亮贴合占格。
本地安装：已完成（Mods/NextOpeningVisitors/，2026-11-28 16:14 CST 覆盖安装，游戏当时未运行；DLL 366,592 字节，SHA-256 622ea9f2d214615eafc6345f1300a3dcfbccb61ca97ca960f8310154af6beb21）。构建与安装哈希一致。清单仍为 1.7.4。
发布包：未更新，版本仍为 1.7.4。

1.7.4（2026-11-27 17:24 CST（Asia/Shanghai），版本升级后复验，已打本地发布包）：
PASS: 4102 assertions; visitor, forecast, automatic offer, highlighting, appraisal, night owl, ammo, stocking, profit and localization rules verified.
Error: <none>
Refused: False
MethodsScanned: 653
Capabilities: <none>
HardFlags: 0
Findings: 0
真实游戏内验收：用户已在升版前的 1.7.3 身份本地构建中实机反馈布局、混合灌水成本、右键菜单卡死和养殖水箱被拖出，并已按当时规格修正；1.7.4 版本升级后的完整游戏内回归仍未执行。齿轮下拉与高于预算档、锁定出售存档读写、11 语言显示、与模组制造机同开等仍为未测试。
本地安装：已完成（Mods/NextOpeningVisitors/，2026-11-27 17:24 CST（Asia/Shanghai） 覆盖安装，游戏当时未运行；DLL 363,008 字节，SHA-256 7bb92cf1039a26d7c26e9172fd303c5ed8e9985ba8f2209d4484bdf7de3072bd）。构建 DLL 与安装 DLL、源码清单与安装清单均逐字节一致（清单 SHA-256 bdb9a6ba6e9096fc8a3510d7991fb8c943a84a9f482fa886ad4997d4c596f256，1727 字节）。
发布包：已更新为 1.7.4，见[1.7.4 发布记录](v1.7.4.md)。

利润公式修正（2026-11-27 15:52 CST Asia/Shanghai，未升版本，未安装到 Mods，因游戏正在运行）：
PASS: 4015 assertions; visitor, forecast, automatic offer, highlighting, appraisal, night owl, ammo, stocking, profit and localization rules verified.
Error: <none>
Refused: False
MethodsScanned: 599
Capabilities: <none>
HardFlags: 0
Findings: 0
真实游戏内验收：未执行。需在用户关闭游戏并安装后复验：廉价买入物品的利润用实付；自制/无买入价物品用基础价；布局与总价值上限不变。
本地安装：未执行（游戏正在运行，PID 20692；仅构建到 Modding/NextOpeningVisitors/build/NextOpeningVisitors.dll，350,720 字节，SHA-256 de86e45f3e45989fd727969c768317a9fbbc87e5aeca5a0fbef77d757a69553f）。Mods 仍为 15:10 上限构建。
发布包：未更新，版本仍为 1.7.3。

一键上货总价值上限（2026-11-27 15:10 CST Asia/Shanghai，未升版本，已安装到 Mods）：
PASS: 4001 assertions; visitor, forecast, automatic offer, highlighting, appraisal, night owl, ammo, stocking, profit and localization rules verified.
Error: <none>
Refused: False
MethodsScanned: 592
Capabilities: <none>
HardFlags: 0
Findings: 0
真实游戏内验收：用户此前已试玩并反馈布局问题；布局修正与本次四档上限下拉、高于预算后的原版确认框、隐藏上货按钮后出售居中、三行页脚及完整上货逻辑仍待复验。
本地安装：已完成（Mods/NextOpeningVisitors/，2026-11-27 15:10 CST 覆盖安装，游戏当时未运行；DLL 349,184 字节，SHA-256 7f0cd114318ed4efdd9b420404774a3e9c1dd3cbd18624ef4d5925e6968c08e0）。构建 DLL 与安装 DLL、源码清单与安装清单均逐字节一致（清单 SHA-256 aa50561bdb70d9bf2a77b6b55369b5ffa83f51f103e4c0e89c7e590b25a69f48，1389 字节）。
发布包：未更新，版本仍为 1.7.3。

交易平板布局修正（2026-11-27 14:58 CST Asia/Shanghai，未升版本，已安装到 Mods）：
PASS: 3855 assertions; visitor, forecast, automatic offer, highlighting, appraisal, night owl, ammo, stocking, profit and localization rules verified.
Error: <none>
Refused: False
MethodsScanned: 577
Capabilities: <none>
HardFlags: 0
Findings: 0
真实游戏内验收：用户于 2026-11-27 试玩后确认按钮出现、利润行出现，并反馈两处布局问题（按钮大小/居中，顾客预算与上方横线重叠）。修正后的布局尚未复验。上货逻辑、齿轮开关、鉴定/改装隐藏按钮、小费/议价后的预算与利润、拥挤柜台及与模组制造机同开仍未在游戏内完整观察。
本地安装：已完成（Mods/NextOpeningVisitors/，2026-11-27 14:58 CST 覆盖安装，游戏当时未运行；DLL 339,968 字节，SHA-256 f0d09279c63c63791ea88cad24c2dea03fb4583373e686276a1481cf9a129d38）。构建 DLL 与安装 DLL、源码清单与安装清单均逐字节一致（清单 SHA-256 aa50561bdb70d9bf2a77b6b55369b5ffa83f51f103e4c0e89c7e590b25a69f48，1389 字节）。
发布包：未更新，版本仍为 1.7.3。

工作区本地实现（2026-11-27 14:43 CST Asia/Shanghai，未升版本；14:46 用户关游戏后补装同一 DLL）：
PASS: 3855 assertions; visitor, forecast, automatic offer, highlighting, appraisal, night owl, ammo, stocking, profit and localization rules verified.
Error: <none>
Refused: False
MethodsScanned: 575
Capabilities: <none>
HardFlags: 0
Findings: 0
真实游戏内验收：当时未执行。14:46 安装后用户试玩，见上方布局修正记录。
本地安装：14:43 构建时游戏正在运行，仅产出 build/NextOpeningVisitors.dll（339,456 字节，SHA-256 a812e8efeab11c3fe1ac8ad3d548a0f648ed685228e6fa18656b6aceed4e1a3d）；14:46 用户关闭游戏后覆盖安装到 Mods/NextOpeningVisitors/，构建与安装哈希一致。
发布包：未更新，版本仍为 1.7.3。

1.7.2（2026-11-26 16:44 CST Asia/Shanghai，版本升级后复验）：
PASS: 3637 assertions; visitor, forecast, automatic offer, highlighting, appraisal, night owl, ammo and localization rules verified.
Error: <none>
Refused: False
MethodsScanned: 497
Capabilities: <none>
HardFlags: 0
Findings: 0
真实游戏内验收：用户于 2026-11-26 确认弹药／火药／芯片／弹药盒“测试完毕，暂时没发现什么问题”，并确认配件高亮改进“没问题了”；未提供逐项场景清单。1.7.0 夜猫子仍以 2026-11-20 用户确认为准。存档、11 语言、模组制造机同开未单独确认。
本地安装：已完成（Mods/NextOpeningVisitors/，2026-11-26 16:44 CST 覆盖安装，游戏当时未运行；DLL 323,072 字节，SHA-256 1252e8e4f30bf17b7cf39725776466e8051192fe3c954edd3718cdb3150fe917）
发布包：已更新 release/NextOpeningVisitors/ 与 NextOpeningVisitors-1.7.2.zip；构建 == Mods == release。Workshop 上传留给用户。

1.7.1 发布候选当时结果（2026-11-21，保留备查）：
PASS: 2790 assertions; visitor, forecast, automatic offer, highlighting, appraisal, night owl and localization rules verified.
Error: <none>
Refused: False
MethodsScanned: 387
Capabilities: <none>
HardFlags: 0
Findings: 0
真实游戏内验收：用户于 2026-11-20 确认本次“夜猫子”功能测试无问题；未提供逐项场景清单
本地安装：已完成
```

最终复验未出现编译警告，DLL 构建、本地安装和官方扫描成功。`run_scan.py` 调用游戏自己的 `ModScanner.Scan()` 扫描最新构建 DLL；上述结果只代表该次程序集未被扫描器拒绝，不证明算法、UI、电话、存档或兼容性正确。

1.7.0 的“夜猫子”通过原生开局特性接口注册，成本 2 点；只在店门原生检查前补充耗尽的总次数，并以每个地点原生存档中的 `visits` 与 `lastVisitDay` 限制当晚重复访问。规则测试使用任意第三方地点 ID 验证动态集合、跨夜重置和未选特性不干预。用户已整体确认本次功能测试无问题，但未逐项说明地点卡片、店门提示、读档或第三方 Mod 组合场景。

鉴定详情的旧 `TreeNodeRender` 版本已在日志中确认文本生成并激活，但用户实测画面不可见；随后自行创建 `Image` 与 `TextMeshProUGUI` 的版本只显示黑框，没有文字。按 `AppraisalAssistant 1.0.7` 的界面路径改用游戏原生 `CustomUIManager.Window(..., "overlay")`、`CustomUIBuilder.AddLabel()` 和语言字体后，用户已确认库存香烟的鉴定窗口可见。该结果只覆盖香烟窗口基本显示，其他物品、价值和交互仍待验收。

用户随后报告改造体到店没有提醒，截图中交易界面已打开但没有身份提示。对应运行日志确认 1.6.0 正常初始化，且没有到店提醒刷新异常。1.6.1 将到店提醒从同类旧 `TreeNodeRender` 面板改为已验证基本可见的原生窗口，并增加顾客身份与 UI 就绪状态日志；真实改造体到店提醒仍待复验，不能仅凭编译和扫描认定修复已在游戏中生效。最新候选为每次顾客实例记录手动关闭状态，已覆盖关闭后不重开、UI 就绪切换、新顾客和旧回调隔离的纯规则测试；真实关闭按钮行为仍待复验。

武器定制高亮已补充 `GUNSMITH` 订单匹配、固定口径检查和机器输出口中可见自有物品的补扫；定制与改造订单还会按必选及奖励属性要求筛选相关配件，覆盖百分比／固定值方向、尺寸和消音器等级。最新候选会用当前订单武器动态跳过已达成条件，同属性存在未完成更高奖励档位时继续显示。实际动态撤框仍待复验。

荧光莓品质标志已按唯一物品 ID 接入放大镜鉴定记录和 `PlayerStore.ModData()` 存档，四种请求图标、未鉴定隐藏、重复鉴定更新及序列化通过纯规则测试。用户已确认初版图标位置正确，本次按要求放大 2 个 UI 像素。放大后尺寸、拖拽显示、禁用清理及读档恢复尚未游戏内验收。

F8 功能列表现有 13 项独立开关并随存档保存，默认全部开启，支持单项与全部切换、子功能独立启停和既有 UI 清理；预约去重与电话文案按用户要求固定开启。早期日志分别证实新增权限导致 Mod 未加载、过早注册导致 `InputActionManager.current` 空引用，以及场景重进缺少第二次 F8 注册。最新候选会在每个场景的按键管理器中重新加入持久 F8 处理器，在荧光莓功能开启时通过 `PlayerStore.FindAllItem(false)` 重注册现有物品，并将电话冷却单项切换直接接入按钮启停和点击拦截。用户已确认场景重进与荧光莓开关恢复修复生效，以及冷却按钮关闭后消失；重新勾选冷却开关时的按钮恢复也已补建，仍需复验。扫描保持 `Capabilities: <none>`、0 拒绝和 0 异常。1.6.2 发布后，鉴定详情、到店提醒窗口标题与正文、以及 F8 功能开关文案已按现有 11 语表补全，纯规则测试现为 2730 条断言；编译、本地安装和扫描均完成。这批本地化尚未随 Workshop 更新发布，游戏内 11 语布局仍未验收。

2026-11-17 的 1.6.3 本地热修复针对旧日志中连续 216 次 `Could not refresh item highlights` 空引用。旧日志只保存异常消息，无法从堆栈证明唯一触发点；代码确认无顾客时进入的 `HideAll()` 仍会无条件读取 `UISettings.current.gridSize`，并存在其他未初始化的拖拽／渲染节点访问。修复后 UI 未就绪时边框隐藏，相关节点做空值保护；相同堆栈的连续异常只记录一次完整异常，恢复时报告抑制次数。规则测试 2730 条断言通过，编译、本地安装和官方扫描通过（354 个方法、无权限、0 硬标记、0 发现）。构建与安装 DLL 均为 256000 字节，SHA-256 为 `b755531db1f2abd4a4101fd8349d71580e92902f080767bdd0f03b17e21a5372`；项目与安装清单 SHA-256 均为 `6d5d82436631bc6a28f3bf83f062a6e2a85eb065addb64fd944ba948762e6400`。实际初始化、原报错场景不再刷屏及三类高亮功能仍待游戏内验收；不能据此认定与早先原生闪退有关或无关。

## 3. 功能级验证入口

| 功能 | 自动化覆盖与游戏内验收 |
| --- | --- |
| 夜猫子特性与第三方地点 | [night-owl](../features/night-owl.md#游戏内验收) |
| F8 功能开关 | [feature-settings](../features/feature-settings.md#验证与验收) |
| 访客调度 | [visitor-scheduling](../features/visitor-scheduling.md#验证与验收) |
| 电话冷却清除 | [phone-cooldown](../features/phone-cooldown.md#验证与验收) |
| 电话本地化 | [phone-localization](../features/phone-localization.md#验证与验收) |
| 交易预测 | [trade-forecast](../features/trade-forecast.md#验证与验收) |
| 夜间预测 | [night-forecast](../features/night-forecast.md#验证与验收) |
| 自动证据清除 | [auto-evidence-cleanup](../features/auto-evidence-cleanup.md#验证与验收) |
| 需求与盘查高亮 | [demand-highlight](../features/demand-highlight.md#验证与验收) |
| 自动鉴定 | [appraisal-assistant](../features/appraisal-assistant.md#验证与验收) |
| 改造人检测 | [aug-detection](../features/aug-detection.md#验证与验收) |
| 弹药、火药、打印芯片与弹药盒 | [ammo-gunpowder](../features/ammo-gunpowder.md#验收) |
| 一键上货与交易利润栏 | [one-click-stocking-and-profit](../features/one-click-stocking-and-profit.md#验收标准) |

所有功能手册中的游戏内复选项目前均未执行；勾选时必须基于真实运行记录，并注明必要的版本或场景差异。

## 4. 全局游戏内验收

以下项目均为**未测试**，与各功能手册中的专项清单互补。

### 4.1 加载与生命周期

- [ ] 本地 Mod 被发现，ID 为 `nextopeningvisitors`。
- [ ] 启用并按要求重启后出现 `Initialized: Probably Managed / 经营有方 v1.8.0`。
- [ ] 没有缺失方法、字段、Harmony 目标或程序集异常。
- [ ] 本地与 Workshop 没有同时加载两份副本。
- [ ] 禁用后不再生成预测、高亮、放大镜提示或自动电话，重启用无残留异常。
- [ ] 重复启用、禁用和加载不会重复创建服务、宿主或 UI。

### 4.2 存档与历史读档

- [ ] 修改预约、冷却和自动服务后保存、退出、重载，状态符合对应存档。
- [ ] 新档、旧档、两个独立存档和历史读档互不污染。
- [ ] 禁用 Mod 不重写或破坏现有存档。
- [ ] 写档失败或异常恢复不会静默改动现金、调查或报价状态。

### 4.3 兼容与渲染

- [ ] 与常用 UI、电话、访客和罪案 Mod 组合检查补丁顺序与预测失配。
- [ ] 测试高亮和鉴定前停用 `ClientDemandHighlight` 与 `AppraisalAssistant` 并重启，确认无双份边框、窗口或输入覆盖。
- [ ] 11 种语言回退正常，常用分辨率和 UI 缩放下字体、换行、按钮及长文本无裁切或遮挡。
- [ ] 游戏版本变化后重新核对全部补丁目标、字段、常量与公式。

## 5. 构建与发布产物检查

发布前应实际核对：

1. 编译器返回成功，且构建时间戳更新；
2. `build/NextOpeningVisitors.dll` 与 `Mods/NextOpeningVisitors/NextOpeningVisitors.dll` 一致；
3. 本地安装目录的 `manifest.xml` 与项目清单一致；
4. 清单、程序集和初始化日志版本一致；
5. `release/NextOpeningVisitors/` 仅包含最新清单、DLL 和 `Textures/Items/`；
6. 发布目录没有 PDB、游戏程序集、反编译材料、测试、日志、预览对照图或本地设置。

## 6. 发布前记录模板

```text
版本：1.6.0
游戏版本：0.46D
构建提交／源码状态：当前工作区候选代码
规则测试日期与结果：<按第 2 节实际执行结果填写>
官方扫描日期与结果：<按第 2 节实际执行结果填写>
游戏内已测场景：用户确认库存香烟鉴定窗口可见
未测场景：动态配件撤框、其他鉴定物品、各功能专项清单及本文件全局清单
已知问题：当前候选代码仅有上述局部真实运行证据，不能视为完整游戏内验收
兼容 Mod 组合：未测试；测试前须停用两个同功能第三方 Mod
发布目录文件清单：manifest.xml、NextOpeningVisitors.dll
Workshop：1.6.0 已于 2026-11-02 上传原项目 3829299781；接口公开、未封禁，页面仍有社区审查提示
```

未执行的检查必须写“未测试”，不能根据代码推断写成“通过”。发布新版本时复制本模板到对应发布记录，再按实际证据更新当前文件。

## 7. 当前发布状态

1.8.0 本地发布包已于 2026-11-30 就绪，详见[1.8.0 发布记录](v1.8.0.md)。本次未上传创意工坊，未调用 `SubmitItemUpdate` 或 `CreateItem`，未新建 Workshop 项目；用户将自行更新既有项目 `3829299781`。验证时游戏正在运行，本地安装和游戏内验收尚未执行；本次未提交或推送 Git。

1.7.5 本地发布包已于 2026-11-28 就绪，详见[1.7.5 发布记录](v1.7.5.md)。

1.7.4 本地发布包已于 2026-11-27 就绪，详见[1.7.4 发布记录](v1.7.4.md)。

1.7.3 本地发布包已于 2026-11-27 就绪，详见[1.7.3 发布记录](v1.7.3.md)。

1.7.2 本地发布包已于 2026-11-26 就绪，详见[1.7.2 发布记录](v1.7.2.md)。

1.7.0 曾于 2026-11-20 上传同一 Workshop 项目 `3829299781`。当时 `SubmitItemUpdate` 返回成功；远程接口确认文件大小为 268428 字节、内容 ID 为 4895355402611120545，项目公开且未封禁。用户发现实际页面仍显示旧描述后，已对同项目重新提交当时描述。第二次提交后的页面曾返回“隐藏或无权限查看”。最终文件哈希与说明见[1.7.0 发布记录](v1.7.0.md)。1.7.0 未执行客户端下载后的逐字节核验。