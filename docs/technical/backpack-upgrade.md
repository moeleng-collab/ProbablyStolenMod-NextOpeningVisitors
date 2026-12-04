# 普通背包尺寸与页数升级技术手册

状态：**源码已实现**。本版仅覆盖 9 种普通背包。金属锭负责三级尺寸，储藏区扩建套件负责页数；不为其他物品新增用途。自动化验证结果与游戏内未测边界统一见 `docs/validation/current.md`。

## 1. 已核对的原版事实

- `ContainerItemDirectory` 中 9 种普通背包均通过 `DirectoryUtils.CreateInventoryWindow` 创建单一 `GameGridInventory`，再调用 `ContainerHelper.InitBackpackItem`。
- `MaterialDirectory.MetalIngot` 通过 `CanIngotTarget` 和 `OnIngotTarget` 处理原版升级目标，目前包括自动售货机核心、动物笼、水箱和 RAS。
- `StorageExpansionHelper` 通过 `GetKitTabs` 限制套件目标，原版只支持 4 种储物区，最多 5 页；`Expand` 负责写页数标签、加页、增加价值和销毁套件。
- `StorageExpansionHelper.AddTabs` 从第一页读取宽高并复制 `mayInventoryAddItemFunc`；普通背包没有额外专用页回调，适合复用该机制。
- `SaveManager.DecodeNodesInternal` 在恢复 `itemState` 后、重新挂接子物品前调用 `StorageExpansionHelper.RestoreTabs`。
- `GameGridInventory.SetShape(width, height)` 可设置完整矩形并刷新库存；已有物品坐标不会因单纯扩大宽／高而失效。
- `StartingPerkContent.ConsumeUpgradeMaterial` 保留巧匠特性 20% 不消耗升级材料的原版行为。

证据位置：`.kimi-tmp/night-owl-reference/full/` 下的 `ContainerItemDirectory.cs`、`MaterialDirectory.cs`、`StorageExpansionHelper.cs`、`GameGridInventory.cs`、`SaveManager.cs`、`SaveItemNode.cs`、`DirectoryUtils.cs` 和 `StartingPerkContent.cs`。这些仅用于本地版本适配，不进入发布包。

## 2. 实现模块

| 拟定文件 | 职责 |
| --- | --- |
| `src/inventory/BackpackUpgradeRules.cs` | 9 个 ID、三级尺寸表、容量增量、尺寸等级、1–5 页和非法值钳制的纯规则 |
| `src/inventory/BackpackUpgradeAdapter.cs` | 获取主格及所有页、执行和恢复尺寸、刷新窗口、校验结构 |
| `src/inventory/BackpackUpgradePatches.cs` | 金属锭、扩建套件、读档恢复和提示的窄 Harmony 补丁 |
| `src/inventory/BackpackUpgradeLocalization.cs` | 11 种语言及英文回退 |
| `tests/BackpackUpgradeRulesTests.cs` | 全尺寸表、页数、容量顺序、排除、重复恢复和一键上货兼容测试 |

`FeatureSettings` 增加 `ModFeature.BackpackUpgrade` 和齿轮开关。开关控制两种新升级，以及背包提示上的尺寸／页数说明文字和升级控件；不控制读档恢复。齿轮开关本身始终可见，便于重新打开。

## 3. 规则数据

每种背包保存 4 档尺寸：原版、1 级、2 级、3 级。尺寸等级为 0–3，页数为 1–5。

```text
fanny_pack:               3x3,  6x6,  8x8, 10x10
satchel:                  6x3,  8x5,  8x8, 12x8
kids_backpack:            5x5,  7x7,  8x8, 11x9
kids_backpack_large:      5x6,  7x7,  9x8, 11x9
backpack_small:           6x6,  8x7,  9x8, 10x10
backpack_medium:          6x9,  7x9,  9x9, 11x10
backpack_medium_military: 6x9,  8x9,  8x10, 11x10
backpack_large:           8x9,  9x10, 10x11, 11x11
backpack_large_military:  7x11, 7x12, 8x12, 10x12
```

纯规则必须保证：

- 四档面积严格递增，宽和高均不下降。
- 每种背包三次面积增量均大于 0，且本背包三次增量不完全相同。
- 按原版面积排序后，每页累计新增量为 91、78、74、69、64、56、56、49、43。
- 页数初始为 1、最大为 5；总容量 = 当前等级单页面积 × 当前页数。
- 缺失尺寸标签按 0；小于 0 按 0；大于 3 按 3；损坏数据回退 0 并记录警告。
- 缺失页数标签按原版 1 页；额外页数限制在 0–4。

## 4. 存档模型

### 新标签

`NOI_BACKPACK_UPGRADE_LEVEL_INT`：当前背包实例的尺寸等级，合法值 0–3。

### 复用标签

- `STORAGE_EXPANSION_TABS_INT`：额外页数 0–4。
- `STORAGE_TAB_NAMES_STRING`：自定义页名。
- `CONTENT_TABS_STRING`：原版当前页选择记忆。

尺寸始终由 ID 和等级查表得到，不在读档时累加；页结构由原版本地恢复，保证重复恢复幂等。

### 读档顺序

1. 物品工厂创建原生背包和主格。
2. `SaveManager` 恢复尺寸等级、额外页数和页名标签。
3. 原生 `StorageExpansionHelper.RestoreTabs` 根据额外页数补建页签。
4. Mod 在同一恢复时点的后缀中遍历所有页，把等级对应矩形应用到每一页。
5. 原版随后重新挂接各页子物品。

## 5. 补丁策略

### 金属锭：尺寸

`MaterialDirectory.CanIngotTarget` 后缀仅在功能开启、目标属于 9 个 ID、来源和目标均为玩家拥有、等级小于 3 且主格可读取时追加 `true`。

`MaterialDirectory.OnIngotTarget` 前缀只处理上述支持目标：

1. 重新校验来源、目标、拥有关系、开关、等级和库存结构。
2. 读取当前等级并查下一档尺寸。
3. 遍历当前所有页，逐页执行 `SetShape(nextWidth, nextHeight)`，再刷新背包内容窗口。
4. 形状成功后写入新等级并增加材料价值。
5. 调用原版 `StartingPerkContent.ConsumeUpgradeMaterial` 和升级音效。
6. 返回 `false` 阻止原版继续处理该目标；功能关闭或非支持目标完全不拦截，交回原版处理。

任何校验或形状应用失败都在材料消耗前退出。

### 扩建套件：页数

- 对私有 `StorageExpansionHelper.GetKitTabs` 做窄后缀：仅当功能开启、目标属于 9 个普通背包且原返回值为 0 时返回 1，使原生每次增加 1 页；功能关闭时不改写原返回值。
- 对 `StorageExpansionHelper.CanExpand` 做后缀：功能关闭时，9 个目标强制返回 `false`；功能开启时保留原生拥有关系、结构和最多 5 页校验。
- `Expand` 继续使用原版实现，完成页数标签、加页、价值、套件销毁和音效，不重写消耗逻辑。
- 原版 4 种储物区的返回值和加页数量不变；其他物品不新增目标。

### 提示

- 功能开启时，`BackpackUpgradeUI` 通过 `OnCreateTooltipLate` 追加只读说明，顺序为：当前尺寸等级与单页尺寸、金属锭扩容说明「使用金属锭进行背包扩容」（英文 `Use Metal Ingots to expand backpack size`）、下一档尺寸和本次新增格数（或尺寸满级）、当前页数／5，以及扩建套件再加 1 页（或页数满级）。金属锭说明紧挨尺寸档位行，不替换任何现有行；扩建套件仍用自己的页数说明。
- 这些说明与升级控件受同一条纯规则 `ShouldShowUpgradeInfo` 约束：仅当 `ModFeature.BackpackUpgrade` 开启且物品属于 9 种普通背包时显示。
- 功能开启时拦截原版 `StorageExpansionHelper.CreateTooltip`，避免与上述说明重复。功能关闭时不追加这些说明，也不拦截原版提示，背包窗口恢复原版行为。
- 齿轮面板上的功能开关标签始终保留，关闭功能不会隐藏该开关。
- 提示为只读，不写标签、不改结构、不消耗材料。

## 6. 对现有功能的必要兼容修改

### 一键上货

当前 `OneClickStockingAdapter.IsMachineHost` 会把“非 `STORAGE` 且 `contentWindow.childElement` 为 `MachineryPanelRow`”的物品当成机器。普通背包加页后恰好变成这种窗口，因此必须调整：

1. `machinery`、标准机器、`MACHINE`、RAS 仍优先判机器。
2. 9 种受支持普通背包对 `MachineryPanelRow` 外观获得豁免。
3. 不得全局豁免所有 `CONTAINER_TAG`，避免真正机器重新被递归拆解。
4. 新增“加页背包可递归、真正机器仍排除”的规则测试。

### 高亮、估值和格子形状

- 一键上货和需求高亮通过 `GraphUtils.FindChildrenType<GameItem>` 遍历内容，需要实机确认新增页所有子物品都在遍历图中。
- 不改变背包自身在外部库存中的 `shape`，只改变各内容页的 `inventoryShape`。
- 新页沿用主格过滤和所有权规则；普通背包没有专用页回调，不需要引入逐 ID 页面工厂。

## 7. 失败与兼容边界

- 非目标 ID、第三方背包、非拥有目标、尺寸或页数满级、缺失主格或结构被其他 Mod 改造：不消耗对应材料。
- 恢复阶段遇到非法等级或页数时钳制；遇到未知窗口时保留工厂原生结构并记录警告。
- 禁用功能只停止新升级，并隐藏升级说明文字与升级控件；不删除标签、不缩小背包、不删除页、不移动物品。齿轮开关保持可见。
- 完全卸载 Mod 前需要备份；本方案不包含降级、拆页和越界物品迁移工具。

## 8. 测试分层

1. 纯规则：9×4 档尺寸、27 次升级的面积增量、宽高不降、累计增量顺序、1–5 页、总容量、非法标签和排除 ID。
2. 顺序测试：先页后尺寸与先尺寸后页的最终结果一致；重复恢复不重复加页或累计尺寸。
3. 现有规则回归：金属锭原版目标、套件原版 4 种储物区，以及加页背包的一键上货机器判定。
4. 构建与官方扫描：只证明编译和扫描结果，不当作实机正确性。
5. 游戏内：两种材料拖放、窗口与页签像素、已有物品位置、满级不消耗、装备和战斗背包行为。
6. 持久化：不同实例不同等级和页数，每页不同物品与页名，保存→完全退出→重启→读档→再次保存。
7. 兼容：一键上货、需求／盘查高亮、估值、巧匠特性及关闭开关后的恢复。

## 9. 发布前同步

确认方案并实施后，再决定是否升为 1.8.0；同步 `manifest.xml`、程序集版本、初始化日志、README、行为规格、当前验证记录、测试指南和中英工坊说明。方案阶段不改这些当前版本事实。
