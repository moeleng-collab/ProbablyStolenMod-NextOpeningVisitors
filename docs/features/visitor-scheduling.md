# 访客调度：下一次开店、去重与稳定置顶

- 当前状态：源码已实现；游戏内专项验收未执行
- 目标游戏：《Probably Stolen》`0.46D`

## 行为规格

### 支持的联系人与 ID

| 联系人 | 普通预约 ID | 免费／首次预约 ID |
| --- | --- | --- |
| Red Imp 供货商 | `courrierRedImp` | `courrierRedImpFree` |
| Chem 供货商 | `courrierChem` | `courrierChemFree` |
| Mining 供货商 | `courrierMining` | `courrierMiningFree` |
| Pharma 供货商 | `courrierPharma` | `courrierPharmaFree` |
| 奥丁 | `wanted4Normal` | 无 |

`wanted4` 是剧情变体，不属于奥丁电话订单，不能被加速、去重或置顶。字符串匹配使用精确、区分大小写的 ID 比较。

### 队列处理

游戏执行 `PlayerStore.HandleFutureClientQueue()` 时，Mod 在原版方法之前：

1. 按当前队列顺序扫描目标预约；
2. 普通与免费预约映射到同一联系人键，保留第一次出现的项目；
3. 同步删除后续重复项及其相同索引的延迟；
4. 将目标预约延迟统一为 `NextOpeningDelay = 1`。

原版随后继续处理预约队列。Mod 不直接创建新预约，非目标预约保持不变。两个平行队列长度不一致时拒绝猜测对应关系，由外层记录警告并保留原版流程。

原版方法结束后，若 `storeClientManager.clientStack` 可用，目标访客执行稳定置顶：目标之间及非目标之间均保持原相对顺序，不复制访客对象。

## 实现位置

| 文件 | 职责 |
| --- | --- |
| `src/VisitorRules.cs` | 目标 ID、预约键、去重、延迟归一化与稳定置顶 |
| `src/NextOpeningVisitorsMod.cs` | `HandleFutureClientQueue` Prefix／Postfix、警告与原版回退 |

- Prefix：去重并归一化延迟；
- Postfix：在原版处理完成后稳定置顶开店访客栈。

异常不得阻断原版调度。预约与访客修改使用原版字段，不新增独立存档状态；卸载 Mod 不会自动撤销已经写入的队列。

## 验证与验收

当前全局自动化结果见[验证记录](../validation/current.md)。

### 纯规则覆盖

- 九种目标 ID 可识别，`wanted4`、空 ID 和非目标 ID 不受影响；
- 延迟归一化幂等，多目标稳定置顶，空队列安全；
- 平行队列长度不一致时拒绝处理；
- 普通／免费／奥丁重复预约保留最早项，延迟队列保持对齐。

这些断言不证明真实游戏队列时序或 UI 到访顺序已经验收。

### 游戏内专项验收

- [ ] 四种供货商和奥丁在开店前、营业中、关店后联系均于下一次开店到访。
- [ ] 普通与免费预约同时存在时只到访一次。
- [ ] 多目标同时预约时稳定置顶，非目标相对顺序不变。
- [ ] `wanted4` 与普通访客未被误改。
- [ ] 保存、退出和重载后预约不重复，实际到访时机符合预期。


## 第三方供货商兼容（2026-12-07）

状态：**源码已实现**（本轮）。完整游戏内与 Fridge Overhaul 联调待用户验收。

### 原因说明

早期「优先到店」只认写死的原版四家供货商 + 奥丁 ID。电话「一键清除冷却」从更早版本起已按官方 `phoneClientType == Supplier` 与 `alias` **动态**识别第三方，但队列加速／置顶没有同一套发现逻辑，因此像 Fridge Overhaul 的 `fo_courier_beverage` / `fo_courier_beverage_free` 不会被加速或置顶。

### 现行规则

- 处理 `HandleFutureClientQueue` 时，从 `PlayerStore.PhoneClientDict` 收集所有 `PhoneClientType.Supplier` 联系人的非空 `alias`，并入本轮加速集合（再叠加原版内置 ID）。
- 免费样例键：除原版 `*Free` 外，若存在已加速的付费 ID，则 `*_free`（及一般 `*Free`）映射到该付费 ID，用于去重。
- 不要求第三方硬编码进本模组；只要走官方电话供货商模型并填写 `alias`（Fridge Overhaul 已这样做）即可。
- 「电话冷却一键清除」本身已兼容此类供货商；若队列里仍有该供货商的未到访预约，清除会**跳过**该联系人（防重复到访），这是既有保护而非遗漏。


## 第三方电话联系人兼容（2026-12-16）

状态：**源码已实现**（本轮）。游戏内与伽百莉工坊 / 合法药物拓展 / 非法药物拓展联调待用户验收。

### 原因说明

2026-12-07 的动态发现只从 `phoneClientType == Supplier` 的联系人读取 `alias`。三个模组的电话联系人都不走原版 `QueueFuturClient`，而是用私有“次日”标记，在开店 `GenerateClient`（早于 `HandleFutureClientQueue`）里 `AddClient`：

| 模组 | 电话联系人 | 登记方式 | 为何原先不生效 |
| --- | --- | --- | --- |
| 伽百莉工坊 | 伽百莉 `81625` | 非 Supplier；`alias` 列表为空 | 无 alias 可发现；预约不进未来队列 |
| 伽百莉工坊 | 维丝塔 `666666` | 非 Supplier；有 alias（`upper_adult_vip` 等） | 有 alias 但被 Supplier 过滤掉 |
| 伽百莉工坊 | 星际公爵 | 非 Supplier；有 alias（`duke_delivery`） | 同上 |
| 合法药物拓展 | Victoria / 药厂经理 `64820` | Supplier；无 alias；访客 `biondo_lm_pharma_mgr_buyer` | Supplier 但无 alias；不进未来队列 |
| 非法药物拓展 | Stamp Enthusiast `73915` | Supplier；无 alias；访客 `biondo_id_stamp_buyer` | 同上 |

这些联系人预约时本来就会约在次日上门，因此“延迟归一成下一次开店”对它们几乎无意义；玩家感知到的缺口主要是**开店队列置顶**。

### 现行规则

1. 从 `PhoneClientDict` **所有**联系人收集非空 `alias`（不再要求 Supplier），供本轮加速／置顶（覆盖维丝塔、公爵，以及 Fridge Overhaul）。
2. 对已知“电话预约但不填 alias、也不进未来队列”的访客 ID 做内置兼容，置顶时认作目标：`biondo_lm_pharma_mgr_buyer`、`biondo_id_stamp_buyer`、`chip_slot_expansion.gabriel`、`chip_slot_expansion.gabriel_delivery`。
3. 不把合法／非法模组里的非电话剧情访客（发烧病人、哮喘线等）算进优先到店。
4. 仍不扫描完全自建、不挂 `PhoneClientDict` 的私有队列。Fridge Overhaul 与原版四家＋奥丁行为保持不变。

## 同一次开门到访：第三方电话次日标记提前（2026-12-17）

状态：**源码已实现**（本轮）。游戏内与 Victoria／公爵／伽百莉／邮票爱好者／维丝塔联调待用户验收。

### 原因说明

2026-12-16 的兼容只认出这些访客 ID，并在他们**已经进入当天 clientStack** 后置顶。Victoria（合法药物拓展）与星际公爵（伽百莉工坊）等电话预约把私有到期日记成「当天 + 1」，只有开店生成顾客时日期到了才会 AddClient。因此开门前打电话、当天开店时他们还不在队列里，置顶无效——玩家看到的是「当天没有上门」。

邮票爱好者在同一次日志里能上门，是因为其到期日当时已经满足生成条件；Victoria／公爵仍停在明天。

### 现行规则（与原版优先到店契约对齐）

| 打电话时店铺状态 | 行为 |
| --- | --- |
| `MORNING`（开门前） | 若预约到期日正好是「今天 + 1」，把该私有标记改成今天，本轮开店生成时就会进队并被置顶 |
| `OPEN`／`CLOSED` | 不改标记（模组本身已写成明天，对应「下一次开店」） |

附加约束：

1. 仅当「供货商与奥丁下一次开店优先到访」开启时生效。
2. 只拉 due == currentDay + 1；更远的预约、剧情 intro、lucky water、aidDue 等一律不动。
3. 挂钩点：StoreClientManager.GenerateClient 的 Harmony Prefix（早于方法体，也早于 ModHook OnGenerateCustomer*，从而早于第三方 AddClient）。
4. 使用公开 ModHelper.GetModData／SetModData／GetModDataInt／SetModDataInt；不反射、不用 Traverse。

| 联系人 | ModData | 键 | 读写 |
| --- | --- | --- | --- |
| Victoria | `biondo_legal_medicine` | `pharma_mgr_buy_day` | Int |
| 邮票爱好者 | `biondo_illegal_drug` | `stamp_buy_day` | Int |
| 星际公爵 | `chip_slot_expansion` | `duke.due`（"0" 表示无预约） | String |
| 伽百莉电话 | `chip_slot_expansion` | `gabriel.phoneDay`；若 `gabriel.nextDay` 与电话的明天值相同则一并提前，否则只动 phoneDay | String |
| 维丝塔电话 | `chip_slot_expansion` | `gabriel.vistaPhoneDay` | String |

不提前：`pharma_mgr_intro_day`、发烧／哮喘等非电话剧情访客、以及无法确认为同一次电话预约的 `gabriel.nextDay`。
