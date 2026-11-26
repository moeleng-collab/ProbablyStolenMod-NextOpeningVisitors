# 当前验证记录

- 代码版本：`1.7.1`
- 目标游戏：《Probably Stolen》`0.46D`
- 自动化执行日期：2026-11-21；用户验收反馈日期：2026-11-20
- 源码状态：当前工作区 1.7.1，模组名称已统一为 `Probably Managed / 经营有方`，内部 ID `nextopeningvisitors` 与 Workshop ID `3829299781` 保持不变
- 真实游戏内验收：用户于 2026-11-20 确认 1.7.0“夜猫子”功能测试无问题；1.7.1 仅更新名称、夜猫子绿色 Item Sprite 和发布资料，实际图标显示仍需重启确认
- 发布包：规则测试 `PASS: 2790 assertions`，官方扫描 `Refused: False`、`MethodsScanned: 387`、`Capabilities: <none>`、`HardFlags: 0`、`Findings: 0`；发布目录仅含 1.7.1 manifest、DLL 和 `Textures/Items/night_owl_icon.png`，共 3 个文件、269,666 字节。上传结果待确认

本文是当前自动化数字和全局验证状态的唯一记录。功能级覆盖范围与游戏内清单见[总索引](../README.md#功能手册)，不要在本文件复制各功能全文。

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

所有功能手册中的游戏内复选项目前均未执行；勾选时必须基于真实运行记录，并注明必要的版本或场景差异。

## 4. 全局游戏内验收

以下项目均为**未测试**，与各功能手册中的专项清单互补。

### 4.1 加载与生命周期

- [ ] 本地 Mod 被发现，ID 为 `nextopeningvisitors`。
- [ ] 启用并按要求重启后出现 `Initialized: Next Opening Visitors v1.7.0`。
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
5. `release/NextOpeningVisitors/` 仅包含最新清单和 DLL；
6. 发布目录没有 PDB、游戏程序集、反编译材料、测试、日志或本地设置。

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

1.7.0 已于 2026-11-20 上传既有 Workshop 项目 `3829299781`。`SubmitItemUpdate` 返回成功；远程接口确认文件大小为 268428 字节、内容 ID 为 4895355402611120545，项目公开且未封禁。用户发现实际页面仍显示旧描述后，已对同项目重新提交当前描述，最终更新时间为 1795143018，远程描述仍与本地 BBCode 逐字一致。第二次提交后的页面返回“隐藏或无权限查看”，新版描述尚待页面恢复可见后复验。最终文件哈希、用户验收边界与两次提交说明见[1.7.0 发布记录](v1.7.0.md)。本次未执行客户端下载后的逐字节核验。
