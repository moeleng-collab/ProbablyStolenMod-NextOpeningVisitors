# 技术手册：杰克逊周三扩容上门

状态：**源码已实现**（2026-12-14）。用户新开存档确认第 2 周和第 3 周的周三都会来。纯规则 `JacksonWednesdayExpansionRules`；适配 `JacksonWednesdayExpansionAdapter`。开关 `ModFeature.JacksonWednesdayExpansion = 32`。

## 原版／解锁对照

见功能手册。关键 Id：

| 常量 | 值 |
| --- | --- |
| 周一特供网络升级 | `JACKSON_SPECIAL_STOCK` |
| 原版扩容上门顾客 | `inventorStorage` |
| 本功能顾客 | `nov_jacksonWednesdayExpansion` |
| 储藏区（扩建） | `storage_bay_large` |
| 机器区（扩建） | `machine_bay_ext` |
| 周三 | `dayCounter % 7 == 3`（`AfterhourWeekday.Wednesday`） |
| 负面特质 | `LLAVOIDED` |

## 为何使用独立顾客 Id

原版 `inventorStorage.cooldown = 10`，`AddClient` 时写入 `clientTracker`。若周三仍用该 Id 且 `cooldown=10`，下一周三（间隔 7 日）仍在冷却中，无法「固定每周三」。若强制 `cooldown=0` 并复用该 Id，会**覆盖**原版冷却槽，解锁周一特供后可能留下被改过的冷却。

因此本功能使用独立 Id，摆货与对话模仿 `CreateInventorStorage`，但**永不读写** `inventorStorage` 的 `clientTracker` 项。

## 纯规则 API

| 成员 | 作用 |
| --- | --- |
| `ClientId` | `nov_jacksonWednesdayExpansion` |
| `SpecialStockUpgradeId` | `JACKSON_SPECIAL_STOCK` |
| `StorageBayId` / `MachineBayId` | 物品 Id |
| `WednesdayRemainder` | `3` |
| `MinDayCounter` | `10` |
| `ShouldOfferWednesday(featureEnabled, specialStockUnlocked, llAvoided, dayCounter)` | 是否应由本功能接管并上门 |
| `ShouldSkipVanillaHandleInventorClient(...)` | 同 `ShouldOfferWednesday`（Prefix 返回 false 的条件） |

## 适配器

1. Harmony **Prefix** `StoreClientManager.HandleInventorClient`。
2. 读开关、`NetworkUpgrade.IsUnlocked("JACKSON_SPECIAL_STOCK")`、`StoreReputation.IsPerkUnlocked("LLAVOIDED")`、`StoreStation.dayCounter`。
3. 若 `ShouldSkipVanilla...` 为 false → `return true`（跑原版）。
4. 若队列中已有 `ClientId` → 打调试日志并 `return false`（跳过原版，避免再排 `inventorStorage`）。
5. 否则构造 `StoreClient`（显示名/立绘/对话同原版扩容上门；`cooldown = 0`；摆货回调无条件各 `AddDirectSellingItemToTable` 一件），`AddClient`，`return false`。
6. 异常只 `Warning`，并 `return true` 回退原版。

不 Harmony 补丁 `IsClientOnCooldown` / `UpdateTracker` / `CreateInventorStorage`。

## 配置与本地化

- 分组 `ui.groupVisitors`；`FeatureCatalog.All` 追加。
- 标签键 `feature.JacksonWednesdayExpansion`（11 语）。
- `ApplyFeature`：仅 `DebugLog` 记录启停（补丁常驻，靠开关短路）。

## 调试日志（受 `DebugLogging` 开关约束）

- 评估周三：day、余数、开关、特供解锁、LLAVOIDED、结论。
- 实际上门：已 `AddClient`。
- 跳过：已在队列 / 功能关 / 已解锁特供等。

## 测试

- `tests/JacksonWednesdayExpansionRulesTests.cs`：开关、特供解锁、LLAVOIDED、周三/非周三、第 3 天不来、第 10 天开始来。
- 不启动游戏；不把编译／扫描写成游戏内通过。
