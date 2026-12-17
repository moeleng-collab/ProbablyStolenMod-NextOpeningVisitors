# 双击上锁物资箱自动开锁

- 当前状态：**源码已实现**（2026-12-07）；**已破解空白钥匙卡扣次扩展：源码已实现，游戏内未验证（未验证）**（2026-12-15）；**修复：已破解卡存的指挥次数可开其他锁（2026-12-16）：源码已实现，游戏内未验证**；**完整游戏内验收未执行**
- 目标游戏：《Probably Stolen》`0.46D`
- 开关：`ModFeature.LockedCrateAutoUnlock`（齿轮「物品与制造」／「双击上锁物资箱自动开锁」，默认开启）。本扩展**不另开开关**；关闭该开关时，实体卡与已破解空白钥匙卡的双击开锁均不出现，保持原版双击。

## 动机

原版打开上锁物资箱需要把对应钥匙卡（或万能指挥卡）拖到箱子上；库存分散时很繁琐。玩家希望：双击**自己拥有**的上锁物资箱时，自动找卡并开箱。

扩展（2026-12-15）：已破解空白钥匙卡（`hacked_blank_keycard`）若已缓存了该箱所需锁种的次数，双击箱子应像消耗实体对应卡一样直接开箱，并按原版扣 1 次对应锁种次数，而不是整张毁掉这张已破解卡。

修复（2026-12-16）：用户反馈「在有指挥卡没有治安卡的时候双击治安箱无法消耗指挥卡次数打开」（截图中已破解卡存有 服务 5、医疗 6、工程 1、指挥 9，没有治安）。此前第 2 步只看已破解卡上**该箱锁种**的次数，已破解卡上存的指挥次数不会被用来开其他锁，双击因此不消耗指挥次数。原版把已破解卡拖到箱子上时，PickCharge 在该箱锁种没有次数时会改用存的 LOCK_ID_COMMAND 次数，且不弹确认。本次让双击也按原版这样处理。

## 原版机制（已核对 0.46D 反编译 / IL）

| 事实 | 证据 |
| --- | --- |
| 上锁物资箱带 `LOCKED_CONTAINER_TAG`，`LOCK_STATUS` 为 true 时仍锁着；`LOCK_ID` 存锁种 | `LockHelper.InitLockedContainerItem` |
| 锁种常量：`LOCK_ID_SEC/ENG/MED/SER/SUP/SCI`；指挥锁 `LOCK_ID_COMMAND` | `LockHelper` |
| `LockHelper.IsLockedContainer` **要求** `GeneralHelper.IsItemOwned`；`IsCurrentlyLocked` = 拥有且仍锁 | `LockHelper` |
| 「对应钥匙卡」按锁种：`sec_keycard`→SEC，`eng_keycard`→ENG，`med_keycard`→MED，`ser_keycard`→SER，`sup_keycard`→SUP，`sci_keycard`→SCI；`cmd_keycard`→`LOCK_ID_COMMAND` | `MiscItemDirectory` / `HackedKeycardHelper.KeycardLockIds` |
| 指挥卡可开任意锁：`CanOpenLock` 在 `keyLockId == LOCK_ID_COMMAND` 时恒 true | `LockHelper.CanOpenLock` |
| 实体卡消耗：`TryOpenLock` 先 `key.Destroy()` 再 `UnlockContainer(box)` | `LockHelper.TryOpenLock` |
| 已破解空白钥匙卡 id `hacked_blank_keycard`，标签 `HACKED_KEYCARD_TAG`；次数串标签 `HACKED_KEYCARD_CHARGES_STRING` | `HackedKeycardHelper` |
| 次数串格式：`LOCK_ID_*=N;...`（存档样例 `LOCK_ID_MED=2;LOCK_ID_SER=4;LOCK_ID_SEC=4`）；键是**锁种**不是卡 id | `GetAllCharges` / `AddCharges`；`save_25.es3` |
| 拖到上锁箱：`UseOn` → `UseOnLock`：`PickCharge` 选锁种 → `AddCharges(..., -1)` → `UnlockContainer`；**不** `Destroy` 已破解卡；某锁种次数归零只从串里删掉该项 | `HackedKeycardHelper.UseOnLock` |
| `PickCharge`：优先箱子自身 `LOCK_ID` 的次数且 `CanOpenLock`；否则若有 `LOCK_ID_COMMAND` 次数再试指挥锁 | 同名方法 |
| 赃物热度：`STOLEN_TAG` + `STOLEN_VALUE_INT`；读取 `StolenHelper.GetFoundChance` | `StolenHelper` |
| 双击物品走 `ItemMouseDoubleClickHandler.DoubleClickAction` → 开关容窗；**不会**自动耗卡开锁 | 同名类 |
| 确认框：`GenericConfirmationUIManager.OpenPanel(body, yes, no, onConfirm, onCancel)`；按钮文案常用 `LocHelper.GetLocalizedMainMenu("yes"/"no")` | `MachineFeedDispenser` 等 |

「自己拥有」= 官方 `GeneralHelper.IsItemOwned`；本功能只对 `LockHelper.IsCurrentlyLocked(crate)` 为真的箱子动手（因此非玩家箱子、已开箱、非上锁容器一律不拦截）。

「对应」= 箱子 `LOCK_ID` 与钥匙卡固定映射一致；指挥卡仅作**无对应实体卡且无已破解卡对应次数时**的后备，不是「对应钥匙卡」。

「违禁品箱」范围：与现有功能相同——玩家拥有且 `IsCurrentlyLocked` 的上锁容器（含各 `LOCK_ID_*` 的物资／补给类上锁箱）。已破解卡原版 `MayUseOn` / `UseOnLock` 也走同一套 `LockHelper` 锁种；本扩展不另扩 pastel／republic 等舰船锁。

## 行为规格

### 触发

- 功能开启时：玩家双击一件 `IsCurrentlyLocked` 的物品。
- 功能关闭、或不是当前上锁的己方物资箱：不拦截，保持原版双击（含大罐拆分等其它 Prefix）。

### 找卡范围

- 使用官方 `EmporiumEntry.GetAllOwnedItems()` 得到的已拥有物品列表。
- 跳过 `ITEM_BEHIND_LOCK_TAG`（仍锁在别的箱内、不可用）。
- 不把目标箱子自己当成卡。
- 实体 ACCESS 钥匙卡：上表 directory id。
- 已破解空白钥匙卡：`HackedKeycardHelper.IsHackedKeycard`（id `hacked_blank_keycard`）；用官方 `GetCharges(card, crateLockId)` 判断是否存有**该箱锁种**的次数。空白未破解卡、舰船 pastel/republic 卡等不参与。
- （2026-12-16）同一张已破解卡若没有该箱锁种的次数，再用 `GetCharges(card, "LOCK_ID_COMMAND")` 判断是否存有指挥次数；箱子本身是指挥锁时不另算，因为此时指挥次数就是该箱锁种次数。

### 优先级（已记录的决策）

修复前（2026-12-15 至 2026-12-16）的顺序见下；修复后在第 2 步之后、实体指挥卡之前插入新的第 3 步。

1. 若存在**对应实体钥匙卡**：立即 `LockHelper.TryOpenLock(card, crate, matchingLockId)` 消耗并开箱，**不弹窗**。多张时取 `GetAllOwnedItems` 中第一张。
2. 若无对应实体卡，但有已破解空白钥匙卡且 `GetCharges(card, crateLockId) > 0`：立即 `HackedKeycardHelper.UseOnLock(card, crate)`（原版扣该锁种 1 次并解锁），**不弹窗**。多张时取列表中第一张。仅指挥锁次数、而箱子不是指挥锁时：**不算**「所需钥匙」，不走本步（避免静默消耗万能次数）；此类情形继续看下一步。
3. 若以上都没有、但有实体 `cmd_keycard`：弹出官方确认框；确认后再 `TryOpenLock(..., LOCK_ID_COMMAND)`。多张指挥卡时：**赃物热度高的优先**；热度相同则更靠前的一张。
4. 若仍没有：不拦截，走原版双击。

修复后（2026-12-16 起，当前顺序）：

1. **对应实体钥匙卡**：不变，立即消耗并开箱，不弹窗。
2. **已破解空白钥匙卡上该箱锁种的次数**：不变，立即 UseOnLock，扣该锁种 1 次，不弹窗。
3. **已破解空白钥匙卡上存的指挥次数（箱子不是指挥锁时）**：新增。没有对应实体卡、也没有任何已破解卡存有该箱锁种次数，但有已破解卡存有 LOCK_ID_COMMAND 次数时，立即 HackedKeycardHelper.UseOnLock(card, crate)；原版 PickCharge 选中 LOCK_ID_COMMAND，扣指挥次数 1 次并解锁，已破解卡保留。**不弹窗**，与原版把已破解卡拖到箱子上时一致（UseOnLock 没有确认框）。多张时取列表中第一张。调用前再查一次 PickCharge，若它选中的不是 LOCK_ID_COMMAND 则不调用，避免扣到其他锁种。
4. **实体 cmd_keycard**：不变，弹官方确认框；确认后再 TryOpenLock(..., LOCK_ID_COMMAND)；多张时赃物热度高的优先，相同则更靠前。
5. 若仍没有：不拦截，走原版双击。

顺序理由：已存的对应锁种次数本来就直接开、不确认，存的指挥次数是同一张卡上的原版后备，也应直接开；放在实体指挥卡之前，是因为存的指挥次数只扣 1 次、卡还在，而实体指挥卡会被整张销毁，且原本在没有对应卡时才会用到。

影响：若同时有实体指挥卡和存有指挥次数的已破解卡（且没有对应实体卡、没有该锁种次数），以前会弹确认并消耗实体指挥卡；现在改为不弹窗、扣已破解卡上的指挥次数 1 次，实体指挥卡保留。只有实体指挥卡时，确认框照旧。

### 确认框

- 仅实体指挥卡后备路径出现；取消则不耗卡、不开箱。
- 文案说明将消耗指挥卡，并说明优先用热度更高的；不捏造具体热度数字或价格。
- 开关关闭时不得出现该弹窗。
- 已破解卡对应次数路径**不**弹窗（与对应实体卡一致）。
- （2026-12-16）已破解卡存的指挥次数开其他锁也**不**弹窗：原版拖已破解卡时 UseOnLock 直接扣次解锁，没有确认。

### 成功后

- 实体卡：开箱逻辑交给 `LockHelper.TryOpenLock` / `UnlockContainer`。
- 已破解卡：交给 `HackedKeycardHelper.UseOnLock`（内含音效、`AddCharges(-1)`、`UnlockContainer`、`Validate`）；次数归零不销毁整卡，与原版一致。
- 成功开锁后，若仍可访问，再调用官方 `ItemMouseDoubleClickHandler.current.OpenContentAction` 打开内容窗；失败则静默。

### 调试日志

- 经现有「调试日志」开关与 `DebugLog` 输出计划、锁种、实体对应卡／已破解可用卡／指挥卡数量、已破解扣次前后次数等；关闭调试开关时不输出这些行。
- （2026-12-16）增加已破解卡「存有指挥次数可开其他锁」的候选数量 hackedCommand；扣次日志增加 PickCharge 选中的锁种 picked 与实际统计的锁种 spentLock（指挥次数路径统计 LOCK_ID_COMMAND）。

## 非目标

- 不新增第二个齿轮开关。
- 不改变关闭本功能时的原版双击。
- ~~不在无对应实体卡、且已破解卡没有该锁种次数时，静默消耗已破解卡上的指挥锁次数。~~（2026-12-15 的限制，2026-12-16 按用户反馈取消：此时改为扣已破解卡上的指挥次数 1 次并开箱，不弹窗。）
- 不用已破解卡上其他锁种的次数（例如用医疗次数开治安箱）；只会扣该箱锁种次数或指挥次数。
- 不伪造战利品；不修改 Module Crafter；本轮不升版本、不打正式包、不上传。

## 空壳箱说明（沿用）

`CustomUIItemSpawner` 生成的上锁箱可能是未灌货空壳；真战利品箱来自 loot / `PreBuiltItemHelper`。无卡时 Prefix 放行原版双击；本模组不伪造 loot。

## 验收要点

1. 拥有对应钥匙卡时：双击上锁箱 → 卡消失、箱解锁，无弹窗。
2. 无对应实体卡、已破解卡存有该锁种次数：双击 → 箱解锁，该锁种次数 -1，已破解卡仍在，无弹窗。
3. 仅有指挥卡：双击 → 弹窗；取消无变化；确认后耗一张热度最高的指挥卡并开箱。
4. 对应实体卡与已破解次数都有：只用实体对应卡，不扣已破解次数。
5. 对应卡与指挥卡都有：只用对应卡，不弹窗、不耗指挥卡。
6. 无任何可用卡／次数：双击行为与关功能时相同。
7. 齿轮关闭本功能：双击与弹窗均不出现本逻辑（含已破解卡路径）。
8. 大罐双击拆分与其它物品双击仍正常。

9. （2026-12-16）无对应实体卡、已破解卡没有治安次数但有指挥次数：双击治安箱 → 箱解锁，指挥次数 -1，其他锁种次数不变，已破解卡仍在，无弹窗。其他非指挥锁同理。
10. （2026-12-16）已破解卡同时有该箱锁种次数和指挥次数：扣该箱锁种次数，不扣指挥次数。
11. （2026-12-16）只有实体指挥卡、已破解卡没有可用次数：仍弹确认框。

## 未在游戏内验证

### 已破解卡指挥次数开其他锁修复（未验证，2026-12-16）

- 尚未在游戏内实测验收要点 9–11。

### 已破解空白钥匙卡扣次扩展（未验证）

- 用户要求先标记为**未验证**（2026-12-15）。
- 尚未在游戏内实测：无实体对应卡时双击是否扣 HACKED_KEYCARD_CHARGES_STRING 对应锁种 1 次、整卡是否保留、与实体卡／指挥卡优先级是否一致。


- 本轮仅纯规则测试、编译与官方扫描；双击扣次、多卡并存、指挥锁箱子与已破解 `LOCK_ID_COMMAND` 次数等需进游戏确认。
