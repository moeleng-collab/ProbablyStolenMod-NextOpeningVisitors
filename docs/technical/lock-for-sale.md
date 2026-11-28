# 锁定出售技术手册

- 当前状态：已随 1.7.5 打包。网格 Transpiler 与槽位逻辑已移除，使用本功能自己的原生单行 `PixelWindow`，通过官方 `PixelWindow.Show/Hide` 后缀跟随整个右键菜单显隐，不读取或修改官方网格。用户于 2026-11-28 19:26 实机反馈“没问题了”；升版后的自动化与发布文件哈希见当前验证记录。此前：2026-11-28 已按身份规则修正第 8 槽识别，避免把官方「固定」当成锁定行。已随 1.7.4 纳入本地发布包。**源码已实现**。已按该规格实现（2026-11-27 16:40 CST Asia/Shanghai 已构建并通过测试与扫描；DLL 360,448 字节，SHA-256 `5297acfa3bacc07dd648c328cbb76675eb8be43eb04ea2afcd15c8d43684aaca`）。规则测试 PASS: 4073 assertions；官方扫描 Error: <none>，Refused: False，MethodsScanned: 638，Capabilities: <none>，HardFlags: 0，Findings: 0。当时《Probably Stolen》仍在运行（PID 20692），故未覆盖安装 `Mods/NextOpeningVisitors/`（Mods 仍为 15:10 的上限构建，349,184 字节，SHA-256 `7f0cd114318ed4efdd9b420404774a3e9c1dd3cbd18624ef4d5925e6968c08e0`）。关闭游戏后应安装这份同时包含混合利润公式与锁定出售的 DLL。15:52 未含混合成本的构建与 16:14 仅利润构建都不得再安装。清单仍为 1.7.3 / 0.46D。 16:45 实机故障已按更安全钩子修复（2026-11-27 16:52 CST Asia/Shanghai）。规则测试 PASS: 4082 assertions；官方扫描 Error: <none>，Refused: False，MethodsScanned: 647，Capabilities: <none>，HardFlags: 0，Findings: 0。DLL 361,472 字节，SHA-256 `0abd304100c6c9094c915b7db45370e87ddee1f914d201126e5b35d3c7a72926`。游戏当时已关闭，已覆盖安装到 `Mods/NextOpeningVisitors/`，构建与安装哈希一致。清单仍为 1.7.3 / 0.46D。
- 目标游戏：《Probably Stolen》`0.46D`
- 对应需求规格：[锁定出售（一键上货附加）](../features/lock-for-sale.md)

实现必须按该规格的锁定规则进行，不得在本文与设计文档落盘前开始功能编码。

## 1. 原版机制与证据

已确认事实见设计文档证据表。实现直接依赖：

- 菜单在 `ItemContextHandler.OnEventInit` 里一次性建好 `contextWindow` + `GridPixelElement(1, 7)` 七个私有 `RichTextElement`。不能改官方 7 行网格尺寸；应再向同一个 `contextWindow` 附加一行 `GridPixelElement(1, 1)`（或等价的单一 `RichTextElement`），官方窗口会把它排在「固定」下面。
- 行必须使用官方 `RichTextElement` + `SetText(text, 10000, RenderHandler.ColorPalette.…)`，标签 `ContextMenuNode`，物件名 `nodeButtonLockStocking`，颜色与原版 `textColor` / `textSelectColor` 相同。打开菜单时把第八行纳入与官方相同的宽度拉齐。
- 右键流程：`OnEventPress` 设置私有 `currentItem`，再 `UpdateConditions`、`UpdateSelectButtonColor`、`EqualizeButtonWidths`、`Validate`、`Show`。松开后 `FindRichTextNode` 凭 `ContextMenuNode` 与 `RichTextElement` 命中，再 `TriggerButton`。我们的行必须能被这条射线命中，并在 `TriggerButton` 里先行处理。
- 种类键：`GameItem.identifier`。灌装只改液体标签与 `SetGameItemType`，不改 identifier。
- 持久化：`ModHelper.SetModData` / `GetModData`，键 `lock_for_sale.types`，模组 id `nextopeningvisitors`。数据在 `PlayerStore.modData`（`[ES3Serializable]`）。不要用 `ModConfig`，不要在模组代码里直接 `File` / `JsonUtility` / `WriteModDataFileText`（避免扫描 Capabilities，也避免全局名单串档和被官方重置清掉）。
- 不得在 `OnEnable` 调用 `LocHelper.GetCurrentLocaleCode()` 或读 `SelectedLocale`。

## 2. 分层

| 文件 | 层 | 职责 |
| --- | --- | --- |
| `src/LockForSaleRules.cs` | 纯规则 | 种类键规范化、集合增删、文本序列化、菜单是否可见、上货是否排除。不引用 Unity 行为，不读 `FeatureSettings` 静态生命周期以外的纯布尔输入。 |
| `src/LockForSaleStore.cs` | 适配器 | 在有 `PlayerStore` 时用官方 ModData 读写；维护内存缓存；无局时不写、读为空。 |
| `src/LockForSaleMenu.cs` | UI 钩子 | Harmony 注入第八行、按开关显隐、点击切换锁定。 |
| `src/OneClickStockingAdapter.cs` | 适配器（既有） | `Collect` 时若该件种类被锁，不加入候选，但仍向容器子物递归。 |
| `src/TradeTabletLocalization.cs` | 本地化（既有） | 增加锁定/解锁 11 语键。 |
| `tests/LockForSaleRulesTests.cs` | 测试 | 见第 6 节。 |

不改 `FeatureSettingsState`、`FeatureCatalog.All`、`FeatureSettings.cs` 的分组登记。`ApplyFeature(OneClickStocking)` 已有的 `TradeTabletUI.NotifySettingsChanged()` 保持；关掉上货后下一次打开右键菜单即隐藏本行即可，不必另注册开关。

读档/开新档：在既有 `NextOpeningVisitorsMod.HandleGameLoaded` / `HandleNewGame` 里调用 `LockForSaleStore.Reload()`，从当前 `PlayerStore.ModData` 刷新缓存。新游戏 `modData` 为空，名单为空。

## 3. 纯规则

```
TypeKey(identifier) -> string
  去掉首尾空白；null 或空 → ""

MayShowMenuRow(stockingEnabled, typeKey) -> bool
  stockingEnabled 为 false 或 typeKey 为空 → false
  否则 true

IsLocked(typeKey, lockedKeys) -> bool
  typeKey 非空且集合包含该键

ShouldExcludeFromStocking(stockingEnabled, typeKey, lockedKeys) -> bool
  仅当 MayShow 的同类门闩为真且已锁定时排除
  stockingEnabled 为 false → 永不排除

Toggle(typeKey, lockedKeys) -> 新集合
  空键不变；已锁定则移除，否则加入

Serialize(lockedKeys) -> string
  去空、去重、按序数排序，以换行连接；空集合为 ""

TryParse(text, out lockedKeys) -> bool
  null/空 → 成功且空集合
  按换行（兼容 `\r\n`）拆分，再 Trim，忽略空行，去重
```

`ShouldExcludeFromStocking` 与菜单显隐共用同一开关布尔，避免上货关着却仍排除。

## 4. 菜单钩子

### 4.1 16:40 构建的根因（已用实机日志核对）

16:40 那份实现会在 `EqualizeButtonWidths` / `UpdateSelectButtonColor` 里调用 `EnsureHost`，把官方 `PixelWindow` 唯一的 `childElement`（`GridPixelElement(1, 7)`）拆掉，把七个官方 `RichTextElement` 挪到新建的 `1×8` 网格上，再 `Object.Destroy` 原来的官方网格。这是错误的：

- `PixelWindow.Attach` 会替换唯一子元素（`analysis/v046d/Assembly-CSharp/PixelWindow.cs` 约 711–738 行）。
- `GridPixelElement.Detach` 每次都会 `Validate()`，并向上冒泡到父窗口再 `Validate()`（同目录 `GridPixelElement.cs` 约 361–380、184 行）。
- 销毁官方 `TreeNodeRender` 后，官方按钮字段指向已毁对象。之后每一帧 `InputActionManager.Update` 都会走到 `ItemContextHandler.OnEventUpdate` → `UpdateSelectButtonColor` → `SetText`，抛出 `NullReferenceException`。

实机证据（2026-11-27 16:43 CST Asia/Shanghai，`GameLog_2026-11-27_16-43-11.txt` / `Player.log`）：玩家在晨报之后开始右键；16:43:36 起约 15 秒内出现 2660 条 `NullReferenceException`，栈顶为 `InputActionManager.Update_Patch3`。这就是「卡住」。16:43:53 返回主菜单时，`TreeNodeRender.Instantiate` 仍在已损坏的渲染树上空引用。再读同一档后，官方七行无法再 `SetText`，右键菜单看不到选项；我们的 hook 还在吞掉 `update/size/equalize/reset` 异常（`Player.log` 在二次进档后反复出现，且没有具体异常正文）。

### 4.2 更安全的钩子（已锁定，必须按此实现）

**禁止**再拆卸、替换或销毁官方上下文网格。正确做法：

1. **不再使用 Transpiler 扩展或修改官方网格。** 2026-11-28 17:26:22 实机日志明确显示 1×9 扩展未生效，按钮在槽位读取前就被禁用；继续调整行数不能解决该前置失败。
2. `ItemContextHandler.OnEventInit` 后缀只读取官方 `contextWindow`，新建本功能自己的单行 `PixelWindow`，放入一个 `RichTextElement`（`nodeButtonLockStocking`）。窗口与按钮均标记 `ContextMenuNode`，`forceRaycast = true`，父节点与官方菜单相同为 `RenderHandler.current.overlayRoot`，padding 复制官方窗口。`PixelWindow.Attach` 只作用于本功能的新窗口，绝不调用官方 `contextWindow.Attach`。
3. 对 `PixelWindow.Show(Vector2, Vector2, bool)` 加后缀，仅在显示的是本功能记录的官方 `contextWindow` 时执行：若一键上货开启且 `currentItem.identifier` 非空，调用本功能窗口的同名 `Show`，其 Y 平移为官方 `worldTranslation.y - contextWindow.heightPixels`，X 不变。这样锁定行位于整个官方菜单（含固定）下方，并使用官方边界修正与窗口管理。
4. 对 `PixelWindow.Hide` 加后缀，官方 `contextWindow` 隐藏时同步隐藏本功能窗口。`OnDisable` / `Cleanup` 也只隐藏本功能窗口。官方排序菜单、重置和停止流程因此不会留下锁定行。
5. `UpdateSelectButtonColor` / `ResetButtonColor` 后缀只更新本功能按钮文案与选中色；`EqualizeButtonWidths` 后缀把本功能按钮与官方七行拉成同宽，并调用本功能窗口 `Validate()`。不得再 Attach/Detach/Destroy 官方网格。
6. `TriggerButton` 前缀命中本功能 `RichTextElement` 时切换锁定并调用 `ItemContextHandler.Stop()`；官方 `FindRichTextNode` 通过 `ContextMenuNode` 与 `TreeNodeRender.parent.element` 找到按钮，点击后官方窗口隐藏后缀同步关闭本功能窗口。
7. 所有 hook 用 `LockForSaleHookRules.TryEnter` 防重入。异常不得每帧刷屏，相同错误只记一次并累计抑制次数。读档或新开局重新创建本功能窗口前，先隐藏旧引用，不沿用已销毁对象。
8. **禁止**对官方网格或任何已有按钮调用 `Detach` / `DetachAll` / `Destroy`，不得替换官方 `PixelWindow.childElement`，也不得移动官方或其他 Mod 的按钮。官方「固定」的文案、相对顺序与 `ItemPinHelper` 行为完全由官方处理；本功能只拥有并显示自己的单行窗口。


## 5. 上货排除与持久化

在 `OneClickStockingAdapter.Collect` 中，当 `client.IsClientBuyingThisItem(item)` 为真、准备加入候选之前，若 `ShouldExcludeFromStocking(...)` 为真则不加入。若该件仍有内容窗口，继续按现有规则向未上锁子物递归，以便锁定一只箱子种类时仍可上货箱内未锁定的商品。已在柜台集合（`onCounter`）中的物品仍按现有早退，不在此撤柜。

`LockForSaleStore`：

- 内存 `HashSet<string>` 缓存。
- `Reload()`：`GetModData(ModId, Key, "")` 后 `TryParse`；无 `PlayerStore` 则空缓存。
- `Toggle` / 写入：更新缓存后 `SetModData(ModId, Key, Serialize(缓存))`。无局时不写。
- 官方存档会把整个 `modData` 写入该档；不必另接保存事件。

## 6. 测试

纯规则必须覆盖：

- 空/空白 identifier 不显示菜单行、不可锁定、序列化忽略。
- 上货关闭：不显示菜单行、不排除（即使集合里已有该键）。
- 上货开启：锁定后排除同一 identifier 的所有件；解锁后不再排除。
- 不同 identifier 互不影响。
- 序列化去重排序、换行解析、空名单。
- `large_bottled_water` 无论调用方把它当成空瓶还是灌满瓶（同一 identifier）都一起锁定。
- 11 语锁定/解锁文案非空，未知语言回退英文。
- 身份与落位：第 8 槽为空或已是 `nodeButtonLockStocking` 才可认领；若官方「固定」（或其他非锁定按钮）落在第 8 槽且 `(0, 6)` 为空，计划是先移回官方钉住行再认领，不得把该官方按钮当成锁定行；`(0, 6)` 与 `(0, 7)` 都被占用时保持原版菜单。

不得削弱已有布局、上限、利润（含混合瓶）测试。不得增加 FeatureCatalog 计数断言。

## 7. 构建、扫描与安装

- `python Modding/NextOpeningVisitors/run_tests.py`
- `python Modding/NextOpeningVisitors/build.py --no-install`（若游戏正在运行，禁止默认安装）
- `python Modding/NextOpeningVisitors/run_scan.py`：Error 无、Refused False、HardFlags 0、Findings 0、Capabilities 无
- 清单保持 1.7.3 / 0.46D
- 仅当 `Probably Stolen.exe` 未运行时，把新 DLL 安装到 `Mods/NextOpeningVisitors/`。游戏在运行则保持 Mods 不动，并说明需先退出。不要安装 15:52 的未含混合成本 DLL，也不要安装 16:14 的仅利润构建（本构建应同时包含利润修正与锁定出售）。
