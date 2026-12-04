# 污染物精准吸附技术手册

- 当前状态：**源码已实现**；纯规则测试已通过；官方扫描已执行（Refused = False，HardFlags = 0，Findings = 0，MethodsScanned = 1178，2026-12-04 21:49 CST）。**尚未游戏内验收**。下文文件名对应现有源码。构建产物只写在项目 `build\NextOpeningVisitors.dll`，未安装到 `Mods`。
- 目标游戏：《Probably Stolen》`0.46D`
- 对应功能手册：[污染物精准吸附](../features/selective-contaminant-adsorbent.md)
- 提出时间：2026-11-30 21:13 CST（Asia/Shanghai）
- 作为新需求再次提出并开始实现：2026-12-04 CST（Asia/Shanghai）
- 本轮实现范围：第 1–5 节的精准吸附，以及第 6 节「水壶滤芯直接替换」（2026-12-04 用户确认一并做）。后者使用独立开关 `pitcherFilterSwap`，默认开启。

## 1. 已确认的原版机制

证据来自官方 0.46D `Assembly-CSharp.dll` 只读反编译，以及 `Liquid.InitLiquid`、`WaterHelper.HandleFilter` / `TransferLiquid`、`AmenitiesItemDirectory`（滤芯与水罐）。未改官方文件。

### 1.1 孔径规则为什么做不到「精准去掉这两类」

`WaterHelper.HandleFilter`：若滤芯带 `WATER_FILTER` 且不是紫外线灯，读取 `FILTER_SIZE_TAG` 为孔径 `num2`，组分 `particleSize` 为粒径。`num2 > particleSize` 时该组分全部通过；否则按 `filterVolumeRemoved` 从本次转移量里扣减，并从源容器扣除完整待转移量（被拦部分消失，不进目标容器）。微生物始终通过。耐久为 0 时全部通过。

相关粒径（未单独赋值的字段用类默认值：`filterVolumeRemoved = 1000`，`filterDurabilityUsage = 2`，`filterMinimumPurity = 0`）：

| 组分 ID | 官方名（中 / 英） | 粒径 |
| --- | --- | ---: |
| `chemical_contaminant` | 化学污染物 / Chemical Contaminant | 2 |
| `acid` / `base` / `dream_cap_extract` 及多数溶解药剂 | 酸 / 碱 / 梦帽菇提取物等 | 5 |
| `water` / `alcohol` | 水 / 酒精 | 10 |
| `heavy_metal` | 重金属 / Heavy Metal | 12 |
| `dream_cap_mush` / `plant_matter` / `debris` 等糊与残渣 | 梦帽菇糊等 | 200 |

原版孔径：滤水器、高级滤水器、水培芦苇滤芯为 22；`kotton_fabric` 为 150。故 22 与 150 都大于 2 和 12，拦不住这两类杂质；但大于 200 为假，故能拦住梦帽菇糊。孔径 1 小于所有上表粒径，会连水、酸碱、提取物和糊一并拦下。

孔径要拦住化学污染物必须 `FILTER_SIZE <= 2`，同时又要放过水（须 `> 10`）和酸碱（须 `> 5`），这组不等式无解。拦住重金属并放过水与酸碱是有解的（孔径 11 或 12），但无法同时精准去掉化学污染物。因此本功能**不能**做成「孔径设为 1 的新滤芯」。

### 1.2 过滤与净化的体积去向

- 原版滤芯：被拦体积从转移中消失，不补成水。本功能对齐这一「过滤」语义。
- 净水器 / 微型净水器 / 水培芦苇净化：去掉的杂质补成水。本功能不采用。
- 净水药片（溶氯）：可部分减少化学污染物（总体积 0.7% 下限），不去重金属；去掉的体积不补成水。本功能不去碰这条路径。

### 1.3 使用入口应对齐的原版模式

海德拉科技微型净水器：`mayThisTargetItemFunc` / `canThisTargetItemFunc` / `onThisTargetItemFunc`，目标须 `IsItemOwned`、带 `LIQUID_CONTAINER_TAG` 且非空。本功能采用同一套指向容器的使用方式，不挂 `WATER_FILTER`，以免进入 `HandleFilter` 的孔径分支。

`GetFilterItem` 只检查目标容器是否 `FILTER_CONTAINER_TAG`（0.46D 原版唯一水罐 `water_pitcher`）及其子物品是否 `WATER_FILTER`。本功能首版不进入该路径。

## 2. 架构

三层分离，规则可在无 Unity 的测试中运行。

| 层 | 文件 | 职责 |
| --- | --- | --- |
| 纯规则 | `src/SelectiveAdsorbentRules.cs` | 输入各组分体积、目标组分 ID、剩余耐久与「每 mL 耐久消耗」；输出新的体积字典、消耗耐久、实际去掉的 µL、结果种类（无目标 / 全部去除 / 部分去除）。不引用 Unity / 游戏类型。 |
| 适配与登记 | `src/SelectiveAdsorbentAdapter.cs`、`src/SelectiveAdsorbentRegistration.cs`、`src/SelectiveAdsorbentLocalization.cs` | 读容器 `CURRENT_PART_` + 大写组分 ID 标签，调用规则，写回标签，扣耐久，不弹出结果信息窗。开关关闭或非法目标时直接返回，不改容器、不扣耐久。拆开 `common_chemical` 时挂钩 `UnpackOrWarn` 追加两件吸附剂。 |
| 水壶滤芯替换 | `src/PitcherFilterSwapRules.cs`、`src/PitcherFilterSwapAdapter.cs` | 独立开关 `pitcherFilterSwap`。指向水罐时装入或换位；占用槽在 `GameSlotInventory.TryInventorySlot` / `SlotMarker.TryAcceptOnce` 上仅当父物品为 `water_pitcher` 时换位。优先 `GraphUtils.SwapItemsInPlace` / `TryAcceptOnce`（成功时后者返回剩余 0）。 |
| 登记与开关 | `src/SelectiveAdsorbentRegistration.cs`、现有 `FeatureSettings*` | `ModFeature.SelectiveContaminantAdsorbent` 与 `ModConfig` 键 `selectiveContaminantAdsorbent`，默认 `true`。物品在配置应用后再登记或注销，与弹药制造相同。齿轮标签走 11 语表；物品名只有 zh/en。 |

不对 `HandleFilter` 打 Harmony 补丁、`TransferLiquid`、`MachinePurifier` 或净水药片路径。失败时保持原版行为。

### 2.1 纯规则

体积单位与原版一致：微升（µL），1 mL = 1000 µL。

```
Apply(parts, targetId, durability, durabilityPerMl = 1) -> Result

前置：
  targetId 必须是 "heavy_metal" 或 "chemical_contaminant"；否则视为无操作。
  目标体积 targetUl = max(0, parts[targetId])。
  若 targetUl == 0 或 durability <= 0：RemovedUl = 0，DurabilitySpent = 0，
    Kind = NoTarget 或 NoDurability，parts 不变。

可清除量：
  capacityUl = durability * 1000 / durabilityPerMl   （整数，向下取整）
  removedUl = min(targetUl, capacityUl)
  若 0 < targetUl 且 durability > 0 且 removedUl == 0：仍至少按 1 点耐久、去掉 min(targetUl, 1000) 的剩余零头
    （「不足 1 mL 按 1 点耐久」）。
  spent = ceil(removedUl / 1000) * durabilityPerMl，且 spent <= durability。

写回：
  只修改 parts[targetId] -= removedUl；其它键原样返回。
  不增加 water 或任何其它组分。
  Kind = Complete（目标清零）或 Partial（仍有剩余）。
```

守恒：非目标组分前后相等；目标组分减少量等于 RemovedUl；RemovedUl >= 0；DurabilitySpent >= 0 且不超过输入耐久。

### 2.2 适配

- 两件物品各自的 `onThisTargetItemFunc` 把固定 `targetId` 传入规则。
- `may` / `can`：功能开启，且双方均已拥有，目标是非空液体容器。开关关闭时 `may` 为假。
- 写回使用现有 `ModifyTag(CURRENT_PART_<id>, …)`，与原版 `TransferLiquid` 相同的标签名；不要另建存档字段。容器里的液体本来就随物品存档。
- 吸附剂耐久走官方 `DurabilityHelper`。
- 使用吸附剂清除污染物时不弹出信息窗；成功、部分清除或没有目标组分都直接结束。
- 不在生命周期初始化阶段读取当前语言或改 `SelectedLocale`。

### 2.3 物品登记

- `ItemDirectory.CreateEmptyItem(id).SetSpriteAndShapeFromMod(modId, spriteKey)`，让官方按 16×32 贴图中心取样得到 **1×2** 占格。不要随后调用 `SetShape` 改成 1×1（会对现有图裁切或只显示上半格）。
- 不在模组代码里对物品图调用 `Texture2D.LoadImage`。
- 不启用 `WATER_FILTER`，不写 `FILTER_SIZE_TAG`。
- 图标已就绪，不必再向 designer 要图（designer 2026-11-30，画布 16×32，盒上目录 `/workspace/jingying-youfang-adsorbents-ui/`）：
  - `heavy_metal_adsorbent.png` sha256 `a8bec1f61c8a33536200eb96d5f6f2721185a5e1996c6a8bb24fcd4dd3401bdf`
  - `chemical_contaminant_adsorbent.png` sha256 `dcb3b0e4cfd4f2612ff21c1fd27988cf7ce4377f6cffb4747bd6f475ea32f330`
  - 2026-12-04 复核 `pack/Textures/Items/` 中两图均为 16×32；按官方 `SetSpriteAndShapeFromMod` 中心像素规则（gridSize 16，LoadImage 翻转后取样）两格中心 alpha 均为 255，是实心 1×2。不要再 `SetShape` 锁成 1×1。
  - 实现时从 `pack/Textures/Items/` 或 zip 纳入模组 `Textures/Items/`；正式包不打包解出的原版贴图。

## 3. 价格与获取（已锁定）

- 两件物品的 `unitValue` 均为 `65`，与原版 `kotton_fabric`（`AmenitiesItemDirectory.KottonFabric`）相同。
- 唯一获取路径：在官方拆开 `common_chemical`（化学用品（普通））的产出列表末尾，于原版产物（2 个迷你酒精瓶、粘脂剂、酸、碱）之后，额外加入 `heavy_metal_adsorbent` 与 `chemical_contaminant_adsorbent` 各 1 件。包装销毁逻辑保持原版。实现时挂钩该拆开回调（官方警告键 `mech_chemical_supplies_unpack_warning`），具体方法名在编码前再对照 0.46D 程序集确认，不得改写管制包装或原版试剂清单。
- 不把这两件物品加入任何客人/商人货表、货箱填料、调试以外的生成函数，或模组制造机配方产物。不能购买，不能通过 `restricted_chemical` 拆开获得。
- 功能开关关闭时，该挂钩不向产出追加吸附剂，拆开结果与原版一致。
- 初始耐久为 100，按规则每去除 1 mL 目标组分消耗 1 点；此值尚未被用户另行锁定。

## 4. 开关、禁用与存档

- 配置键 `selectiveContaminantAdsorbent` 已进入 `FeatureCatalog.All`（现为 21 项可开关功能）。中文标签锁定为「污染物精准吸附」，英文 Selective Contaminant Adsorbent，默认开启。「全部关闭」包含它，「恢复默认」回到 `true`。缺键视为开启。
- 关闭后：不登记获取路径；已在库存中的物品使用无效、不扣耐久、不改容器。原版滤芯、净水器、药片、紫外线灯、蒸发器逻辑零补丁，行为与未装本功能时一致。
- 本功能不新增 `ModHelper.SetModData` 字段。液体组分与物品耐久沿用官方物品存档。旧存档没有这两件物品时无需迁移。

## 5. 测试（纯规则已测，游戏内未测）

纯规则至少覆盖：

- 只减 `heavy_metal` 或只减 `chemical_contaminant`，水、酸、碱、`dream_cap_mush`、`dream_cap_extract` 及其它键不变，且不增加 `water`。
- 目标为 0：无消耗。
- 耐久刚好、不足、为 0；不足 1 mL 的零头。
- 非法 `targetId` 无操作。
- 体积守恒断言。
- 拆开产出规则：输入「普通包装拆开」时，在原版试剂列表后追加两件吸附剂；输入「管制包装拆开」时列表与原版相同；开关关闭时普通包装也不追加。

实现后另跑项目现有 `run_tests.py`、`build.py`、`run_scan.py`。游戏内验收见功能手册，不能用编译或扫描代替。

## 6. 水壶滤芯直接替换（源码已实现，尚未游戏内验收）

与第 1–5 节的吸附剂功能分开，使用独立开关 `pitcherFilterSwap`，默认开启。关闭时不得改变原版装芯或倒水过滤行为。2026-12-04 用户确认本轮一并实现。

### 6.1 原版事实（0.46D）

- 唯一 `FILTER_CONTAINER_TAG` 容器是 `water_pitcher`。`AmenitiesItemDirectory.WaterPitcher` 用 `DirectoryUtils.CreateSlotInventoryWindow()` 建一个 `GameSlotInventory`，并设置：
  `mayInventoryAddItemFunc = (item, _) => GeneralHelper.IsItemOwned(item) && item.IsTag("WATER_FILTER") && item.identifier != "uv_filter"`。
- `WaterHelper.GetFilterItem` 在带该标签的容器上遍历 `FindAllChildItems()`，返回第一件 `WATER_FILTER` 子物品。倒入该水罐时 `TransferLiquid` 对该滤芯调用 `HandleFilter`。
- 合法滤芯与现有槽位规则一致：`water_filter`、`water_filter_adv`、`hydroreed_filter`、`kotton_fabric`（均带 `WATER_FILTER` 与 `FILTER_SIZE_TAG`）。`uv_filter` 虽可能带该标签，但水罐槽位明确排除。
- 水罐作为来源的 `onThisTargetItemFunc` 只处理倒水、排水、接水龙头，不负责装芯。过滤材料本身也没有把自身装进水罐滤芯槽的指向回调。因此把滤芯拖到水罐物品上，原版不会装芯。
- 该槽是单格 `GameSlotInventory`。槽内已有子物品时，原版不能再放入第二件，必须先取出。实现前对照 `GameSlotInventory` / 拖放接受路径确认拒绝点，不要扩大成多格或改养殖箱/RAS 滤芯槽。

### 6.2 玩家规则

- 功能开启，双方均已拥有，来源是合法过滤材料（`WATER_FILTER` 且不是 `uv_filter`），目标是 `water_pitcher`：
  - 槽内已有滤芯：新旧滤芯换位。新滤芯成为水罐子物品；旧滤芯回到来源位置（光标或来源库存格）。两件耐久、标签与其它状态保持，不销毁、不重置。
  - 槽内为空：新滤芯直接装入，来源不再持有该件。
- 非法来源（紫外线灯、未拥有、非 `WATER_FILTER`、本方案吸附剂）不得装入或替换，行为与原版拒绝一致。
- 同 ID 滤芯可以互换（用新的替换旧的）。
- 开关关闭：不注册额外指向，不改占用槽的接受结果；必须先取出旧滤芯再放入；拖到水罐上也不装芯。

### 6.3 适配

- 优先复用官方 `GraphUtils.SwapItemsInPlace` 做占用槽换位；空槽用官方 `GraphUtils.TryAccept` / `TryAcceptOnce` 装入。不要手写拆卸再销毁再生成。
- 指向路径（「拖到水壶上」）：在合法过滤材料的 `mayThisTargetItemFunc` / `canThisTargetItemFunc` / `onThisTargetItemFunc` 上追加，目标为已拥有的 `water_pitcher`。只在本开关开启时为真。不要改水罐作为倒水来源的现有回调，以免影响倒水。
- 窗口路径（拖进已打开的滤芯槽）：在水罐 `GameSlotInventory` 的接受路径上，当本开关开启、来源合法、槽内已有合法滤芯时执行换位，而不是拒绝。不要放宽 `uv_filter` 禁令，不要取消「必须已拥有」。实现时核对 0.46D 中 `GameSlotInventory` 在 `childItem != null` 时的拒绝点后再挂钩，避免误伤其它单格槽。
- 钩子在模组配置应用之后注册，随 `OnDisable` 卸除。不在 `OnEnable` / ModLoader 启动阶段调用 `GetCurrentLocaleCode()` 或触碰 `SelectedLocale`。
- 本项不给吸附剂加 `WATER_FILTER` 或 `FILTER_SIZE_TAG`，不补 `HandleFilter`。

### 6.4 开关、测试与验收

- 配置键 `pitcherFilterSwap` 进入 `FeatureCatalog.All`。「全部关闭」包含它，「恢复默认」回到 `true`。缺键视为开启。
- 纯规则 / 适配测试至少覆盖：占用槽换位后 `GetFilterItem` 返回新滤芯、旧滤芯回到来源且耐久不变；空槽拖到水罐可装入；`uv_filter` 与吸附剂被拒绝；开关关闭后占用槽仍拒绝直接放入；倒入水罐时仍走原版 `HandleFilter`（孔径规则不变）。
- 游戏内验收见功能手册第 13–16 条。实现后另跑 `run_tests.py`、`build.py`、`run_scan.py`。

## 7. 非目标与后续可选项

- 首版不对 `HandleFilter` 打补丁，因此把吸附剂放进水罐滤芯槽**不会**产生精准过滤效果（也不应带 `WATER_FILTER`，以免被孔径逻辑误伤）。
- 若日后要做「倒入水罐即精准过滤」，只能对这两件物品 ID 做极窄的前置补丁：按 ID 扣目标组分、其余原样通过；不得改默认孔径分支。须单独立项，不在本次方案内实现。
- 「水壶滤芯直接替换」不扩展到养殖箱、RAS 或其它机器滤芯槽，除非用户另行要求。
- 初始耐久 100、拆开必出两件、显示名措辞和第 6 节一并实现，均已按用户确认的默认落地。游戏内验收仍待执行。
