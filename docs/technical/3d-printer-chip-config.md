# 3D打印机芯片配置技术手册

- 当前状态：**源码已实现（待退还钥匙写入店铺存档并在 Reload 后恢复；已清空待退还的旧档按「尚无成功退还标记」补发一次；配置列表标题为「3D打印机」）；1.8.2 正式包已拆除临时诊断日志；已构建、规则测试与官方扫描通过**
- 目标游戏：《Probably Stolen》`0.46D`
- 玩家行为合同：[3D打印机芯片配置](../features/3d-printer-chip-config.md)
- 版本纪律：未升版本、未生成发布包、未上传、未提交 Git。游戏运行中不要覆盖 Mods。不把官方反编译源码或官方扫描工具拷进模组仓库

## 1. 已核对的原版事实

证据来自本仓库 `analysis/v046d/Assembly-CSharp` 中的正式版反编译（只作对照，实现时不得把这些文件复制进模组目录）。

### 1.1 3D 打印机窗口与芯片槽

- 物品工厂：`FurnitureItemDirectory` 以 ID `printer` 登记 `MachinePrinter.Printer()`。显示名用 `item_3d_printer_name`。机器带 `PRINTER_TAG`、`STANDARD_MACHINE_TAG`、`CONTAINER_TAG`、`manufacture`。
- `CreateMachineInventoryWindow` 用 `MachineHelper.CreateMachineryWindow` 拼出面板，role 分别为电源、`module`、`input`、`chip`、`output` 以及便签。玩家看到的列名来自 `mech_printer_label_module` / `input` / `chip` / `output`。
- 芯片槽是 `GameSlotInventory`：`ContainerHelper.AllowOnlyTaggedItem(chipInv, "PRINTER_CHIP_TAG", ownedOnly: true)`，背景为 `Items/items_tool` / `printer_chip_pistol`。放入/取出播放 `module_insert` / `module_remove`。槽优先级为 3，输入格优先级为 2，因此原版把芯片拖到窗口时会优先进芯片槽。
- 输入格为 9×6，输出格为 9×5，均 `AllowOnlyOwnedItemsExcludeContainers`。模组格为异形 7 格网格，只接受已拥有且带 `MODULE_TYPE_UNIVERSAL` 或 `MODULE_TYPE_PRINTER` 的物品；放入/取出后走 `ModuleEffectHelper` 与 `ModuleHelper.ComputeModuleEffect` / `ApplyBasicModuleEffect`，并更新功耗。
- 电源由 `MachineHelper.SetupBatterySlot` 处理；`MachineryHelper.InitMachinery(machine, 8)`，进度机器由 `MachineProgressHelper.InitProgressTypeMachine(machine, 24)` 初始化，品质比标签 `MACHINE_QUALITY_RATIO_INT` 为 4。

实现含义：功能开启后若只是「去掉」芯片槽而不再提供更高优先级的芯片接收点，芯片可能落到输入格里被当成普通物品。必须拦截 `PRINTER_CHIP_TAG` 的投放，禁止把芯片当耗材放进输入格。

### 1.2 芯片如何映射到可生产物品

- 合法芯片带 `PRINTER_CHIP_TAG`。官方工厂在 `ModuleDirectory`（如 `PrinterChipPistol`、`CreateCncChip` 等）。
- 产出定义在芯片作为进度源物品的标签上，由 `MachineProgressHelper.InitProgressSourceItem(item, targetAmount, targetItemID, ..., targetItemCount, requiredMachineTag)` 写入：
  - `PROGRESS_ITEM_TAG`
  - `PROGRESS_ITEM_TARGET_TAG`：所需进度
  - `PROGRESS_ITEM_TARGET_ITEM_ID_TAG`：单一目标物品 ID
  - `PROGRESS_ITEM_TARGET_ITEM_COUNT_TAG`：基础件数
  - 可选 `PROGRESS_ITEM_REQUIRED_MACHINE_TAG`（再加 `AddRequiredMachineTag`）
- 耗材由 `SetSingleAdditionalRequiredItem` / `SetDualAdditionalRequiredItem` / `SetAdditionalRequiredItems` 写成 `PROGRESS_ITEM_USE_ADDITIONAL_ITEMS` 与 `REQUIRED_ITEM_ID_*` / `REQUIRED_ITEM_COUNT_*`。匹配时用提供物品的 `identifier` 计数。
- `GetFinishedItem(blueprintItem)` 按目标 ID 与件数调用 `DirectoryMaster.Item` 生成列表。附加特例在 `MachinePrinter.FinishPrinting`：
  - `PRINTER_MELEE_CHIP_TAG`：再按 `CountMeleeBatchModules`（统计 `PRINTER_MELEE_BATCH_MODULE_TAG`）追加同 ID 成品；
  - `PRINTER_GUN_PART_CHIP_TAG`：件数改由开工前 `CaptureIngotQuality` 按金属锭纯度写入的 `PRINTER_GUN_PART_COUNT_INT` 决定（无该标签时默认 3）。
- 近战芯片与框架芯片还会按耗材中金属锭纯度写入 `PRINTER_INGOT_QUALITY_BONUS_INT`，供 `HandlePrintedItemQuality` 使用。
- 已见表内官方芯片工厂未启用堆叠相关标签；是否存在可堆叠芯片，实现时复核。种类判重建议只用 `GameItem.identifier`。

不要在模组里手写一份官方芯片→成品总表。配置行必须从当前芯片实例（或按 ID `DirectoryMaster.Item` 得到的模板）读取上述标签。

### 1.3 开工、进行中与完成

`machine.onCycleEndSlotItemFunc`（定义于 `MachinePrinter.Printer`）每周期：

1. 将 `MACHINE_QUALITY_RATIO_INT` 重设为 4。
2. 若 `MachineHelper.CanPower`：
   - `STATE_READY` 且芯片槽非空，且 `HasRequiredAdditionalItems(chip, 输入格物品)`，且 `CanStart(chip, machine)`：则 `CaptureIngotQuality`，`ConsumeRequiredAdditionalItems`（销毁对应输入物品），`GeneralHelper.LockItem(chip)`，拉电，`StartProgressTypeMachine`，`LockModuleInv`，前进一步；若已完成则 `FinishPrinting`。
   - `STATE_WORKING`：继续拉电并推进进度，完成则 `FinishPrinting`。
3. `CanStart` 检查芯片要求的机器标签是否已出现在**机器本身**上（模组效果打到机器上之后，例如 `"Metal Printing Module"`、`"CNC Module"`），不是检查模组格里「看起来有没有零件」。
4. `FinishPrinting` 取成品、`GraphUtils.TryAcceptAll` 进输出格、处理品质、`FinishProgressTypeMachine`、`UnlockItem(chip)`、`UnlockModuleInv`，并把精灵改回 `printer_off`。芯片不被销毁。

功能开启且没有实体芯片槽时，周期逻辑必须改用「该机当前选中的已登记芯片」作为 `sourceItem` / blueprint，但仍应调用上述官方方法，以保留耗材、进度、品质和特例件数。若允许多机同时使用同一种已登记芯片，则不要对共用库里那一枚实体芯片调用 `LockItem`（否则会变成全店互斥）；应锁定该机的选择，禁止改选该机配方。

已有存档中的打印机带着已经建好的 `contentWindow`。只补丁 `Printer()` 工厂可能只影响新造机器。实现时必须验证读档后是重建工厂还是反序列化整窗；建议在打开窗口或读档后按 `MachineryPanel.role == "chip"` 查找面板（`MachineryPanel` 支持 `SetHidden` / `SetContent`），并安全改挂 `onCycleEndSlotItemFunc`，使新旧机器行为一致。

### 1.4 化学制剂成型机的配置列表

- 物品 ID `chem_finisher`，工厂 `MachineChemFinisher.ChemFinisher()`。窗口为模组、容器、输出、控制；控制列是 `MachineryStack.Vertical`：`MachineryButton(mech_chem_finisher_btn_configure)`、目标文本、状态文本、`MachineryButton(mech_chem_finisher_btn_output)`。
- 「配置」回调为 `ChemFinisherUIManager.Instance.OpenUI(machine)`。这是场景里的 `MonoBehaviour` 单例，使用 `UIPanel`、带 `ScrollRect` 的 `LayoutGroup`，以及预制件 `ChemFinishElementPrefab`。
- `OpenUI` 会清空子物体，再为静态表 `ChemFinisherRecipe.chemFinisherRecipes` **完整**实例化每一行：`displayTMP`、`volumeTMP`（`mech_chem_required_volume` + `requiredVolume/1000` 的 `F2`）、`dryTMP`（需要干燥时为 `mech_chem_no_wet`）。官方表在 `InitRecipes` 中写死 7 条（`dream_dust`、`nightmare_dust`、`caffeine_pill`、`zyanide_pill`、`birth_control_pill`、`fanta_pill`、`pink_alt_injector`），与解锁无关。
- `ChemFinishElement.OnButtonClick` **写死**调用 `ChemFinisherUIManager.Instance.OnChemRecipeSelected(identifier)`，后者把 `SELECTED_CHEM_ID_TAG` 写到 `currentItem`（打开 UI 时的那一台成型机）。「选择」不出货。
- 「输出」按钮在 `CanOutput` 通过后即时制造成品，不是进度机器。

实现含义：不能直接调用 `ChemFinisherUIManager.OpenUI` 来做打印机配置（会列出药剂配方并写成型机标签）。`ChemFinishElement` 的点击也不能原样复用，除非改线或加非常窄的条件补丁，且不得破坏成型机。本功能不要补丁化学制剂成型机的生产逻辑。

### 1.5 本模组现有交集

- 本模组**没有**补丁 `MachinePrinter`、`MachineChemFinisher` 或 `ChemFinisherUIManager`。
- 唯一相关补丁是 `AmmoChipFinishedItemPatch`：当 `ModFeature.AmmoManufacturing` 开启时，对 `MachineProgressHelper.GetFinishedItem` 做 Postfix，若 blueprint 是本模组弹药芯片，则把结果里的 `ammo_case` 填入对应弹药。新功能的完工路径只要仍把同一枚芯片（或相同 `identifier` 的模板）传给 `GetFinishedItem`，该补丁即可继续生效。
- 「弹药制造」关闭时，相关芯片定义会注销。共用解锁若仍保存这些 ID，规则层应视为不可用：不展示、不可选择、不可导致异常；重新开启后再显示。

## 2. 架构

保持本项目一贯的「纯规则 / 适配器」划分。职责分开，纯规则不依赖 Unity 或库存对象，已用单测覆盖。

### 2.1 纯规则

不引用 Unity 场景或具体库存对象，只处理已登记 ID 集合、投放/注销判定和开关迁移。建议覆盖：

- `IsChipItem`：是否带 `PRINTER_CHIP_TAG`（以及拥有权，由适配器先滤一层）。
- `ChipKey(item)`：`item.identifier`。空或非芯片不可登记。
- `CanRegister(featureEnabled, key, unlockedKeys)`：功能关闭、非芯片、重复种类 → 拒绝。
- `Register` / `Unregister`：把 key 加入或移出集合。配置界面不再提供注销；`Unregister` 仍保留给规则测试与内部调用。关闭功能时的退还走 `OnFeatureDisabled`，不经过配置窗。
- `VisibleRows(unlockedKeys, isChipDefinitionAvailable)`：过滤已注销或当前不可解析的 ID。
- `CanSelect(featureEnabled, machineBusy, key, unlockedKeys)`。
- `OnFeatureEnabledMigrate(slotChipsByPrinter, busyPrinters)`：不重复的加入集合，重复的记入「应退还」列表；忙碌机器推迟到作业结束。
- `OnFeatureDisabled(bankedKeys)`：返回应退还给玩家的种类列表；**不**清掉已保存的解锁 ID。
- `ShouldUseFeatureUi(featureEnabled)`：关闭时适配器不得改窗口、不得吞芯片。

规则不计算打印进度、品质或耗材数量，那些仍走官方 `MachineProgressHelper` / `FinishPrinting`。

### 2.2 适配

- 开关：`FeatureSettings.IsEnabled(ModFeature.PrinterChipConfig)`。关闭时不挂本功能 UI，不改周期逻辑。
- 窗口：功能开启时，原 `chip` 列改为官方成型机式控制面板：列名取 `mech_chem_finisher_label_control`（「控制面板」），内容是 `MachineryStack.Vertical`（官方 `MachineryButton`「配置」+ `MachineryText` 显示当前选中芯片名，再加两条可选的 `MachineryText` 显示该芯片的所需材料与所需模组）。材料/模组文案复用配置列表已有的 `TryDescribe` / `FormatMaterials` / `FormatModules`：从该芯片模板读取 `PROGRESS_ITEM_USE_ADDITIONAL_ITEMS`、`REQUIRED_ITEM_TYPE_COUNT_TAG`、`REQUIRED_ITEM_ID_*` / `REQUIRED_ITEM_COUNT_*`，以及 `MachineProgressHelper.GetRequiredMachineTags`，再用官方显示名（`GeneralHelper.GetDisplayNameFromID`、`MachineProgressHelper.GetMachineTagDisplayName`）和本功能本地化「所需物品：……」「需要模组：……」写出。官方芯片一枚对应一种目标物品，故控制列只展示该芯片一份说明。未选择时名称回到「尚未选择芯片」，材料/模组行 `SetText` 清空并停用，以免留下上一份选择。`MachineryPanelRow` 在单行布局里直接采用各 `MachineryPanel.widthPixels`；官方 `MachineryText` 默认 `enableWordWrapping = false`，`widthPixels` 取未换行的 `preferredWidth`，长句会把整列拉宽。因此在写入选中内容前，先用空状态（「尚未选择芯片」、隐藏材料/模组）量出并记住该列宽度，再 `SetMinWidth` 钉住；名称与材料/模组用隐藏的官方 `MachineryText` 按 `TextWidth` 在 `width - 2 * PANEL_PAD` 处插入换行（尽量在空格、逗号、冒号处断开），这样控件回报的宽度不会超过锁定值。功能关闭时 `SetMinWidth(0)` 并 `ResizePixels(0, 0)`，以恢复原芯片列的自然宽度。没有材料或模组标签的芯片只显示名称。不放「输出」或「批量产出」按钮，也不编造成型机试剂状态行。机器行仍会把该列拉到与输入/输出格同高，但这列里是真实控件而不是空芯片井。原版 `GameSlotInventory` 从 `MachineryIntake` 上卸下后挂到该栈末尾并 `Hide()`，不占可见空间，但仍在 `CollectStorage` 里，窗口投放和隐形代理芯片有效。若上一版本曾把「配置」放进标题栏，打开功能时会 `RemoveHeaderButton`。功能关闭时把芯片槽 `Show()` 并装回原 intake，恢复原列名与列宽，并再次清掉标题栏按钮。必须覆盖读档后的已有 `printer`。点配置列表的「选择」后调用 `RefreshPrinterStatus`，立即更新列上的显示名、材料与模组。克隆的配置窗标题改为官方 `item_printer_name`（「3D打印机」），在 `SetActive(true)` 之后写入，并禁用该标题上的 `TMPLocalizer` / `LocalizeStringEvent`，避免本地化刷新把标题刷回「化学制剂成型机」。只改克隆体，不调用 `OpenUI`，也不改真正的成型机窗口。退出到主菜单会销毁上一局的场景对象，但 Harmony 补丁和静态缓存还在：换行用的隐藏 `MachineryText` 探针、配置列表的 `OurElements` 实例 ID、以及控制列上的 `MachineryButton` / `MachineryText` 都会变成已销毁引用。若探针在 `RefreshPrinterStatus` / `WrapToWidth` 里抛错，「选择」会被吃掉，控制面板会停在锁定宽度时写下的「尚未选择芯片」。因此 `OnGameLoadedLate` / `OnNewGameStarted` 先调用 `ResetSessionCaches()`（递增会话号、丢掉探针、关闭配置窗），再 `ApplyAll` 与 `OnStoreLoaded`（重新 `Reload` 全店芯片登记表、附着已有打印机、按各机 `NOI_PRINTER_SELECTED_CHIP_ID` 刷新控制列）。`WrapProbe()` 若发现探针已销毁会新建；`ApplyFeatureUi` 在会话号不匹配或控件已销毁时重建控制列控件。Harmony 对 `ChemFinishElement.OnButtonClick` 的 Prefix 在新会话里仍有效，新行会重新写入 `OurElements`。

- 投放：接收已拥有的 `PRINTER_CHIP_TAG`；成功则从原库存移除并写入共用库；失败则留在原处。输入格不得收下芯片。隐藏列中的芯片槽仍参与窗口 `TryFindOneValidInventorySlot`（官方查找不跳过 `isHidden`），所以把芯片拖到打开的打印机窗口仍可登记。
- 配置列表：只列出已解锁且当前可解析的芯片，行内容从芯片标签读取（显示名、件数、耗材、所需模组）。「选择」把该机当前配方写到机器标签。列表里没有「收回」。
- 周期：用该机已选芯片模板替代 `chipInv.childItem` 调用官方开工/完成逻辑。进行中禁止改选该机配方。
- 与弹药芯片：完工仍经过 `GetFinishedItem`，以便现有 Postfix 生效。

### 2.3 UI 复用策略（已落地）

官方化学制剂成型机的配方列表是 UGUI 预制件（`ChemFinisherUIManager.UIPanel` / `LayoutGroup` / `ChemFinishElementPrefab`）。`OpenUI` 遍历静态表 `ChemFinisherRecipe.chemFinisherRecipes` 并生成行；向该表登记新配方后，官方列表会自动出现一行。创意工坊模组「淫魔行商」（ID `succubus_caravan`，Workshop `3847140233`）就是用这种方式加入「媚药含片」的：元数据里有 `EnsureRecipe` / `chemFinisherRecipes` / `ChemFinisherRecipe`，没有 `ChemFinisherUIManager`、`ChemFinishElement` 或 `displayTMP`。那是配方数据注册，不是改 3D 打印机窗口，也不能代替本功能把芯片列表填进成型机面板。

本模组的 `tests/ScanMod.cs` 在调用官方 `ModScanner.Scan` 时传入的允许引用包括 `UnityEngine.UI` 和 `Unity.TextMeshPro`。上一轮克隆官方面板被拒绝，硬性旗标是未列入允许名单的 `UnityEngine.AudioModule`（本模组里直接点了 `audioButton1.Play()`），另外还有对计算类型做 `Type.GetMethod` / `GetProperty` 的 `reflection-external` 能力项。不能据此说「官方扫描一律禁止改成型机行上的 TMP」。本轮改为：`Instantiate` 官方 `UIPanel`（不调用 `OpenUI`，以免改成型机 `currentItem`），用官方预制件生成行并直接写 `displayTMP` / `volumeTMP` / `dryTMP`，用 Harmony Prefix 截获本窗 `ChemFinishElement.OnButtonClick` 只做「选择」，不引用 `AudioModule`，也不对计算类型做反射。若官方管理器或预制件尚未就绪，再回退到 `WindowStyle.Machinery` 列表，再不行才用无「收回」的 `CustomUI`。列表只有「选择」。离开店铺或官方成型机打开 `OpenUI` 时关掉本窗。

不为此功能申请新美术。

## 3. 开关

| 项目 | 建议值 |
| --- | --- |
| option id | `feature.PrinterChipConfig`（即现有 `GlobalFeatureSettings.Key`：`"feature." + enum`） |
| 枚举 | `ModFeature.PrinterChipConfig = 20`，追加在枚举末尾，不得改已有整型值（状态序列化按编号存储） |
| 分组 | 现有 `ui.groupItems`（物品与制造），与弹药制造、背包升级、滴管同组 |
| 默认 | `Define(..., defaultValue: true)` |
| 中文 / 英文 | 3D打印机芯片配置 / 3D Printer Chip Config |
| 查询 | `FeatureSettings.IsEnabled` |

关闭后：本功能 UI 与登记/替换槽逻辑不得出现，原版芯片槽与 `onCycleEndSlotItemFunc` 行为恢复。齿轮开关始终登记、始终可见。缺键视为开启，与现有功能一致。实现时在 `FeatureSettingsLocalization`（及如需的独立本地化类）补 11 语标签；中英文以行为合同为准。

`FeatureSettingsState` 的 schema 仍为「只记录关闭项」。新功能默认开，旧配置文件不出现编号 20 即保持开启。

## 4. 存档模型

解锁集合是**当前店铺存档**数据，不是齿轮全局配置。官方 `ModHelper.SetModData(modId, key, value)` / `GetModData` 写入 `PlayerStore.Instance.ModData()`，键格式为 `modId + ":" + key`，只在有进行中的店铺时可用。建议：

- `modId`：`FeatureSettings.ModId`（`nextopeningvisitors`）
- `key`：`printer_chip_config.v1`
- 内容：schema 版本 + 已解锁芯片 ID 有序列表（去重、稳定排序）。不要保存一份手写配方表。

机器当前选择建议写在该 `printer` 物品上的模组自有标签（命名风格对齐现有 `NOI_BACKPACK_UPGRADE_LEVEL_INT` / `NEXTOPENING_DROPPER_AMOUNT_UL`），例如 `NOI_PRINTER_SELECTED_CHIP_ID`，与成型机的 `SELECTED_CHEM_ID_TAG` 一样随机器存盘。不要把「当前选择」做成全店唯一值，除非用户确认要那样做。

库中芯片：建议同时保存「已收纳的种类/数量」，关闭功能时按此退还。优先按 ID `DirectoryMaster.Item(id)` 生成标准芯片（官方芯片未见需要保留的实例进度）。若实现时发现芯片可能带标签器文字等实例数据，再改为隐藏库存保存原物品；该点列为实现复核项。

读档：在 `PlayerStore` 可用后加载 `printer_chip_config.v1`；损坏或缺键视为尚未解锁任何芯片，不得让读档失败。从主菜单再次进入存档时也要重新加载该表并重绑打印机界面，不能沿用上一局已销毁的窗口或文本控件。没有进行中的店铺时不要调用 `SetModData`（官方会警告「only available while a run is loaded」）。

## 5. 开关切换与旧档迁移

建议默认（详见行为合同「待确认」）：

- 开启 / 读入旧档：遍历店内 `PRINTER_TAG` 机器的芯片槽。`STATE_WORKING`（或芯片已锁定）的机器推迟迁移，作业结束再处理。其余按 ID 登记，重复实例退还到玩家可拿到的位置（背包，或该机输出格 / 芯片槽），不销毁。
- 关闭：立刻拆掉本功能 UI、恢复芯片槽与原版周期（含原列宽）。按已保存解锁 ID 生成标准芯片（`DirectoryMaster.Item(id)`，默认已拥有）并退还：先 `EmporiumEntry.Instance.invElement`，再 `backInvinvElement`，绝不放入原版芯片槽。官方 `GraphUtils.TryAcceptAll` 的返回值是未放入的剩余件数，**0 表示已全部放入**；先前误把 `> 0` 当成成功，会在真正放进背包后把物品 `Destroy()`，或在背包已满时清掉待退还钥匙。现在只有 leftover 为 0 才清待退还；失败、Emporium 未就绪或 `DirectoryMaster.Item` 返回空/抛错时，毁掉这次未能放入的新实例并保留钥匙。待退还钥匙和「本次关闭是否已成功退还」标记与解锁列表一起写在店铺 `printer_chip_config.v1`（schema 2：`2|unlocked|pending|0/1`；仍能读 schema 1）。`Persist()` 在没有 `PlayerStore` 时不得丢掉内存中的待退还（记下 dirty），`Reload()` 先读店铺数据再把 dirty 中属于本店已解锁的钥匙合并回去并写回存档；没有店铺时也不清空内存列表。进店后若功能已关且店铺就绪（`EmporiumEntry` 与储藏区/后仓至少其一可用）才 `Flush`；设置界面里 Emporium 为空时跳过，避免注定失败的创建。不要在 pending 为空时把 `UnlockedKeys` 再全部入队。若功能已关、pending 为空、解锁非空且没有成功退还标记（含本轮日志里已丢失 pending 的旧档），则按解锁列表恢复一次待退还；成功 flush 后写上标记，之后再读档不会重复发放。再开启时清掉标记和未完成的待退还，不把已退还的世界芯片再吞回去。该排查用的临时诊断日志 `printer-chip-refund-debug.log` 仅用于 1.8.2 之前的本地调试，1.8.2 正式包已删除写入代码和该类，退还逻辑不变，也不为它增加齿轮开关。退还时若 `unitCount <= 0`，按 1 件调用 `TryAcceptAll`，以免 leftover 0 被误判为已放入。保留解锁数据。若退还时某 ID 已不可解析（例如弹药制造已关），先保留数据，待定义恢复后再允许退还或展示。
- 不得静默删除玩家物品。

## 6. 测试与验收

纯规则单测（不启动游戏）应至少覆盖：默认开启、关闭后 `CanRegister` / `ShouldUseFeatureUi` 为假、首次登记成功、重复 ID 拒绝、非芯片拒绝、内部 `Unregister` 与「作业占用中不可注销」（配置窗已不再暴露收回，但规则仍保留）、开启时槽内迁移（忙碌延迟、重复退还）、关闭时退还但不清空保存的 ID、再开启不二次消耗、过滤不可解析的弹药芯片 ID、待退还钥匙在 Reload/解析后仍在、店铺就绪后才 flush、成功退还并带 settled 标记的读档不再重复发放、无标记的已清空 pending 旧档只恢复一次。界面本地化不再把「收回」当作玩家可见操作来断言。

适配与游戏内验收见行为合同清单。实现后补编译、现有测试、官方扫描；再请用户在游戏里看列表观感与开关切换。

## 7. 非目标

- 不升版本、不打包、不上传、不提交 Git（本轮）。
- 不改打印公式、耗材、模组效果、品质、进度速度或电源规则。
- 不改化学制剂成型机、瓶体打印机、模组制造机。
- 不把反编译源码或官方扫描工具纳入模组仓库。
- 不升版本、不打包、不上传、不提交 Git。
- 不预先向设计师索取新图。

## 8. 已确认默认

用户已确认「按建议默认实现」。技术侧按以下默认落地：

1. 配置界面不提供收回；关闭本功能时退还已登记芯片，保留解锁数据。
2. 窗口内登记/配置区接收芯片（隐藏后的芯片槽仍参与窗口投放），并拦截输入格中的芯片。
3. 空闲槽立即迁移，作业中延迟，重复退还。
4. 关闭时退还实体芯片、保留解锁数据；再开启不二次吞回。
5. 以 `identifier` 判重。
6. 「选择」只设定该机配方，自动开工条件保持原版；列表共用、选择分机。
7. `ModHelper.SetModData` 存到当前店铺；选择存在机器标签。
8. 空列表 + 提示。
9. 失败拒绝且不吞物品；建议允许多机同时选用同一已登记种类（相对原版的放宽，需用户确认）。
