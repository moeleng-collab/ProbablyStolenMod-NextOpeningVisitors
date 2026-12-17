# 杰克逊周三扩容上门

- 当前状态：**源码已实现并已装入本地 Mods**（2026-12-14）。用户新开存档测试了第 2 周和第 3 周的周三，两次都来了，没有问题。解锁周一特供之后、关闭开关、以及柜台是否各摆一件，这次没有单独说明。
- 目标游戏：《Probably Stolen》约 `1.0.1.5` / 程序集与 `0.46D` 同代 API
- 开关：`ModFeature.JacksonWednesdayExpansion`（齿轮「访客与电话」，默认开启）
- 配置键：`feature.JacksonWednesdayExpansion`

## 动机

原版杰克逊博士（`inventorStorage`）上门出售「储藏区（扩建）」与「机器区（扩建）」依赖持有数量、天数门槛、现金与 10 日冷却，节奏不固定。玩家希望在解锁网络升级 **周一特供**（`JACKSON_SPECIAL_STOCK`）**之前**，出售这两项扩容的杰克逊博士**固定每周三**上门，并各带一件扩容，不再检测现金、也不检查这两件的拥有数量上限。解锁周一特供之后，停止本功能的周三固定上门，完全恢复原版逻辑。

## 原版对照（调查结论）

| 事实 | 证据 |
| --- | --- |
| 上门顾客 Id `inventorStorage`，显示名杰克逊，`cooldown = 10`（游戏日） | `StoreClientList.CreateInventorStorage` |
| 触发：`HandleInventorClient` → 非 `LLAVOIDED` 且非每周五例行时调用 `HandleJacksonStorage` | `StoreClientManager` |
| 每周五例行：`dayCounter >= 12 && dayCounter % 7 == 5` → `CreateInventor`（普通买卖，非本扩容上门） | 同上 |
| 扩容分阶段：储藏区数量 0/1/2 对应天 ≥12/40/70 且现金 ≥850；机器区 0/1/2 对应天 ≥30/55/85 且现金 ≥1200；共用 `inventorStorage` 冷却 | `HandleJacksonStorage` / 摆货回调 |
| 星期映射：`dayCounter % 7` 与 `AfterhourWeekday` 一致：0 日 … **3 周三** … 5 周五 | `AfterhourWeekday`、`OutOfStockSignHelper.WeekdayName` |
| **周一特供** = 网络升级 Id `JACKSON_SPECIAL_STOCK`（中文标题「周一特供」，英文 Monday's Special Stock）；解锁后地图杰克逊周一夜晚 `special_stock` 事件可摆出两件扩容 | `all_langs.json` `network_JACKSON_SPECIAL_STOCK_title`；`VanillaAfterhourEvents`；`PlaceInventorSpecialStock` |
| 冷却存于 `clientTracker["inventorStorage"]`，`AddClient`→`TrackClient` 写入，`HandleNormalClient` 开头 `UpdateTracker` 每日 −1 | `StoreClientManager` |

用户已确认（t336u）：「周一特供」即 `JACKSON_SPECIAL_STOCK`。

## 行为规格

### 生效条件（须全部满足）

1. 本功能开关**开启**。
2. **尚未**解锁 `JACKSON_SPECIAL_STOCK`（周一特供）。
3. 未解锁负面特质 `LLAVOIDED`（与原版 `HandleInventorClient` 一致：解锁后杰克逊系列上门均不出现）。
4. `StoreStation.dayCounter >= 10`（从第 2 周的周三，即第 10 天开始；第 1 周的周三第 3 天不来）。
5. `dayCounter % 7 == 3`（周三）。

### 成功时（开店生成顾客）

- 向当日顾客队列加入**一次**杰克逊扩容上门。
- 对话到达摆货时，柜台上固定摆出 **1× `storage_bay_large`（储藏区（扩建））** 与 **1× `machine_bay_ext`（机器区（扩建））**。
- **不**检测 `GetCash()`。
- **不**检测这两件的 `GetItemCountById` 数量上限（即使已有 3 个及以上仍摆出）。
- 不跑原版同日的 `HandleJacksonStorage`（本功能 Prefix 接管 `HandleInventorClient`，避免同一天再排一个原版 `inventorStorage`）。
- 顾客使用**独立 Id** `nov_jacksonWednesdayExpansion`（见技术手册），**不写入、不读取** `clientTracker["inventorStorage"]`，因此：
  - 原版 10 日冷却**不会**挡住每周三固定到来；
  - 本功能**不会**改写或清空原版 `inventorStorage` 冷却；
  - 解锁周一特供或关闭开关后，原版冷却状态保持原样。

### 关闭开关或已解锁周一特供

- 补丁立即不再接管：`HandleInventorClient` 完全走原版（周五例行 + `HandleJacksonStorage` 的数量/天数/现金/冷却）。
- 无额外 UI；无残留强制冷却修改。

### 与原版其它杰克逊逻辑的关系

| 场景 | 行为 |
| --- | --- |
| 周三 + 本功能生效 | 仅本功能上门（两件扩容）；不跑 `HandleJacksonStorage` |
| 周五 `day % 7 == 5` 且 day≥12 | 仍为原版 `CreateInventor`（例行），本功能不介入 |
| 其它星期 | 原版 `HandleJacksonStorage`（受数量/现金/冷却约束） |
| 已解锁周一特供 | 本功能停止；地图周一 `special_stock` 仍为原版 |
| 同一天已有本功能顾客 Id | 不再重复 `AddClient` |

### 非目标

- 不改模组制造机；不恢复对话跳过；不开始化学废料拓展。
- 不改 `JACKSON_SPECIAL_STOCK` 价格、地图事件或 `PlaceInventorSpecialStock`。
- 不升版本、不打正式包、不提交/推送/上传 Workshop（本轮）。

## 游戏内验收记录

- 2026-12-14，用户新开一个存档，测试了第 2 周和第 3 周的周三：两次都来了，没有问题。

## 验收要点（其余项尚未由用户确认）

1. 未解锁周一特供、开关开、从第 10 天起的周三：杰克逊上门，柜上各 1 个储藏区（扩建）与机器区（扩建）；现金不足、已有多个扩容时仍会来。第 3 天不来。
2. 下一周三仍会来（不被原版 10 日冷却挡住）。
3. 解锁周一特供后：周三不再因本功能上门；原版 `HandleJacksonStorage` 恢复。
4. 开关关闭：完全原版。
5. 周五例行杰克逊与 `LLAVOIDED` 行为与原版一致。
