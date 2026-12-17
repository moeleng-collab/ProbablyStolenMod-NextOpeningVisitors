# NextOpeningVisitors 文档总索引

- 当前清单版本：`1.8.9`（清单 ID `nextopeningvisitors` 与 Workshop ID `3829299781` 保持不变；工坊上传由用户自行完成）
- 目标游戏：《Probably Stolen》`0.46D`
- 文档结构：按功能拆分当前事实，集中记录验证状态，保留历史版本快照

## 查询方式

不要顺序阅读全部文档。先按任务选择最小阅读范围：

| 任务 | 首选文档 | 需要时再读 |
| --- | --- | --- |
| 查询或修改一个功能 | 对应功能手册 | 涉及共享生命周期或构建时再读公共工程说明 |
| 核对当前自动化结果或未测项 | [当前验证记录](validation/current.md) | 对应功能手册的验收清单 |
| 修改架构、生命周期、构建或发布流程 | [公共工程说明](shared-engineering.md) | 受影响的功能手册 |
| 查询某次历史更新 | 历史版本快照 | 当前功能手册用于核对现状，不回写历史文件 |

## 功能手册

| 功能 | 当前行为与实现 | 主要源码 |
| --- | --- | --- |
| 夜猫子开局特性与动态第三方地点兼容 | [夜猫子](features/night-owl.md) | `NightOwlRules.cs`、`NightOwlController.cs`、`NightOwlLocalization.cs` |
| 模组管理齿轮与 22 项全局独立开关 | [功能开关](features/feature-settings.md) | `FeatureSettingsState.cs`、`FeatureSettingsStore.cs`、`FeatureSettings.cs` |
| 下一次开店到访、预约去重与稳定置顶 | [访客调度](features/visitor-scheduling.md) | `VisitorRules.cs`、`NextOpeningVisitorsMod.cs` |
| 五位联系人冷却清除与预约保护 | [电话冷却清除](features/phone-cooldown.md) | `CooldownResetRules.cs`、`PhoneCooldownResetButton.cs` |
| 供货商与奥丁电话文案及语言回退 | [电话本地化](features/phone-localization.md) | `PhoneDialogueTextRules.cs`、`PhoneDialogueTextPatch.cs` |
| 当前交易案值与调查预测 | [交易预测](features/trade-forecast.md) | `CrimeForecast*`、`TradeForecastUI.cs` |
| 夜间案值、收尾人与调查预测 | [夜间预测](features/night-forecast.md) | `CrimeForecast*`、`NightForecastUI.cs` |
| 王哥调查满值自动来电与付费清除 | [自动证据清除](features/auto-evidence-cleanup.md) | `AutoEvidenceCallState.cs`、`AutoEvidenceCallController.cs` |
| 顾客需求与治安盘查物品高亮 | [需求与盘查高亮](features/demand-highlight.md)、[占格贴合技术手册](technical/demand-highlight.md) | `DemandHighlightRules.cs`、`DemandHighlightUI.cs` |
| 放大镜真实估值、真伪原因、价值拆解与荧光莓品质 | [自动鉴定](features/appraisal-assistant.md) | `AppraisalAssistantRules.cs`、`AppraisalItemDetails.cs`、`AppraisalAssistantUI.cs` |
| 改造人检测与到店身份／通缉提醒 | [改造人检测](features/aug-detection.md) | `AppraisalAssistantRules.cs`、`AppraisalAssistantUI.cs` |
| 弹药、火药、3D 打印芯片与弹药盒 | [弹药与火药](features/ammo-gunpowder.md) | `src/ammo/` |
| 一键上货与交易利润栏 | [一键上货与利润栏](features/one-click-stocking-and-profit.md) | `OneClickStockingRules.cs`、`TradeTabletUI.cs` |
| 锁定出售（一键上货附加） | [锁定出售](features/lock-for-sale.md) | `LockForSaleRules.cs`、`LockForSaleStore.cs`、`LockForSaleMenu.cs` |
| 普通背包尺寸与页数升级 | [更新说明](v1.8.0-update.md)、[技术手册](technical/backpack-upgrade.md) | `src/inventory/BackpackUpgrade*` |
| 1ml 滴管 1–1000 µl 精准计量 | [功能手册](features/dropper-measurement.md)、[技术手册](technical/dropper-measurement.md) | `DropperMeasurementRules.cs`、`DropperMeasurementAdapter.cs`、`DropperMeasurementUI.cs` |
| 3D 打印机芯片配置 | [功能手册](features/3d-printer-chip-config.md)、[技术手册](technical/3d-printer-chip-config.md) | src/printer/ |
| 污染物精准吸附与水壶滤芯直接替换 | [功能手册](features/selective-contaminant-adsorbent.md)、[技术手册](technical/selective-contaminant-adsorbent.md) | SelectiveAdsorbent*、PitcherFilterSwap* |
| 大罐梦尘与咖啡因含片 | [功能手册](features/large-dream-dust-and-caffeine-jars.md)、[技术说明](technical/large-dream-dust-and-caffeine-jars.md) | src/jars/ |
| 调试日志开关（齿轮「调试」分组，默认开启） | [功能说明](features/debug-logging.md)、[技术手册](technical/debug-logging.md) | `DebugLogRules.cs`、`DebugLog.cs`、`FeatureSettings*.cs` |
| 双击己方上锁物资箱自动耗卡开锁 | [功能手册](features/locked-crate-auto-unlock.md)、[技术手册](technical/locked-crate-auto-unlock.md) | `LockedCrateAutoUnlockRules.cs`、`LockedCrateAutoUnlockAdapter.cs` |
| 化学入门指南配方补充（无开关，默认开启） | [功能说明](features/chemistry-guide-text.md)、[技术手册](technical/chemistry-guide-text.md) | `ChemistryGuideTextRules.cs`、`ChemistryGuideTextAdapter.cs` |

每份功能手册只记录该功能需要的内容，章节可按功能裁剪，不机械保留空模板。自动化结果的全局数字统一放在当前验证记录中，功能手册只列覆盖范围和本功能游戏内验收项。


## 已随 1.8.2 发布的功能

3D 打印机芯片配置、污染物精准吸附、水壶滤芯直接替换、大罐梦尘与咖啡因含片已随 1.8.2 纳入正式包，详见[1.8.2 更新说明](v1.8.2-update.md)与[1.8.2 发布记录](validation/v1.8.2.md)。游戏内专项验收仍以验证记录为准。

普通背包尺寸与页数升级已随 1.8.0 写入源码，详见[1.8.0 更新说明](v1.8.0-update.md)。

## 待办

- [待办](todo.md)：2026-12-09 记录的 5 条新需求，尚未开工。

## 公共文档

- [公共工程说明](shared-engineering.md)：事实源、三层架构、主线程、生命周期、构建、禁用、发布包与兼容约束。
- [当前验证记录](validation/current.md)：当前版本的规则测试、构建、扫描、全局游戏内未测项和发布记录模板。
- [1.8.2 发布记录](validation/v1.8.2.md)：3D 打印机芯片配置、精准吸附、水壶滤芯替换、大罐药品；工坊上传留给用户。
- [1.8.1 发布记录](validation/v1.8.1.md)：背包升级提示与开关、一键上货拆分及预算修复。
- [1.8.0 发布记录](validation/v1.8.0.md)：9 种普通背包三级尺寸与最多 5 页升级；本地安装已完成，游戏内验收待执行。
- [1.7.6 发布记录](validation/v1.7.6.md)：扩建储物箱内日用品一键上货修复；工坊上传留给用户。
- [1.7.5 发布记录](validation/v1.7.5.md)：右键锁定出售独立窗口与占格外轮廓高亮修复；工坊上传留给用户。
- [1.7.4 发布记录](validation/v1.7.4.md)：一键上货、利润栏、锁定出售、机器内物品排除、布局与右键菜单修复；工坊上传留给用户。
- [1.7.3 发布记录](validation/v1.7.3.md)：模组管理齿轮全局设置、「弹药制造」开关、移除 F8 设置窗口；工坊上传留给用户。
- [1.7.2 发布记录](validation/v1.7.2.md)：弹药、火药、打印芯片、弹药盒与配件高亮；发布包含 Textures；工坊上传留给用户。
- [1.7.0 发布记录](validation/v1.7.0.md)：夜猫子功能、当时发布文件、远程描述核验与页面隐藏状态。
- [1.6.2 发布记录](validation/v1.6.2.md)：历史发布文件、哈希、游戏内证据边界与 Steam 远程下载核验状态。
- [1.6.0 发布记录](validation/v1.6.0.md)：历史封板提交、发布文件与当时的 Steam 远程核验状态。

## 旧手册入口

旧文件保留为导航入口，不再维护重复全文：

- [现有功能行为规格](behavior-spec.md)
- [现有项目架构](architecture.md)
- [测试说明](testing.md)
- [技术手册](technical-manual.md)

外部已有链接仍可打开这些文件，再从入口跳到对应功能或公共文档。

## 历史版本快照

- [1.8.2 更新说明](v1.8.2-update.md)
- [1.8.0 更新说明](v1.8.0-update.md)
- [1.7.6 更新说明](v1.7.6-update.md)
- [1.7.5 更新说明](v1.7.5-update.md)
- [1.7.4 更新说明](v1.7.4-update.md)
- [1.7.3 更新说明](v1.7.3-update.md)
- [1.7.2 更新说明](v1.7.2-update.md)
- [1.5.0 更新说明](v1.5.0-update.md)
- [1.6.0 更新说明](v1.6.0-update.md)

历史文件描述对应版本当时的需求、实现或验证状态，不是当前功能的唯一事实源。后续修复和新功能写入当前功能手册，不回写已经发布的历史快照；确需修正历史记录错误时，应明确标注更正，不改写当时已经发生的验证事实。

## 文档更新规则

1. **单功能变更**：只编辑对应功能手册；涉及共享机制时再编辑公共工程说明。
2. **验证结果变更**：断言数、扫描方法数、构建结果和全局未测状态只编辑 `validation/current.md`，不要在功能手册或根 README 复制另一份当前结果。
3. **功能清单变更**：新增、删除或改名功能时更新本索引和根 README 摘要；普通行为调整不必改索引。
4. **跨功能变更**：主线程、启停、公共本地化、构建、发布和兼容策略写入公共工程说明，功能文件只保留自身特化规则。
5. **验收记录**：游戏内验收按实际场景更新对应功能清单；加载、存档隔离和 Mod 组合等全局场景更新当前验证记录。
6. **历史记录**：版本更新说明保留当时快照，不作为当前状态的唯一来源。
7. **链接**：使用相对 Markdown 链接；移动功能内容时同步检查总索引、旧入口和根 README。
8. **新功能流程（强制留痕）**：每个新的功能需求都必须先撰写功能设计文档和技术手册，并保存到本仓库本地，再严格按照技术手册开发，不得在两份文档落盘前开始功能编码。每个新功能都必须有自己的模组管理齿轮开关（默认开启；关闭后该功能的界面与行为不出现，原版行为保持不变）。未要求升版时，不要把新功能写成新的版本发布说明。本条从「一键上货与利润栏」需求起生效，不回写已发布的 1.7.3 历史文档。

## 证据状态定义

| 状态 | 含义 | 不得推导出的结论 |
| --- | --- | --- |
| 计划／规格 | 目标行为或验收标准已经写明 | 不代表源码已经实现 |
| 源码已实现 | 当前工作区存在对应实现 | 不代表构建、扫描或游戏内行为正确 |
| 自动化通过 | 指明日期、版本和实际执行结果 | 不代表 Unity UI、电话、存档或真实结算通过 |
| 游戏内已验收 | 仅限真实执行并记录的具体场景 | 不得外推到未测语言、分辨率、存档或 Mod 组合 |
| 未测试 | 没有可核验的真实执行记录 | 不得因代码推断而写成“通过” |

计划、实现、构建、扫描、游戏内实测和用户反馈应分开记录。用户反馈可以作为问题线索或实测记录，但仍需注明版本与场景，不能替代未执行的全量回归。
