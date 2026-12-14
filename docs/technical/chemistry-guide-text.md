# 化学入门指南配方补充 · 技术手册

## 目标与非目标

- 目标：在《化学入门指南》四处段落中，只新增用户确认的句子（t266u／t267u），原有文字不改。
- 开关：**用户决定（t268u）不加齿轮开关，默认开启。** 不新增 `ModFeature`，不新增开关标签。
- 非目标：咖啡因片第2步「萃取」、第 1 页、第 5 页、李北文的奥克莫吸配方纸条、修改游戏文件。（原非目标「调整页面布局或字号」：t269u 用户要求修复遮挡，已做排版修复，见下文「排版修复（t269u）」；字号仍不改。）

## 书页文字来源（0.46D 核实）

- 物品 `chemistry_guide`（`MiscItemDirectory.ChemistryGuide`）激活时调用 `MultiPageUIManager.Instance.OpenUI(3)`。
- 场景 `level1` 中 `CanvasPaperUI/_MultiPage/BookChemistry` 下有 Page1–Page5。每个文本对象挂 `TextMeshProUGUI` + `LocalizeStringEvent` + `TMPLocalizer`（后者只换字体）。
- `LocalizeStringEvent` 通过 key id 绑定 **UI 字符串表**（Addressables `localization-string-tables-*` 包）中的 `book_chem_*` 条目。例：第 2 页第2步正文 = `book_chem_p2_s2_body`。
- 显示字符串由 `LocalizedStringDatabase.GenerateLocalizedString(StringTable table, StringTableEntry entry, ...)`（protected internal）生成，`LocalizeStringEvent` 在启用／切换语言时通过 `LocalizedString.StringChanged` 收到结果并写入 TMP。
- `book_chem_*` 在代码中只被李北文纸条复用了标题键（`book_chem_p2_s1_title`、`book_chem_p2_s2_title`），正文四处键没有其他调用者。

## 覆盖方式（t288u 起：TMP 直写，不再挂 Localization）

### 为什么改

旧实现 Harmony 补丁字符串目标 `UnityEngine.Localization.Settings.LocalizedStringDatabase.GenerateLocalizedString`。官方扫描器把挂到 Unity.Localization（非 `Assembly-CSharp`）的补丁记为即将停用能力 `reflection-external`（出现在 `Pending` / `DeprecatedCapabilities`，启用确认框会向玩家要权限）。用户要求改挂接方式消除该提示（t288u）。不得引用 Unity.Localization，不得用 Traverse／GetProperty／GetField／GetMethod 绕读本地化对象，不得改扫描器或信任逻辑。

### 现行挂接

1. `ChemistryGuideLayoutAdapter` 已有 Harmony Postfix：`typeof(MultiPageUIManager).ShowPage`（主程序集，扫描不记 reflection-external）。
2. 在 `ApplyAll(book)` **排版测量之前**调用 `ChemistryGuideTextAdapter.ApplyToBook(book)`。
3. `ApplyToBook` 按固定场景子节点找到四处 `TextMeshProUGUI`／`TMP_Text`，对 `tmp.text` 调用纯规则 `ChemistryGuideTextRules.TryApply`；状态为 `Applied` 时写回 `tmp.text` 并 `ForceMeshUpdate()`。
4. 语言：`LocHelper.GetCurrentLocaleCode()`。未知语言回退英文新增句（规则内已有）。
5. 仍只处理四个逻辑键（与场景节点绑定，不再从 `TableEntryReference` 解析）：

| 键 | 场景节点（BookChemistry） | 原版行数 | 新增 |
| --- | --- | --- | --- |
| `book_chem_p2_s2_body` | PageIndex=1, Section=3, Text=1 | 4 | 溶剂行（索引 2）后插入 1 行 |
| `book_chem_p3_s3_body` | PageIndex=2, Section=5, Text=1 | 4 | 韧棉过滤行（索引 0）后插入 1 行 |
| `book_chem_p4_s2_body` | PageIndex=3, Section=4, Text=1 | 1 | 末尾追加 2 行 |
| `book_chem_p4_s3_body` | PageIndex=3, Section=5, Text=1 | 3（中间一空行） | 末尾追加 3 行 |

6. `AlreadyPresent`／`LayoutMismatch`／异常行为与改前相同：不重复叠加；行数不符不改；异常保留原版并打一次调试日志。
7. 翻页、切语言：沿用布局侧 `_pendingChecks` 与 locale 变更检测，多次 `ApplyAll`，因此本地化晚一帧写入 TMP 后仍会补上。
8. 借鉴「合法药物拓展」的思路（挂 `MultiPageUIManager`、写 TMP），不复制其代码。

### 已废弃（勿再使用）

- `[HarmonyPatch("UnityEngine.Localization...")]` / `GenerateLocalizedString` Postfix。
- `ChemistryGuideReferenceText`（从 `TableEntryReference.ToString()`／表 `ToString()` 解析键与语言）——仅服务于旧本地化补丁，已删除。

## 文件

- `src/ChemistryGuideTextRules.cs`：纯规则，四个键、各语言新增句、插入位置、状态。
- `src/ChemistryGuideTextAdapter.cs`：按场景节点写 TMP、调试日志；由布局适配器在 `ShowPage`／Tick 路径调用。
- `src/ChemistryGuideLayoutAdapter.cs`：`ShowPage` 挂接；先 `ApplyToBook` 再排版。

## 调试日志

- 走 `DebugLog.Log`（前缀 `[debug] `），受已有调试日志开关 `DebugLogging = 27` 控制。
- 每个「键＋表语言＋状态」只记一次：
  - `Chemistry guide text supplemented: key=... tableLocale=... additionsLanguage=... (always on, no toggle)`
  - `Chemistry guide text already supplemented: ...`
  - `Chemistry guide text NOT changed, unexpected vanilla layout: ... text=...`
  - `Chemistry guide text supplement failed; vanilla text kept. <异常>`

## 排版（场景数据核实）

- 文本框固定尺寸，无滚动条、无遮罩。
- TMP 自动缩小：p2 第2步 13.8（7–14）；p3 第3步 14（12–14）；p4 准备 14（12–14）；p4 反应 14（7–14）。溢出模式 Overflow。
- 自动缩小能吸收一部分新增行；缩到最小值后仍放不下会画出文本框，可能与相邻元素重叠（芬太「反应」下方的警告、芬太「准备」下方的「反应」分隔条、咖啡因第3步下方的第4步、梦尘第2步下方的「切勿过热」）。需要游戏内确认。

## 扫描验证（t288u）

- 必须使用会打印 `Pending` 与 `DeprecatedCapabilities` 的扫描程序（例如 `%TEMP%\nov_pending_scan\PendingScan.dll` 调官方 `ModScanner`），不能只看项目 `tests/ScanMod` 的 Capabilities/Findings。
- 期望：`Capabilities: <none>`，`Findings: 0`，`Pending: 0`，`DeprecatedCapabilities: <none>`，`Refused: False`。

## 测试

- `tests/ChemistryGuideTextRulesTests.cs`：中文四处拼接结果逐字比对、原有各行顺序保留、非目标键不变、幂等、布局不符不改、7 种其他语言都有译文、不支持语言用英文、德／日／西项目符号、CRLF。
- `run_tests.py`：新增两项源文件；另外改为通过 csc 响应文件传参，因为引用包有 260 多个 DLL，命令行超过 Windows 32767 字符上限（WinError 206）。

## 排版修复（t269u，2026-12-10）

用户反馈（t269u）：「芬太片这一页排版有问题，有文字被挡住了看不到」。截图中第 4 页「芬太片资料」的「准备」下新增的第二行 `- 用韧棉织物过滤，去除碎屑` 被下方橙色「反应」分隔条盖住。**原先列为非目标的「调整页面布局或字号」因此改为本次要做的排版修复**；字号仍不改。

### 遮挡原因（level1 场景数据核实，坐标为页面局部坐标，y 向上，页面 480×580，底边 -290）

- 第 4 页子物体顺序（绘制顺序，后者盖前者）：0 Title (7)、1 Title (8)、2 引言、3 Section1（基础原料）、4 Section2（准备）、5 Section2 (1)（反应）、6 警告、7 Section2 (2)（成型封装）。
- 「准备」正文 `[734]`（`book_chem_p4_s2_body`）：顶 94.8，底 21.2，宽 446.5，高 73.6，顶部对齐，自动缩小 14（最小 12）。
- 「反应」分隔条 `[2035]`（`notebook_manual_section` 精灵，不透明，颜色约 (0.73, 0.57, 0.40)）：顶 29.2，底 1.2，高 28。
- 原版里「准备」文本框底部就已经伸进「反应」分隔条 8 个单位。文本框所在的「准备」区块是第 4 个子物体，「反应」区块是第 5 个，所以分隔条后画，盖在伸进去的文字上。页面及祖先都没有 Mask／RectMask2D，溢出模式 Overflow，文字不会被裁掉，只会被后画的分隔条盖住。
- 按字体度量离线估算（Noto Sans SC：pointSize 90，ascender 104.4，descender -25.92；TMP 段落间距为 0）：中文补充后「准备」共 4 行，自动缩小到约 12.7，文字底约 21.2，正好落在分隔条覆盖范围内，与截图一致。

### 修复方法（运行时，不改场景文件、不改文字、不改字号）

- 新增 `src/ChemistryGuideLayoutRules.cs`（纯计算）和 `src/ChemistryGuideLayoutAdapter.cs`（运行时）。
- 触发：Harmony Postfix `MultiPageUIManager.ShowPage`（打开书、翻页都会调用）。确认 `books[3]` 是 `BookChemistry` 后调整三页。切换语言（`LocalizationSettings.SelectedLocaleChanged`）后再检查 3 帧，因为本地化文字可能稍后才写入。
- 测量：对补充后的正文调用 `ForceMeshUpdate()`，用 `textBounds.min.y` 得到实际渲染文字的底部，换算到页面坐标；遮挡元素取其 RectTransform 顶边。
- 计算：`needed = 遮挡元素顶 + 4（间隙） - 文字底`；`available = 被移动元素中最低的可见元素底 - (页面底 -290 + 4)`；`shift = min(needed, max(available, 0))`。不需要时 shift = 0，原版排版保持不变。
- 每次先恢复记录的原版位置再计算，重复调用不会叠加。停用模组（`OnDisable`）时恢复原版位置。
- 移动的是遮挡元素及其后面的同级元素（整块下移，保持它们之间的相对位置）：
  - 第 4 页：Section2 (1)「反应」（含分隔条和正文）、警告、Section2 (2)「成型封装」。
  - 第 2 页：提示「切勿过热」、Section2 (1) 第3步、Section2 (2) 第4步（只在测到重叠时）。
  - 第 3 页：Section2 (2) 第4步（只在测到重叠时）。
- **没有放大「准备」文本框**：它开启了 TMP 自动缩小（12–14）。文本框变高后，自动缩小会把字号放大回接近 14，文字反而更往下伸，抵消放大的效果。只下移下方元素即可让溢出的文字露出来，因为没有遮罩。
- 调试日志：走 `DebugLog.Log`，受调试日志开关控制；同一页内容不变时只记一次：
  `Chemistry guide layout page4 Fanta preparation: textBottom=... coverTop=... lowestMoved=... pageBottom=... needed=... available=... shift=... [ (limited by page bottom)] fontSize=... reason=show page|locale changed`

### 第 2、3 页检查（离线估算）

- 第 2 页梦尘第2步正文 `[313]`（居中对齐）底 27.3，下方提示 `[1185]` 顶 29.3。中文补充后文字底约 38.9，没有重叠；法／德／西估算文字底约 27.3，可能与提示轻微重叠（约 2 个单位）。
- 第 3 页咖啡因第3步正文 `[1350]`（居中对齐）底 -164.6，下方第4步分隔条顶 -167.1。中文补充后文字底约 -163.8，间隙约 3；英文约 0.8；法／德／波／俄／西估算会伸进第4步分隔条。
- 运行时代码对这两页用同一套测量：测到重叠才下移，中文预计不动。

### 其他语言风险（离线估算，未在游戏内验证）

- 第 4 页「准备」补充后估算文字底：英／波约 13.1，法／德／俄／西约 -3.3。需要下移约 20 和约 36.5。
- 第 4 页底部可用空间：成型封装区块中最低的可见元素是图标 `[821]`，底 -246.5；到页面底 -290 留 4 的边距，可用约 39.5。包装正文估算底：中文 -213，法／德／俄／西 -230。
- 因此其他语言大多能放下；估算误差若多出一行（12 号字约 16 单位），法／德／俄／西可能放不下，日志会显示 `(limited by page bottom)`。
- 第 3 页第4步正文在德／俄／西估算已经低于页面底（约 -335），这些语言几乎没有下移空间。

### 测试

- `tests/ChemistryGuideLayoutRulesTests.cs`：中文第 4 页估算值需要下移 12、不重叠时不下移、间隙刚好时不下移、受页面底部限制、没有可用空间。
