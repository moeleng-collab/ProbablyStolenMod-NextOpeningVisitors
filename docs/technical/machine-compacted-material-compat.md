# 技术手册：机器兼容废料打包材料

状态：仅文档（2026-12-15）。禁止在用户批准设计前改源码／测试／build／安装。

功能手册：docs/features/machine-compacted-material-compat.md。

## 原版关键类型

| 类型 | 用途 |
| --- | --- |
| MaterialCompactorHelper | KINDS、数量、拆包、计量、消耗 |
| MachineProgressHelper | 打印机等 Progress 机：需求检查与按单位消耗（已认包） |
| MachineFurnace | 熔炉投入 MaterialIdOf + ConsumeInput（已认包） |
| MachinePrinter | 投入 AllowOnlyOwnedItemsExcludeContainers；开工调用 Progress 检查／消耗 |
| MaterialDirectory / ConstructionItemDirectory | 散料与包的登记 |

## 拟议模组结构（批准后再建）

| 成员 | 作用 |
| --- | --- |
| ModFeature.CompactedMaterialMachineCompat | 新开关，默认 on；建议枚举值 33（32 为 JacksonWednesdayExpansion） |
| CompactedMaterialMachineCompatRules | 纯规则：六种散料↔包映射、是否应放宽过滤、计量辅助 |
| CompactedMaterialMachineCompatAdapter | Harmony／投入过滤包装；仅补原版未认包的缺口；调试日志 |
| 本地化 | FeatureSettingsLocalization 11 语 + feature-settings.md 登记 |

映射表必须与 MaterialCompactorHelper.KINDS 六行一致，禁止少 junk／nuts_metal。

## 实现策略（批准后）

1. 审计：在当前 Assembly-CSharp.dll 中列出所有制造相关 mayInventoryAddItemFunc／消耗点，凡对六种散料 id 硬等且未用 MaterialIdOf／IsMaterialOrPacked／UnitsOf 的，记入补丁表。
2. 过滤放宽：对补丁表中的投入口，在功能开启时把「接受散料 id」扩展为 MaterialCompactorHelper.IsMaterialOrPacked(item, materialId) 或 MaterialIdOf(item) == materialId。关闭功能时不挂接。
3. 消耗：若某路径对材料 Destroy() 而未走 ConsumeInput，改为 MaterialCompactorHelper.ConsumeInput（或按单位循环 ConsumeUnit），并保证与 PickUnits／GetItemsToConsume 同一选择序列，避免双扣。
4. Progress／熔炉：原版已正确则不 Prefix 其消耗方法；只加调试日志（可选 Postfix）验证。
5. 禁止：HarmonyLib.Traverse、reflection-external、Unity.Localization；不改 Module Crafter。

## 扣料顺序与空包

- 顺序：与原版 PickUnits／GetItemsToConsume 的 fromEnd: true 一致。
- 空包：RemoveUnit 在 count≤1 时 Destroy。
- 多包＋散料合计：允许；不足则不能开工。

## 测试（批准并实现后）

- 纯规则：六映射、UnitsOf 语义样例、过滤放宽真值表、开关门闩。
- python run_tests.py / python run_scan.py。
- 不把编译／扫描写成游戏内通过；游戏内放入与扣次标未验证直至实测。

## 调查摘录（2026-12-15）

- MaterialCompactorHelper.MAX_STACK = 20；COMPACTED_COUNT_INT = COMPACTED_MATERIAL_COUNT_INT。
- MachineProgressHelper.HasRequiredAdditionalItems 对 KindOfCompacted != null 累加 GetCount 到 kind.materialId。
- ConsumeRequiredAdditionalItems：包且需求集合不含包 id 时 ConsumeUnit，否则散料 Destroy。
- 六种 KINDS 与工具：scrap_compactor→scrap_metal/junk；parts_organizer→common_electronic/nuts_metal；wire_spooler→wire/printer_plastic。
