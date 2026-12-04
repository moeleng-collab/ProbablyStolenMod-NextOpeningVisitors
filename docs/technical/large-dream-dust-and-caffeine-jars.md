# 大罐梦尘与咖啡因含片 — 技术说明

- 当前状态：**源码已实现，尚未游戏内试玩验收**。下文已按落地实现核对；`Mods` 覆盖安装与游戏内试玩仍待玩家退出后再做。
- 目标游戏：《Probably Stolen》正式版 `0.46D`（Unity 2021.3.45f2 Mono，官方 `IMod` + Harmony）
- 相关文档：[功能设计](../features/large-dream-dust-and-caffeine-jars.md)、[功能开关](../features/feature-settings.md)
- 玩家需求（t191u）：新增大罐梦尘和大罐咖啡因含片；一罐等于 20 片散装；成型机「批量产出」生产一罐；试剂与价格为散片 20 倍；双击拆成 20 片且不可再合成；不需要容器界面。

## 已核对的原版事实

依据本机 `analysis/v046d/Assembly-CSharp` 与游戏目录中 `Probably Stolen_Data/Managed/Assembly-CSharp.dll`（约 4 820 224 字节）。下列为已核对内容，不是推测。

### 成型机单次「输出」

`MachineChemFinisher.CreateMachineInventoryWindow` 控制列为官方 `MachineryStack.Vertical`：配置按钮（`mech_chem_finisher_btn_configure`，打开 `ChemFinisherUIManager.OpenUI`）、配方名、状态文本、以及「输出」按钮（`mech_chem_finisher_btn_output`）。列名分别为化学模组 / 容器 / 输出 / 控制面板。容器是单格 `GameSlotInventory`，只接受已拥有且带 `LIQUID_CONTAINER_TAG` 的物品；输出是 6×4 `GameGridInventory`。

「输出」回调（`item4.SetCallback`）在 `CanOutput` 为真时：

1. 读机器标签 `SELECTED_CHEM_ID_TAG`，用 `ChemFinisherRecipe.GetRecipeById` 取配方；
2. `DirectoryMaster.Item(配方 identifier)` 生成**一个**物品；
3. `ChemicalHelper.RemoveAllLiquid` 后，`TransferLiquidToChem(容器内物品, 新产品, recipe.requiredVolume)` 抽走正好一份体积；
4. `IntroduceImpurity` 按模组数量把一部分体积换成 `physical_contaminant`（0/1/2/3 个升级分别为 12% / 6% / 3% / 1%，更多为 0%）；
5. `GraphUtils.TryAcceptAll(outputGrid, 新产品)` 放入输出格；
6. `ChemicalProductHelper.GradeProduct` 与成就检查。

原版回调**没有**检查 `TryAcceptAll` 的剩余件数。本功能批量路径建议更保守：先确认能完整放入再扣试剂。

`CanOutput` 要求：容器非空、已选配方、容器不是空液体、`WaterHelper.GetTotalVolume(container) >= requiredVolume`，若 `isRequireDry` 则 `!WaterHelper.IsWet`。状态「试剂不足」对应 `mech_chem_finisher_status_not_enough_reagent`。

### 「批量产出」与原版程序集的差异

在已核对的 `0.46D` 源码和 DLL 中，与成型机按钮相关的本地化键只有 `mech_chem_finisher_btn_configure` 和 `mech_chem_finisher_btn_output`。DLL 中没有 `mech_chem_finisher_btn_batch`、`BatchOutput` 或「批量产出」字符串。也就是说，**当前这份正式版反编译里，批量并不是「一次做 20 个散片」的隐藏逻辑，而是根本没有这条按钮。**

玩家截图的控制列在「输出」下有「批量产出」。实现前必须在当时运行的游戏里再确认：可能是后续补丁、分析稿落后，或其他模组加的。规划适配顺序：

1. 若现场已有该按钮，则只给梦尘 / 咖啡因含片换上本功能回调，其他配方不改。
2. 若没有，则仅在功能开启时，向官方控制栈「输出」下方追加一枚 `MachineryButton`（文案中文「批量产出」、英文 `Batch Produce`），关闭功能时移除并恢复原栈。
3. 不要调用官方 `OpenUI` 去改配置列表，也不要改真正的容器列。

### 配方、物品 ID 与价格

`ChemFinisherRecipe.InitRecipes` 中与本功能有关的两项：

| identifier | 显示名键 | requiredVolume（µL） | 界面（/1000，两位小数） | isRequireDry | 有效成分 |
| --- | --- | --- | --- | --- | --- |
| `dream_dust` | `item_dream_dust_name` | 2000 | 2.00 | 是 | `dream_cap_extract` |
| `caffeine_pill` | `item_caffeine_pill_name` | 5000 | 5.00 | 是 | `caffeine` |

其余配方（`nightmare_dust`、`zyanide_pill`、`birth_control_pill`、`fanta_pill`、`pink_alt_injector`）不在本功能范围内。

`MedsItemDirectory.InitDirectory`：

- `Add("dream_dust", () => DreamDust())`：精灵 `Items/items_medical` / `dream_dust`，`unitValue = 18`，类型 MEDICAL + NARCOTIC + SUBSTANCE，违禁等级 2，`ConsumableHelper.InitNarcotic`，`ChemicalHelper.InitChemItem`，街头成分 `SetCompositionStreetStandard(..., "dream_dust")`。
- `Add("caffeine_pill", () => CaffeinePill())`：精灵路径为 **`cafeine_pill`**（官方拼写少一个 f，只影响贴图名），物品和配方 ID 仍是 **`caffeine_pill`**。`unitValue = 10`，类型 MEDICAL + HOUSEHOLD_GOOD，制造商 `spacer`，同样是化学制品，街头成分按 `caffeine_pill` 配方。没有 `item_cafeine_pill_name` 键，显示名是 `item_caffeine_pill_name`。

官方「输出」用 `DirectoryMaster.Item(配方 identifier)`，因此散片物品 ID 就是配方 ID：`dream_dust` 与 `caffeine_pill`。不要把大罐或散片登记成 `cafeine_pill`。

DLL 中不存在 `dream_dust_jar`、`caffeine_pill_jar`，这两项 ID 可安全使用。不要占用 `dream_dust`、`nightmare_dust`、`caffeine_pill`、`cafeine_pill`、`pill_bottle`、`jar_*` 等官方或未使用官方 ID。

### 体积单位与 20 倍是否装得下

`WaterHelper.GetTotalVolume` / `GetCurrentCapacityUL` / 容量标签 `LIQUID_CONTAINER_CAPACITY` 的单位是微升。`GetTotalCapacityML` 为该值除以 1000。`InitLiquidContainerItem(..., capacityInMl, ...)` 按毫升登记容量。官方单次配方抽 2 mL（梦尘）或 5 mL（咖啡因含片）。20 倍分别是 **40 mL** 和 **100 mL**。官方有 50 mL、100 mL 量筒，以及 750 mL～6 L 等水瓶/滤壶，因此 20 倍体积在原版容器里是可完成的；咖啡因大罐刚好需要一只装满的 100 mL 量筒。

### 原版双击

`ItemMouseDoubleClickHandler.DoubleClickAction` 最终走到 `ClickAction`：若物品有 `contentWindow` 则开关容器窗，否则打开 `examineWindow`；若 `MayActivateSlotItem` / `CanActivateSlotItem` 则 `ActivateSlotItem`。原版没有「双击拆出 20 份」的通用逻辑。散装梦尘带 `InitNarcotic`，双击可能触发使用。大罐**不得**走这条消耗路径，必须在双击处理里抢先拆分（规划：Harmony Prefix 到 `DoubleClickAction` 或与滴管功能类似的激活入口）。原版也有「单击交互」选项，会把单击当成打开/激活；拆分仍应以双击为准。

「不需要容器界面」在实现上就是：大罐不设 `contentWindow`、不是网格容器，成型机「容器」列继续只放试剂瓶。不要给大罐做可打开的内部库存。隐藏的化学成分标签（为保留纯度）不算容器界面。

## 规则（已实现）

纯规则（已实现为 `src/jars/LargeChemJarRules.cs`，可单测，不引用 Unity）：

- `BatchMultiplier = 20`。
- 仅当选中 ID 为 `dream_dust` 或 `caffeine_pill` 时允许批量。
- 批量所需体积 = `requiredVolume * 20`；批量单价 = `unitValue * 20`（18→360，10→200）。
- `CanBatchOutput`：功能开启、配方受支持、容器体积足够、干燥条件与原版 `CanOutput` 相同、输出侧能完整接受一个 2×2 物品。失败不修改状态。
- 拆分：一罐对应 20 个散片 ID；目标库存在拿掉罐子后要能放下全部 20 个 1×1。否则整罐保留。
- 没有再合成 API。开关关闭时，规则层拒绝批量与拆分。

## 适配（已实现）

实现目录 `src/jars/`：

| 文件 | 职责 |
| --- | --- |
| `LargeChemJarRules.cs` | 倍率、配方白名单、体积/价格、拆分空间判定 |
| `LargeChemJarAdapter.cs` | 物品登记、成型机按钮钩子、双击拆分、开关启停 |
| `LargeChemJarLocalization.cs` | 大罐名称、开关标签、「批量产出」中英文本 |
| `tests/LargeChemJarRulesTests.cs` | 纯规则 |

开关接入现有官方 `ModConfig` / `FeatureSettings`：枚举追加 `LargeChemJars = 23`（在 `PitcherFilterSwap = 22` 之后，未改已有编号），列入 `FeatureCatalog.All`，分组 `ui.groupItems`（「物品与制造」/ `Items and manufacturing`）。齿轮标签按现有 11 语模式填写；物品名与「批量产出」按钮为中英。默认开启；配置键为 `feature.LargeChemJars`；`Define(..., defaultValue: true)`。在 `OnModConfigApplied` / `ApplyAll` 里按开关登记或注销物品，并可在载入存档前生效（与弹药制造、精准吸附相同）。

### 物品登记

功能开启时，用官方 `ItemDirectory.CreateEmptyItem(id).SetSpriteAndShapeFromMod(modId, spriteKey)` 登记两种大罐，贴图来自模组 `Textures/Items/{id}.png`，**不要** `Texture2D.LoadImage`（官方扫描会拒绝）。设计师已验证 32×32 在 `LoadImage` 翻转前后四个中心采样点不透明，应按实心 2×2 占格；若需锁定，再用 `GridShapeBuilder` 设 2×2 实心。不要打包原版 `dream_dust` / `cafeine_pill` 精灵。

大罐实现为普通物品：无 `contentWindow`，`unitValue` 为 20 倍，显示名用本功能中英文本。梦尘罐建议复制散片违禁等级 2，但不要 `InitNarcotic` / 可激活消耗。咖啡因罐不要做成可直接服用的药品。可用隐藏标签保存本次批量的化学成分，供拆分写回官方散片；这不是玩家可打开的容器。

关闭功能时注销这两项定义。已在存档中的大罐会暂时失去定义，再打开后恢复；不自动删除、不迁移成散片。这与现有「弹药制造」开关的说明一致。

### 批量钩子

在机器窗口创建之后（`MachineChemFinisher.ChemFinisher` 返回后，或控制栈 `Validate` 前后）绑定按钮：

- 点击时读 `SELECTED_CHEM_ID_TAG`。非两种目标配方：若按钮是本功能添加的则忽略；若是现场已有的原版/其他按钮则放行原逻辑。
- 目标配方：用 20 倍体积做与官方「输出」相同的资格检查和液体转移；生成 `dream_dust_jar` 或 `caffeine_pill_jar`（已拥有）；把 20 倍成分、杂质比例和评级写入罐子；`TryAcceptAll` 到输出格，仅当 leftover 为 0 视为成功。失败则不扣试剂（若已抽液必须回滚或先检查空间）。
- 单次「输出」回调保持官方代码路径，不要改成出罐子。

扫描安全：Harmony 目标使用字面 `typeof(MachineChemFinisher)` / `typeof(ItemMouseDoubleClickHandler)` 和 `AccessTools`；不要补丁 ModLoader、扫描器或信任链。失败时记录可行动的警告并回退为原版「输出」 only。

### 双击拆分

已实现 Prefix：功能开启、点中的是两种大罐之一。创建 20 个官方 `DirectoryMaster.Item(散片ID)`，写入保存的成分 / 评级，从原库存移除并销毁大罐，再把 20 个散片放入同一库存。任一步失败则保持原罐、销毁未放好的新散片（与本模组其他「先放再清、失败保留」的退还策略一致）。拆出的散片之后完全是原版物品。不要提供再合成。

### 存档与禁用

大罐本身是普通已登记物品，随店铺物品一起保存，不另做全局 ModData 清单。隐藏成分若用物品标签，须选用不易与官方标签冲突的前缀（例如 `NOI_LARGE_JAR_*`），并在缺标签的旧罐子（未来版本）上安全回退为街头标准散片，且不得让读档失败。功能开关是全局 `ModConfig`，不是按存档保存。关掉整个模组时卸掉钩子和按钮，并注销物品定义。

## 本地化与资源

至少中英：

- 开关名：大罐梦尘与咖啡因含片 / Large Jars of Dream Dust and Caffeine Tablets
- 物品名：大罐梦尘、大罐咖啡因含片 / Large Jar of Dream Dust、Large Jar of Caffeine Tablets
- 按钮：批量产出 / Batch Produce（若能解析到官方键则优先用官方键）

散片名称继续用官方 `LocHelper.GetLocalizedItem`。不要为这支功能新写 9 种语言，除非另有要求。

已交付贴图（与设计师包哈希一致，实现时再拷入 `Textures/Items/`，本设计阶段不随文档发版）：

| 路径 | SHA-256 |
| --- | --- |
| `dream_dust_jar.png` | `ffef7e643fa3fd1ddd42321fc34a748db8d64e27070bcb71785d608bc6a4a8d3` |
| `caffeine_pill_jar.png` | `c879f30d60bf75bcc19a6a9700f27dae165232b07ed202fa50ebac7ec7e9f6d5` |

来源：`/workspace/jingying-youfang-large-jars-ui/pack/Textures/Items/`（及同内容的 `png/` 与 zip）。

## 与其他功能的关系

不要改 3D 打印机芯片配置的控制列（该功能有意不放「输出／批量产出」）。滴管计量已占用部分双击 /「使用」入口，钩子必须按物品 ID 收窄，只处理两种大罐。精准吸附等其他新需求不在本文范围。

## 建议测试（实现时）

纯规则：倍率、白名单、体积与价格、失败不扣料、拆分 20 片、空间不足不拆、无再合成、开关关闭拒绝。编译与官方 `run_scan.py`：Refused 为 False 且 HardFlags 为 0 才可考虑安装。游戏内再验：按钮位置与中文文案、40 mL / 100 mL 试剂、输出格满、双击拆分、关开关后原版成型机与存档中已有大罐的定义恢复。

## 与熟练度「量产」的兼容

工坊模组「熟练度系统 / Proficiency System」（`prof.system`，目录 `steamapps/workshop/content/4348910/3828910575`）的化学专精「量产」会在官方 `ChemicalProductHelper.GradeProduct` 后给同一产物 `SetUnitCount+1`，并尽量保持这次评级的品质标签。原版散片工厂在 `InitChemicalProduct`（内部会立刻 `GradeProduct`）之前先调用 `ChemFinisherRecipe.SetCompositionStreetStandard`，第一次评级是「街头标准」。空罐第一次评级会变成「淀粉级」，额外那一份也会带着这个标签。因此大罐创建时用官方配方 ID（`dream_dust` / `caffeine_pill`，不是罐 ID）先写入街头标准成分，再初始化化学产物；批量灌装与最终评级仍只作用于本功能生产的那一罐。不改动该第三方模组。
