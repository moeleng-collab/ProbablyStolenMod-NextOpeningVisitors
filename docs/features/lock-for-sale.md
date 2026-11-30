# 锁定出售（一键上货附加）

- 当前状态：已随 1.7.5 打包。使用本功能自己的原生单行 `PixelWindow`，跟随官方右键窗口显示在「固定」下方并同步关闭；不再扩展、读取或移动官方网格和任何已有按钮。用户于 2026-11-28 19:26 实机反馈“没问题了”，确认按钮缺失问题已解决；锁定名单存档读写、11 语言和全部 Mod 组合仍不属于本次逐项验收范围。此前：2026-11-28 已修复右键菜单丢失官方「固定」的回归（锁定行只按自建 `nodeButtonLockStocking` 识别，不再把第 8 槽里的官方按钮当成锁定行）。已随 1.7.4 纳入本地发布包。**源码已实现**。已按该规格实现（2026-11-27 16:40 CST Asia/Shanghai 已构建并通过测试与扫描；DLL 360,448 字节，SHA-256 `5297acfa3bacc07dd648c328cbb76675eb8be43eb04ea2afcd15c8d43684aaca`）。规则测试 PASS: 4073 assertions；官方扫描 Error: <none>，Refused: False，MethodsScanned: 638，Capabilities: <none>，HardFlags: 0，Findings: 0。当时《Probably Stolen》仍在运行（PID 20692），故未覆盖安装 `Mods/NextOpeningVisitors/`（Mods 仍为 15:10 的上限构建，349,184 字节，SHA-256 `7f0cd114318ed4efdd9b420404774a3e9c1dd3cbd18624ef4d5925e6968c08e0`）。关闭游戏后应安装这份同时包含混合利润公式与锁定出售的 DLL。15:52 未含混合成本的构建与 16:14 仅利润构建都不得再安装。清单仍为 1.7.3 / 0.46D。 16:45 实机故障已按更安全钩子修复（2026-11-27 16:52 CST Asia/Shanghai）。规则测试 PASS: 4082 assertions；官方扫描 Error: <none>，Refused: False，MethodsScanned: 647，Capabilities: <none>，HardFlags: 0，Findings: 0。DLL 361,472 字节，SHA-256 `0abd304100c6c9094c915b7db45370e87ddee1f914d201126e5b35d3c7a72926`。游戏当时已关闭，已覆盖安装到 `Mods/NextOpeningVisitors/`，构建与安装哈希一致。清单仍为 1.7.3 / 0.46D。
- 目标游戏：《Probably Stolen》`0.46D`
- 相关技术手册：[锁定出售技术手册](../technical/lock-for-sale.md)
- 隶属功能：[一键上货与交易利润栏](one-click-stocking-and-profit.md)

## 动机与用户故事

玩家在收购顾客到店后使用「一键上货」时，不希望某一种自己还要留着或打算手摆的商品被自动摆上柜台。希望：

1. 作为店主，在库存里对某件商品打开原版右键菜单，增加「锁定出售」；锁定后，一键上货不再挑选这一种商品。
2. 作为店主，锁定之后再次打开同一菜单，该项变为「解锁出售」，解除后该种类重新参加一键上货。
3. 作为店主，仍可亲手把已锁定种类摆上柜台并按原版出售卖出；锁定只约束一键上货，不改变官方出售。

2026-11-27 16:27 提出；16:31 明确「这属于一键上货的附加，不需要新增开关」。

## 范围与非目标

范围：

- 在官方物品右键菜单（截图中的暗红/棕色列表：打开、使用、装备、激活、切换、卸载、固定）末尾增加一行，样式与原版各行一致。
- 按官方物品种类标识锁定或解锁；一键上货在收集候选时排除已锁定种类。
- 只挂在现有 `ModFeature.OneClickStocking` 开关上。不加新的 `ModFeature`、不加新的 `ModConfig` 键、不改 `FeatureCatalog.All` 的 17 项计数。
- 锁定名单随当前存档保存，读档与退出游戏后再载入同一存档后仍然有效。

非目标：

- 不新增齿轮开关，不改「全部关闭」/「恢复默认」要处理的布尔键。
- 不按单件实例锁定；不是官方「固定」（`ItemPinHelper` / `handler_btn_pin`）。
- 不改变官方出售、议价、现金、库存内容（除一键上货不再自动摆放被锁种类），不弹出自定义窗口。
- 锁定某一种类时，不自动把已经摆在后柜台上的该种类撤下来；只影响之后的一键上货。
- 不发明新图标或新按钮贴图。
- 不在 `OnEnable` / `ModLoader` 启动阶段调用 `LocHelper.GetCurrentLocaleCode()` 或触碰 `LocalizationSettings.SelectedLocale`。
- 不修改模组制造机，不升版本，不打包、不上传、不提交 Git。
- 不回归已锁定的利润公式（含买空瓶再自灌的混合成本）、平板布局与上货总价值上限。

## 原版机制（已核对，游戏 0.46D）

下列为查阅 `analysis/v046d/Assembly-CSharp` 后的**已确认**事实，不是推断。

| 主题 | 已确认事实 | 证据位置 |
| --- | --- | --- |
| 右键菜单宿主 | `ItemContextHandler` 在 `OnEventInit` 里创建 `PixelWindow`（名/标签 `ContextMenuNode`），内挂 `GridPixelElement(1, 7)`，七行依次为打开、使用、装备、激活、切换、卸载、固定（`buttonOpen`…`buttonPin`） | `ItemContextHandler.OnEventInit` |
| 行样式 | 每行是 `RichTextElement`，标签均为 `ContextMenuNode`；文案用 `SetText(LocHelper.GetLocalizedMechanic(...), 10000, color)`。颜色为 `LightGray` / 选中 `VeryLightGray`，禁用为 `DarkGray` / 选中禁用 `DarkRed`。打开菜单前 `EqualizeButtonWidths` 把七行拉成同一像素宽度 | `SetButtonColor`、`EqualizeButtonWidths` |
| 固定 | 「固定／取消固定」是 `buttonPin`，文案键 `handler_btn_pin` / `handler_btn_unpin`，行为走 `ItemPinHelper`。本功能不得复用该按钮或该套标签 | `SetButtonColor`、`TriggerButton` |
| 打开与点击 | 按下 `triggerKey` 且射线打到非展示-only 的 `GameItem` 时，写入私有 `currentItem`，更新条件与宽度后 `contextWindow.Show`。松开时 `FindRichTextNode` 找到行再 `TriggerButton` | `OnEventPress`、`OnEventRelease` |
| 种类标识 | `GameItem.identifier` 是官方物品类型 id（如 `large_bottled_water`）。品质、议价等特征是同一件上的 `ItemFeature`，不改 identifier。可灌装瓶灌空或灌满只改液体标签和 `GameItemType`（`HOUSEHOLD_GOOD` / `WATER`），identifier 不变 | `GameItem.identifier`、`WaterHelper.UpdateContainerGoodType` |
| 按存档持久化 | `ModHelper.SetModData` / `GetModData` 写入 `PlayerStore.modData`（`[ES3Serializable]` 字典）。只在有当前局时可用（无局时官方会警告）。随该档官方存读，退出再读同一档后仍在。新开一档是空的 `modData` | `ModHelper.ModDataStore`、`PlayerStore.modData` |
| 全局配置 | `ModConfig` 写在 `Application.persistentDataPath/ModConfigs/{modId}.json`，对所有存档生效，并出现在齿轮面板。官方「恢复默认」会重置已登记项。「全部关闭」遍历 `FeatureCatalog.All` 的布尔开关 | `ModConfig.Save`、现有功能开关 |

持久化选择（锁定，不得再改）：锁定名单使用官方 `ModHelper.SetModData("nextopeningvisitors", "lock_for_sale.types", 文本)`，而不是 `ModConfig`，也不是自写配置文件。理由：名单属于当前店铺存档而不是全局开关；能随官方 ES3 存档在读档和退出重进后恢复；不在齿轮面板多出一项，也不会被「全部关闭」或「恢复默认」清掉；不使用模组内 `File` / `JsonUtility`（官方扫描会拒绝）。无局时菜单本身不会出现，不必在主菜单读写。新游戏或另一存档有各自的名单。

## 玩家可见行为（锁定）

### 菜单
锁定出售只作为「固定」下面的额外一行出现；官方「固定／取消固定」必须保留官方文案、相对顺序与钉住行为。不得隐藏 `buttonPin`，不得把它当成锁定行，也不得改它的标签。实现使用本功能自己的原生单行 `PixelWindow`，跟随官方右键窗口显示在整个官方菜单下方，宽度与官方按钮一致。不得扩展、移动、拆掉或销毁官方网格、官方按钮或其他 Mod 的已有按钮；官方窗口隐藏时本功能窗口同步关闭，一键上货关闭时不显示。


- 仅当「一键上货」开关开启，且右键目标是官方菜单会打开的物品、并且 `identifier` 非空时，在原版七行之后增加第八行。
- 该种类尚未锁定时，文案为「锁定出售」（英文 `Lock stocking`，其余 9 语按同样短动词语气补全）。已锁定时，同一位置改为「解锁出售」（英文 `Unlock stocking`）。
- 行的字体、字号、左右边距、背景与选中色与原版各行相同；打开菜单时与原版七行一起对齐宽度。不使用新贴图。
- 点击「锁定出售」后立刻把该 `identifier` 写入锁定名单并关闭菜单，无弹窗。再对该种类任一实例打开菜单，可见「解锁出售」；点击后从名单移除并关闭菜单。
- 「一键上货」关闭时：不增加这一行，原版七行菜单完全保持原样；即使存档里仍有锁定名单，也不排除任何商品，一键上货本身也不出现。重新打开「一键上货」后，已保存的名单继续生效。
- 不得改变或占用「固定」。展示-only 物品仍按官方不打开菜单。

### 一键上货排除

- 一键上货收集候选时，若某件的 `identifier` 在锁定名单中，则不把该件加入候选。若它是容器，仍继续检查其未上锁子物，以便未锁定种类仍能被上货。
- 已经在后柜台上的该种类不会因为刚才锁定而被自动撤下。之后再按一键上货时跳过该种类。
- 玩家仍可手动把锁定种类摆上柜台，并按原版出售卖出。利润行、布局、总价值上限与现有过滤规则不变。

### 种类口径

- 身份键就是官方 `GameItem.identifier`。没有更精确、且官方已用来区分「这一款」的键时，不另拼品质或灌装状态。
- 因此：同一瓶型的空瓶与灌满瓶（例如 `large_bottled_water`）会一起锁定；同一 identifier 下不同品质、议价或特征的实例也会一起锁定。这是用户所说「某一种 / 这款商品」的默认口径。

### 开关与启动语言

- 唯一门闩：`FeatureSettings.IsEnabled(ModFeature.OneClickStocking)`。缺键仍默认开启。关掉该项时，菜单不加行、上货不排除、上货按钮与自动摆放按既有规则消失。
- 「全部关闭」已经会关掉一键上货，无需新键。「恢复默认」会把一键上货带回默认开启；锁定名单仍留在当前存档的 `ModData` 里，不会被重置开关清掉。
- `OnEnable` 只用 `LocHelper.ResolveStartupLocale()`。菜单文案在玩家打开右键菜单时（游戏已运行）再按当时语言取值。



实现约束（2026-11-27 16:45 实机故障后锁定）：不得拆卸、替换或销毁官方 1×7 右键网格。16:40 构建曾因此导致右键后游戏卡住，回主菜单再读档后官方选项也不再出现。正确做法是把官方物品菜单网格扩展为 1×8，第 8 行按官方规则在隐藏时高度为 0。详见技术手册第 4 节。
## 验收标准

1. 一键上货开启时，右键一件有 identifier 的自有商品，原版菜单最下多出「锁定出售」，外观与原版行一致，且不是「固定」。
2. 锁定后，一键上货不再摆放该 identifier 的任何一件；已在柜台上的该种类保留；仍可手摆并原版出售。
3. 再右键该种类，菜单显示「解锁出售」；解锁后一键上货重新包含该种类。
4. 关掉一键上货：菜单恢复原版七行，不排除商品。再打开上货后，先前锁定仍然有效。
5. 存档、退出游戏再读同一档后，锁定仍在；新开一档名单为空。
6. 空瓶与灌满的同一瓶型一起锁定；不得误伤官方「固定」。
7. 不崩溃、不弹窗、不改现金、不改官方出售。利润、布局、上限不回归。
8. 本功能不另加开关；`FeatureCatalog.All` 因普通背包升级为 17 项；当前清单为 1.8.0 / 0.46D。
9. 官方扫描保持干净。

## 实现位置（已对账）

| 文件 | 职责 |
| --- | --- |
| `src/LockForSaleRules.cs` | 纯规则：种类键、锁定集合的增删与序列化、是否显示菜单行、上货是否排除 |
| `src/LockForSaleStore.cs` | 适配器：用官方 `SetModData` / `GetModData` 读写当前存档名单 |
| `src/LockForSaleMenu.cs` | Harmony 钩入 `ItemContextHandler`，注入/显隐第八行并处理点击 |
| `src/OneClickStockingAdapter.cs` | 收集候选时按名单排除（容器继续向子物递归） |
| `src/TradeTabletLocalization.cs` | 「锁定出售／解锁出售」11 语 |
| `src/NextOpeningVisitorsMod.cs` | 读档 / 开新档时刷新内存缓存 |
| `tests/LockForSaleRulesTests.cs` | 纯规则测试 |

功能开关文档与一键上货文档需注明本附加能力，但不增加新的开关条目。
