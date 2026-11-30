# 1ml 滴管精准计量技术手册

- 当前状态：**源码已实现；自动化、构建与扫描结果见当前验证记录，游戏内尚未验收**
- 对应规格：[1ml 滴管精准计量](../features/dropper-measurement.md)
- 目标运行时：正式 `IMod` 加载器、Mono、`.NET Standard 2.1`、Harmony

## 1. 已确认的原版机制

证据来自游戏 `0.46D` 的 `FoodItemDirectory.cs`、`GameItem.cs`、`ItemContextHandler.cs`、`WaterHelper.cs`、`CustomUIBuilder.cs` 和 `CustomUIElement.cs`：

- `Dropper1ml` 在调用 `WaterHelper.InitLiquidContainerItem` 前已设置 `identifier = "1ml_dropper"`。
- `GameItem.Clone` 会复制 `mayActivateSlotItemFunc`、`canActivateSlotItemFunc` 和 `onActivateSlotItemFunc`，因此在物品初始化后为 1ml 滴管附加激活委托，可覆盖由该原型克隆出的存档物品。
- `ItemContextHandler.UpdateConditions` 通过 `MayActivateSlotItem` 与 `CanActivateSlotItem` 决定激活入口，点击后调用 `GameItem.ActivateSlotItem`。
- `TransferLiquid(source, target)` 先计算目标自由容量与来源总量，再以 `Math.Min(int, int)` 得到转移量，随后调用 `SplitProportionally` 并执行原版其余转移步骤。
- `CustomUIBuilder.AddSlider(min, max, initial, callback, wholeNumbers: true)` 和 `AddInput` 可直接提供原生整数滑条与输入框。

## 2. 模块划分（已实现）

| 文件 | 职责 |
| --- | --- |
| `src/DropperMeasurementRules.cs` | 不依赖 Unity 的物品匹配、钳制、输入解析、激活条件和最终转移量规则 |
| `src/DropperMeasurementLocalization.cs` | 功能开关、窗口、输入、tooltip 的 11 语文本与英文回退 |
| `src/DropperMeasurementAdapter.cs` | 物品标签读写、激活委托附加，以及 `TransferLiquid` 的单点 Transpiler |
| `src/DropperMeasurementUI.cs` | 原生窗口、滑条与输入同步、tooltip、关闭和禁用清理 |
| `tests/DropperMeasurementRulesTests.cs` | 范围、边界、保存默认值、开关回退、转移方向和本地化纯规则 |

`FeatureSettingsState` / `FeatureSettings` 增加 `ModFeature.DropperMeasurement = 19` 及独立配置；`NextOpeningVisitorsMod` 注册和注销 tooltip，禁用时关闭窗口。

## 3. 计量规则

常量：

```text
SupportedIdentifier = 1ml_dropper
AmountTag           = NEXTOPENING_DROPPER_AMOUNT_UL
MinAmountUl         = 1
MaxAmountUl         = 1000
DefaultAmountUl     = 1000
```

读取：`ClampAmount(tagValue)`；缺键使用 `DefaultAmountUl`。写入前同样钳制。数值输入只接受整数，解析失败保持当前有效值。

最终量严格按以下顺序计算：

```text
vanillaAmount = min(targetFreeUl, sourceAvailableUl)
if feature disabled or neither side is 1ml_dropper:
    return vanillaAmount
selectedUl = source is 1ml_dropper ? sourceSetting : targetSetting
return min(vanillaAmount, ClampAmount(selectedUl))
```

来源与目标都是 1ml 滴管时，以来源滴管的设定为准，与原版「拖动谁就使用谁」的方向一致。转移量为零或负数时保持零，不进入新增行为。

## 4. 激活入口与生命周期

对 `WaterHelper.InitLiquidContainerItem` 做 Postfix，仅在 `isDropper == true` 且 `item.identifier == "1ml_dropper"` 时附加委托。用 `ConditionalWeakTable<GameItem, …>` 防止同一实例重复附加；不写额外的「已附加」存档标签。

- `may/canActivate` 委托只在功能开启时返回 true，关闭时返回 false；原版物品、所有权和父库存的其它判断仍由 `GameItem` 与所在库存执行。
- `onActivate` 保留既有委托，在其后尝试打开计量窗口；异常只记录警告，不阻断原版库存流程。
- 新开关应用时调用 `DropperMeasurementUI.SetEnabled`；false 关闭当前窗口。
- Mod 禁用时注销 `OnCreateTooltipLate` 并关闭窗口；Harmony 委托仍保留在物品上，但因总开关关闭而不显示、不执行。

## 5. 转移补丁

对 `WaterHelper.TransferLiquid(GameItem, GameItem)` 使用窄 Transpiler，仅替换唯一的 `Math.Min(int, int)` 调用：

1. 保持原有两个整数操作数顺序；
2. 额外压入 `ldarg.0`（source）和 `ldarg.1`（target）；
3. 改调 `DropperMeasurementAdapter.LimitTransferAmount(targetFree, sourceAvailable, source, target)`；
4. 该 helper 先计算原版 min，再按第 3 节规则可选钳制。

若未找到且仅找到预期调用，不写入补丁并记录警告，保持原版 IL。不得修改液体部件数组、容量标签、物品委托或原版特征调用，也不使用临时容量／液体快照来伪造限量。

## 6. 原生窗口与输入同步

窗口 ID：`nextopeningvisitors.dropper_measurement`。

- 当前物品引用只用于本次窗口会话；重复激活另一滴管时先关闭旧窗口并解绑旧 `onClose`。
- 滑条：`min=1`、`max=1000`、`wholeNumbers=true`，回调用 `Mathf.RoundToInt`。
- 输入：结束编辑时解析整数；成功则钳制并写入，失败则恢复当前值。
- 滑条与输入互相同步时使用 `SetValueWithoutNotify` / `SetTextWithoutNotify`，避免递归回调。
- 标签实时显示 `{amount} µl（{amount / 1000:F3} ml）`；提示玩家关闭窗口后按原版拖放。
- 使用 `AppraisalAssistantUI.ApplyItemFontToWindow` 复用已验证的中文、日文和默认 Noto 字体选择。
- `WaterHelper.CreateWaterContainerTooltip` 的窄 Prefix 仅处理功能开启的 `1ml_dropper`：保留原进度条、扫描结果与调试信息，将容量行改为 `FormatCapacity`。当前量 `<1000` 时显示整数 `µl`，满 `1000` 时显示 `1 ml`；功能关闭或其他容器仍走原版方法，异常时回退原版。
- `OnCreateTooltipLate` 追加当前计量设定与「双击调整」提示；功能关闭时不追加。中英文按最新需求使用双击文案，既有其它语言表不删除。

## 7. 验证层次

1. 纯规则：默认、最小、最大、越界、非数字、方向选择、来源／目标不足、功能关闭、5ml 与未知物品排除、11 语言。
2. 编译：使用现有 `build.py --no-install`，解析真实游戏 API 与 Harmony 签名。
3. 官方扫描：使用 `run_scan.py`，记录实际结果，不视作功能证明。
4. 安装：仅游戏未运行时覆盖本地 `Mods`，核对构建与安装哈希。
5. 实机：逐 µl 边界、混合液体、过滤、连续拖放、UI 像素、存档、开关和 Mod 组合，全部单独记录。

不升版本，不生成发布目录或 ZIP，不上传 Workshop，不提交或推送 Git。
