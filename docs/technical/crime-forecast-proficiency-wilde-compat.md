# 技术手册：案值预测 × 熟练度 / 王尔德兼容

记录日期：2026-12-14。对应功能文档：`docs/features/crime-forecast-proficiency-wilde-compat.md`。
状态：**已按本文实现并本地安装；纯规则测试通过；游戏内未验收**。

## 证据来源

| 来源 | 路径 / 说明 |
| --- | --- |
| 经营有方预测 | `src/CrimeForecastRules.cs`、`CrimeForecastAdapter.cs`、`CrimeForecastModels.cs` |
| 熟练度反编译 | `C:\Users\lkk\agent-tools\crime-forecast-compat\mods\3828910575_ProficiencyMod\` |
| 王尔德反编译 | `C:\Users\lkk\agent-tools\crime-forecast-compat\mods\3834776998_WildeNetwork\` |
| 原版 | `SecData.CommitCrime` / `CheckSoldContraband` / `OnFixerUsed`；`NetworkUpgrade.GetWildFixerTier` / `IsUnlocked` |
| 模组 ID | 熟练度 `prof.system`；王尔德 `WildeNetwork` |

## 模块划分

| 模块 | 职责 |
| --- | --- |
| `CrimeForecastCompatRules`（纯规则） | 百分比 `AwayFromZero` 减免；罪名是否属「违禁类」；善后人 IV 公式；王尔德售价加成百分比汇总 |
| `CrimeForecastRules` | 交易：阵营后、特长前插入兼容减免；夜间：IV 覆盖 I–III |
| `CrimeForecastModels` | 输入增加熟练度三项百分比、物品是否军火类、是否善后人 IV |
| `CrimeForecastAdapter` | 用公开 API 只读填充上述字段；子物品无所有权标签时补王尔德售价 |
| `DebugLog` | 减免与 IV / 售价补差的调试行 |

测试：`tests/CrimeForecastCompatRulesTests.cs` + `RulesTests` 中原有预测断言保持通过；`run_tests.py` 编入新规则与测试文件。

## 只读状态（禁止反射进目标程序集）

### 熟练度

- 门闩：`ModLoader.IsModEnabled("prof.system")`。未启用则全部兼容字段为 0。
- 存档键（`ModHelper.HasModData` / `GetModDataInt`，modId=`prof.system`）：
  - 打点等级：`u.contraband`
  - 威慑等级：`u.weapon`
  - 大师方向：`c10.contraband`（`3` = 能力）
  - 能力变体：`a10.contraband`（`1` = 洗白侧）
- 洗白百分比：优先 `ModConfig.Find("prof.system")?.Get("specWhitewashPct")?.Serialize()` 解析数字（`30%` → 30）；失败则用默认 **30**，再钳制到 90。
- **不读** `DailyLimits` 私有字典；不实现洗单 / 诊所惯例。

### 王尔德

- 善后人 IV：`NetworkUpgrade.IsUnlocked("RK_WILD_FIXER_4")`（无此升级键时原版返回 false）。
- 售价升级：`RK_ALCOHOL_WHOLESALE`、`RK_WATER_RELIGION`、`RK_MASTER_BREWER_2`，判定逻辑与反编译 `ItemKind` 一致，写在经营有方侧，不引用 `WildeNetwork.dll`。

## 公式

### 百分比减免（与熟练度 Prefix 一致）

```text
amount'' = Round(amount * (1 - pct/100), AwayFromZero)；amount'' < 0 → 0
pct 先按各补丁上限钳制（洗白 90，打点/威慑 95）
```

### 善后人 IV（与 `WildFixer4UsedPatch` 一致）

```text
if amount > 0: amount -= (int)(amount * 0.35f)
else: amount = 0
amount -= 1000
amount = max(0, amount)
```

### 子物品售价补差

```text
若 item 无 IS_OWNED_TAG：
  bonus = 各已解锁升级百分比之和
  value = value * (100 + bonus) / 100   // long 运算，与 PriceBonusPatch 一致
```

## 失败回退

任何 ModHelper / ModConfig / NetworkUpgrade / 标签读取异常 → 当作「无兼容加成」，保持原预测公式。不得抛到 UI。

## 调试日志（受「调试日志」开关约束）

- 交易：每项罪名写出减免前、各项 pct、减免后。
- 夜间：是否 IV、削减前后总计。
- 子物品：补差前后协商价与 bonus%。

