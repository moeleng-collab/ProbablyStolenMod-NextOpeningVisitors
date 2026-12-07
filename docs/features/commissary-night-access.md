# 恢复配给站夜间前往

- 当前状态：**源码已实现**（2026-12-07）；纯规则／编译／官方扫描待本轮验证；**完整游戏内验收未执行**
- 目标游戏：《Probably Stolen》`0.46D`
- 开关：`ModFeature.CommissaryNightAccess`（齿轮「访客与电话」，默认开启）
- 配置键：`feature.CommissaryNightAccess`

## 动机

Workshop 模组 **上层区 Upper Levels**（`upper_levels`，Workshop `3838944803`）在上层难度激活时，通过 Harmony Postfix `StartingPerk.IsBannedCommissary` 强制返回 true，使官方 `CommissaryLocation.IsDiscovered()` 恒为 false，夜间目的地列表中不再出现 **配给站**（官方 Id `commissary`）。

Workshop 模组 **天赋商店 PerkShop**（`perkshop`，Workshop `3828935728`）在 `ModHook.OnAfterhourArriveLate` 且 `locationId == "commissary"` 时，向官方 `MapUIManager.UICommissaryPanel` 注入「心智终端」按钮。配给站从夜间列表消失后，该商店无法按设计进入。

本功能只在经营有方侧恢复官方配给站的**可发现性**，不修改上述第三方模组，也不清空上层区自行登记的夜间地点。

## 原版机制（0.46D）

| 事实 | 证据 |
| --- | --- |
| 配给站 Id 常量 `AfterhourLocation.COMMISSARY = "commissary"`；类 `CommissaryLocation` | `AfterhourLocation` / `CommissaryLocation` |
| `EnsureVanilla` 向静态列表插入 DumpingGround / Commissary / DrJackson（Source=`vanilla`） | `AfterhourLocation.EnsureVanilla` |
| `IsDiscovered`：`isStampIntroduced && !StartingPerk.IsBannedCommissary()` | `CommissaryLocation` |
| `IsBannedCommissary()` = 开局特性 `banned_commissary` | `StartingPerk` |
| 夜间卡片来自 `AfterhourLocation.GetDiscovered()` | `TransitUI` 等 |
| 官方登记 API：`ModHelper.AddAfterhourLocation` / `RemoveAfterhourLocations(modId)` | `ModHelper` |

## 上层区与天赋商店（只观察、不改其 DLL）

| 模组 | 行为 |
| --- | --- |
| `upper_levels` `NoCommissaryPatch` | Postfix `IsBannedCommissary`：当 `Upper.IsActive` 且原结果为 false 时改为 true |
| `upper_levels` | 另用 `ModHelper.AddAfterhourLocation("upper_levels", ...)` 增加庄园／档案馆／沙龙等；**未** `RemoveAfterhourLocations("vanilla")`，配给站仍在 `GetAll()` 中，只是不「已发现」 |
| `perkshop` `CommissaryEntry` | 到达 `commissary` 后在 `UICommissaryPanel` 克隆交易按钮为心智终端；缺交易按钮则打日志放弃 |

## 行为规格

### 触发

- 功能**开启**时：Harmony Postfix `CommissaryLocation.IsDiscovered`。
- 若原版／其它模组已使结果为 true：不改动。
- 若玩家真实拥有开局特性 `banned_commissary`（直接查 `StartingPerk.IsPerkActive("banned_commissary")`，**不**走已被上层区改写的 `IsBannedCommissary`）：保持不可发现。
- 否则：当 `isStampIntroduced || isAfterhoursIntroduced` 时，将结果改为 true，使配给站重新出现在夜间目的地列表。
- 功能**关闭**：Postfix 立即返回，完全保留上层区隐藏配给站的行为；不触碰其它夜间地点。

### 保守默认（已标注）

- 解锁门槛用「邮票介绍 **或** 夜间外出已介绍」，因上层区跳过序章时可能把 `isStampIntroduced` 设为 false（其值来自 `!IsBannedCommissary()`），仅要求邮票会导致永远加不回。若存档尚未解锁夜间外出，则仍不显示。
- **不**全局反转 `IsBannedCommissary`（以免改动上层区对其它系统如邮票教程／客户池的意图）。
- **不**新建第二个假配给站 Id；不重新 Register 整份原版列表；不删除 `upper_levels` 地点。

### 成功后

- 玩家可在夜间列表看到官方配给站标题（`commissary_title`），进入后使用官方场景／面板。
- 天赋商店若已启用，仍按其原逻辑在到达 `commissary` 时注入按钮（本模组不代为注入）。

### 非目标

- 不修改 `UpperLevels.dll` / `PerkShop.dll`。
- 不恢复被真实 `banned_commissary` 特性禁用的配给站。
- 不重做整份原版夜间列表，不加废品场／盗贼等其它地点。

## 验收要点

1. 仅上层区（本功能关闭）：夜间列表无配给站。
2. 上层区 + 本功能开启 + 未选 `banned_commissary` + 已介绍夜间外出：列表有且仅有一个配给站；天赋商店按钮按 PerkShop 自身逻辑出现。
3. 本功能关闭：上层区地点仍在，配给站再次隐藏。
4. 已有配给站可见时：不产生重复条目。
5. 真实 `banned_commissary` 特性：即使本功能开启也不显示配给站。
