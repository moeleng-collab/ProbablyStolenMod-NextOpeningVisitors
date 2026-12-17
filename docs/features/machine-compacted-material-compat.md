# 机器兼容废料打包材料

- 当前状态：**仅设计文档**（2026-12-15）。**尚未实现**；等用户确认设计后再开发。
- 目标游戏：《Probably Stolen》（当前本地 Assembly-CSharp.dll 与 0.46D 同代 API；含 MaterialCompactorHelper 废料客打包）
- 拟议开关：ModFeature.CompactedMaterialMachineCompat（齿轮「物品与制造」，默认开启；配置键拟议 feature.CompactedMaterialMachineCompat）
- 非目标：不升版本、不打包、不上传；不改 Module Crafter；不改已破解空白钥匙卡开箱代码。

## 动机

游戏更新了废料客打包：可用对应工具把散料压／绕／整理成「物品包」，每包最多 20。原版从包里取用时，常见操作是双击／激活包一次拆出 1 个散料，再放进机器。玩家希望：制造类机器直接接受这些包，开机制造时按配方需要的数量从包内扣次，而不必先拆成散料。

用户示例：20 个 3D 打印耗材打成一包 → 整包放入 3D 打印机 → 打印时直接从包内扣除所需耗材数量。

用户补充（t350u）：范围覆盖 MaterialCompactorHelper 的全部六种打包材料（含垃圾、金属螺丝），不限于最初提到的四种。

## 原版调查结论（已核对当前 DLL 反编译）

证据目录：analysis/material-compactor-live/（MaterialCompactorHelper、MachineProgressHelper、MachineFurnace、MachinePrinter、MaterialDirectory、ConstructionItemDirectory、ContainerHelper 等）。

### 六种打包对应关系（必须全覆盖）

| 散料 id | 中文（用户／本地化） | 打包 id | 工具 id | 单件价值常量 |
| --- | --- | --- | --- | --- |
| scrap_metal | 废金属 | compacted_scrap_metal | scrap_compactor | 10 |
| junk | 垃圾 | compacted_junk | scrap_compactor | 3 |
| common_electronic | 普通电子元件 | common_electronic_tray | parts_organizer | 33 |
| nuts_metal | 金属螺丝 | screw_box | parts_organizer | 14 |
| wire | 线缆 | wire_spool | wire_spooler | 16 |
| printer_plastic | 3D 打印耗材 | filament_spool | wire_spooler | 12 |

- 表数据来自 MaterialCompactorHelper.KINDS（6 项）与公开常量；MAX_STACK = 20。
- 打包物品标签：COMPACTED_MATERIAL_TAG；数量标签：COMPACTED_MATERIAL_COUNT_INT（GetCount 钳制在 1–20）。
- 打包物品 SetGameItemType("MATERIAL")，不打 CONTAINER_TAG；散料／包登记在 MaterialDirectory（螺丝散料 nuts_metal 在 ConstructionItemDirectory，screw_box 在 MaterialDirectory）。
- 线轴贴图名常量有原版拼写 fillament_spool（多一个 l），物品 id 仍是 filament_spool。

### 原版如何存数量／拆包／空包

| 行为 | 原版 API／规则 |
| --- | --- |
| 读数量 | MaterialCompactorHelper.GetCount |
| 写数量 | 私有 SetCount → Validate |
| 双击／激活拆 1 个 | CreateCompacted 设置 onActivateSlotItemFunc → TakeOneOut：生成 1 个散料（分摊 unitValue），成功入包后 RemoveUnit |
| 扣 1 单位 | ConsumeUnit / RemoveUnit：若当时数量 ≤1 则 Destroy 整包；否则 unitValue 减去份额并 SetCount(count-1) |
| 散料或包统一消耗 | ConsumeInput：是包则 ConsumeUnit，否则 Destroy |
| 列表计量 | UnitsOf / IsMaterialOrPacked / CountUnits / PickUnits(..., fromEnd: true) |

### 原版机器是否已兼容（重要）

已经兼容的路径（本功能实现时优先复用，禁止重复扣料）：

1. 熔炉 MachineFurnace
   - 投入口 mayInventoryAddItemFunc 用 MaterialCompactorHelper.MaterialIdOf(item)，因此 compacted_scrap_metal / compacted_junk 可直接放入（在 junk 模组条件满足时 junk 包也可）。
   - 冶炼循环用 IsMaterialOrPacked + CountUnits + PickUnits + ConsumeInput，按单位扣包，不整包毁掉（除非扣到最后 1）。
2. 3D 打印机芯片制造（MachinePrinter + MachineProgressHelper）
   - 投入口：ContainerHelper.AllowOnlyOwnedItemsExcludeContainers——打包材料无 CONTAINER_TAG，按标签不应被拒收（若玩家仍无法放入，优先查格位形状／其它模组过滤，而不是假定原版按 id 拒包）。
   - HasRequiredAdditionalItems：对包会把 GetCount 加到对应散料 id 计数。
   - GetItemsToConsume / ConsumeRequiredAdditionalItems：对包走 UnitsOf + ConsumeUnit（若需求 id 不是包自身 id）。
   - 因此：在原版逻辑下，打印机配方所需的上述六种散料，理论上已可按单位从包中扣除（前提是包已成功进入投入格）。

未走上述 API、或只认散料 id 的路径（缺口／需设计覆盖）：

1. 任何仍用 identifier.Equals("scrap_metal") 等硬等散料 id 的机器投入过滤（熔炉已改为 MaterialIdOf；其它制造机需实现前再扫一遍并列入补丁表）。
2. 拖到目标上的升级／修理（冰箱扩容、RAS、弹药压机升级等）：散料通过 mayThisTargetItemFunc；打包件仅当 IsUsableOnTargets(kind)（即散料存在可拖放目标）时，由 UseUnitOn 临时生成 1 个散料份额再 Target，成功则 RemoveUnit。废金属／垃圾／普通电子元件通常有目标；线缆／打印耗材／螺丝主要是 SetupAddByHand，去掉手填逻辑后可能没有升级类目标——本功能默认不把「拖包升级」扩成新玩法，除非验收时发现玩家刚需。
3. StartingPerkContent.ConsumeUpgradeMaterial 对传入物品直接 Destroy()；若有代码把整包当作升级材料传入且未先 UseUnitOn，会误吞整包。实现时要对这类调用点做审计；优先让其走 ConsumeInput／ConsumeUnit。

### 制造消耗范围（拟议）

纳入：

- 3D 打印机投入 + 芯片附加材料（printer_plastic／scrap_metal／common_electronic 等；原版 Progress 路径已按单位认包）
- 熔炉投入（scrap_metal、junk；矿／助熔剂不在 KINDS 内，不扩包）
- 其它经审计、确实消耗上述六种散料的制造／加工机（实现前用 DLL 再扫 Equals／消耗点，写入技术手册补丁表）

默认不纳入（非目标，除非用户追加）：

- 纯拖放升级／修理（已有 UseUnitOn 的保持原版；不强制让无目标的材料包获得新升级目标）
- glass_cullet 等可打印但不可废料打包的材料
- Module Crafter

## 行为规格（拟议，待你确认）

### 开关

- 官方模组管理齿轮 →「物品与制造」→ 新开关（文案拟议：「机器接受废料打包材料」）。
- 默认开启。
- 关闭时：不改变／不拦截原版投入过滤与扣料；已放进机器的包仍按原版 Progress／熔炉逻辑处理（二者本就认包）。关闭后本模组不得再放宽任何额外过滤，也不得替换原版消耗。

### 玩家可见行为

1. 对上述六种包：凡原版制造机投入口本来接受对应散料的，在本功能开启时应同样接受对应包（若原版已接受则保持；若发现硬等 id 拒包则放宽为 IsMaterialOrPacked／MaterialIdOf 等价）。
2. 开始制造／每轮消耗时：只扣除配方所需单位数；从包中扣次，不先强制拆成散料物品。
3. 散料与包同时存在时的扣料顺序：跟随原版 GetItemsToConsume／PickUnits 的 fromEnd: true（从投入列表末尾优先）。同一包可在列表中按单位被点名多次；每次 ConsumeUnit／ConsumeInput。禁止既 Destroy 整包又再扣次。
4. 一包数量不足时：允许与其它包、散料合计凑够需求（原版 CountUnits／GetItemsToConsume 已是此语义）；凑不够则不能开工（原版 HasRequiredAdditionalItems 为 false）。
5. 包扣到 0：与原版一致——最后一单位时 Destroy 整包，不留数量为 0 的空壳。
6. 双击拆包：保持原版 TakeOneOut；本功能不改拆包手感，只补「机内直接扣包」。

### 调试日志

- 全部经现有「调试日志」开关与 DebugLog。
- 建议记录：功能开关、机器／芯片 id、需求材料与数量、投入侧 UnitsOf 合计、选中的消耗序列（散料／包 id + 扣前数量）、扣后数量或是否销毁、过滤放宽是否命中。

## 决策记录（请确认）

1. 六种全做：scrap_metal／junk／common_electronic／nuts_metal／wire／printer_plastic 及其包。
2. 优先复用原版 API：MaterialIdOf、IsMaterialOrPacked、UnitsOf、CountUnits、PickUnits、ConsumeInput／ConsumeUnit；不手写数量串。
3. 扣料顺序：与原版 fromEnd: true 一致；散料与包混用时不自创优先级。
4. 空包：销毁整包（原版 RemoveUnit）。
5. 放入机器：对「只接受散料 id」的投入过滤做等价放宽；打印机／熔炉原版已认包的路径不重复消耗。
6. 升级拖放：默认不扩展；制造扣料为主。
7. 游戏内未验证：本文仅设计；实现后须标未验证直至实机确认放入与扣次。

## 验收要点（实现后）

1. 开关开：filament_spool（数量≥需求）放入打印机投入格 → 芯片开工 → 数量减少正确，不整包消失（除非需求≥剩余）。
2. 开关开：散料 + 包合计刚好够 → 能开工；只扣需要的单位。
3. 开关开：熔炉投入 compacted_scrap_metal／compacted_junk 行为与原版一致（不回归）。
4. 六种包各至少一种「能放入且能扣单位」的制造或原版已支持路径抽检。
5. 开关关：本模组放宽的过滤消失；原版已支持路径仍可由原版处理。
6. 调试开关开时有扣料日志；关时无本功能调试行。

## 非目标

- 不实现前不改 src／测试／build／安装目录 DLL。
- 不把垃圾／螺丝排除在外。
- 不修改打包工具本身的收纳格逻辑。
- 不升版本、不打正式包、不提交推送上传。
