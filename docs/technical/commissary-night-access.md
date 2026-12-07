# 技术手册：恢复配给站夜间前往

状态：**源码已实现**（2026-12-07）。纯规则 `CommissaryNightAccessRules`；适配 `CommissaryNightAccessAdapter`。开关 `ModFeature.CommissaryNightAccess = 25`。

## 原版／第三方对照

见功能手册。关键 Id：`commissary`。上层区隐藏点：`UpperLevels.UpperRules+NoCommissaryPatch` → `StartingPerk.IsBannedCommissary`。天赋商店入口：`PerkShop.CommissaryEntry.OnArrive`（`locationId == "commissary"`）。

## 纯规则 API

| 成员 | 作用 |
| --- | --- |
| `BannedCommissaryPerkId` | 常量 `banned_commissary` |
| `OfficialLocationId` | 常量 `commissary` |
| `ShouldExposeCommissary(featureEnabled, vanillaDiscovered, hasBannedPerk, stampIntroduced, afterhoursIntroduced)` | 功能关 → 原样返回 vanillaDiscovered；已发现 → true；真 ban 特性 → false；否则 `stamp || afterhours` |

## 适配器

1. Harmony Postfix：`CommissaryLocation.IsDiscovered`（改 `ref bool __result`）。
2. 功能关则 return。
3. `StartingPerk.IsPerkActive("banned_commissary")`（避开上层区对 `IsBannedCommissary` 的 Postfix）。
4. 读 `PlayerStore.Instance.isStampIntroduced` / `isAfterhoursIntroduced`（null 时按未介绍）。
5. `__result = ShouldExposeCommissary(...)`。
6. 异常只打 Warning。

不调用 `RemoveAfterhourLocations`／不 `AddAfterhourLocation` 新 Id；对象仍是 `EnsureVanilla` 的官方 `CommissaryLocation`。

## 配置与本地化

- 分组 `ui.groupVisitors`；`FeatureCatalog.All` 追加。
- 标签键 `feature.CommissaryNightAccess`（11 语）。

## 测试

- `tests/CommissaryNightAccessRulesTests.cs`：开关、已发现、真 ban、仅 stamp、仅 afterhours、双无。
- 不启动游戏；不把编译／扫描写成游戏内通过。
