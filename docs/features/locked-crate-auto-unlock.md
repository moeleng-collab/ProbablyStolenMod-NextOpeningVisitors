# 双击上锁物资箱自动开锁

- 当前状态：**源码已实现**（2026-12-07）；纯规则与编译／官方扫描待本轮验证；**完整游戏内验收未执行**
- 目标游戏：《Probably Stolen》`0.46D`
- 开关：`ModFeature.LockedCrateAutoUnlock`（齿轮「物品与制造」，默认开启）

## 动机

原版打开上锁物资箱需要把对应钥匙卡（或万能指挥卡）拖到箱子上；库存分散时很繁琐。玩家希望：双击**自己拥有**的上锁物资箱时，自动找卡并开箱。

## 原版机制（已核对 0.46D 反编译）

| 事实 | 证据 |
| --- | --- |
| 上锁物资箱带 `LOCKED_CONTAINER_TAG`，`LOCK_STATUS` 为 true 时仍锁着；`LOCK_ID` 存锁种 | `LockHelper.InitLockedContainerItem` |
| 锁种常量：`LOCK_ID_SEC/ENG/MED/SER/SUP/SCI`；指挥锁 `LOCK_ID_COMMAND` | `LockHelper` |
| `LockHelper.IsLockedContainer` **要求** `GeneralHelper.IsItemOwned`；`IsCurrentlyLocked` = 拥有且仍锁 | `LockHelper` |
| 「对应钥匙卡」按锁种：`sec_keycard`→SEC，`eng_keycard`→ENG，`med_keycard`→MED，`ser_keycard`→SER，`sup_keycard`→SUP，`sci_keycard`→SCI；`cmd_keycard`→`LOCK_ID_COMMAND` | `MiscItemDirectory` |
| 指挥卡可开任意锁：`CanOpenLock` 在 `keyLockId == LOCK_ID_COMMAND` 时恒 true | `LockHelper.CanOpenLock` |
| 原版消耗顺序：`TryOpenLock` 先 `key.Destroy()` 再 `UnlockContainer(box)` | `LockHelper.TryOpenLock` |
| 赃物热度：`STOLEN_TAG` + `STOLEN_VALUE_INT`；读取 `StolenHelper.GetFoundChance` | `StolenHelper` |
| 双击物品走 `ItemMouseDoubleClickHandler.DoubleClickAction` → 开关容窗；**不会**自动耗卡开锁 | 同名类 |
| 确认框：`GenericConfirmationUIManager.OpenPanel(body, yes, no, onConfirm, onCancel)`；按钮文案常用 `LocHelper.GetLocalizedMainMenu("yes"/"no")` | `MachineFeedDispenser` 等 |

「自己拥有」= 官方 `GeneralHelper.IsItemOwned`；本功能只对 `LockHelper.IsCurrentlyLocked(crate)` 为真的箱子动手（因此非玩家箱子、已开箱、非上锁容器一律不拦截）。

「对应」= 箱子 `LOCK_ID` 与钥匙卡固定映射一致；指挥卡仅作**无对应卡时**的后备，不是「对应钥匙卡」。

## 行为规格

### 触发

- 功能开启时：玩家双击一件 `IsCurrentlyLocked` 的物品。
- 功能关闭、或不是当前上锁的己方物资箱：不拦截，保持原版双击（含大罐拆分等其它 Prefix）。

### 找卡范围

- 使用官方 `EmporiumEntry.GetAllOwnedItems()` 得到的已拥有物品列表。
- 跳过 `ITEM_BEHIND_LOCK_TAG`（仍锁在别的箱内、不可用）。
- 不把目标箱子自己当成卡。
- 仅识别上表 ACCESS 钥匙卡 ID；空白卡、舰船 pastel/republic 卡等不参与。

### 优先级

1. 若存在**对应**钥匙卡：立即按原版 `LockHelper.TryOpenLock(card, crate, matchingLockId)` 消耗并开箱，**不弹窗**。多张对应卡时取列表中的第一张（`GetAllOwnedItems` 稳定遍历序）。
2. 若无对应卡、但有 `cmd_keycard`：弹出官方确认框；确认后再 `TryOpenLock(..., LOCK_ID_COMMAND)`。多张指挥卡时：**赃物热度（`STOLEN_VALUE_INT`，无赃物标签视为 0）高的优先**；热度相同则取列表中更靠前的一张。
3. 若两种都没有：不拦截，走原版双击。

### 确认框

- 仅指挥卡后备路径出现；取消则不耗卡、不开箱。
- 文案说明将消耗指挥卡，并说明优先用热度更高的；不捏造具体热度数字或价格。
- 开关关闭时不得出现该弹窗。

### 成功后

- 开箱逻辑完全交给 `LockHelper.TryOpenLock` / `UnlockContainer`（含音效、拆封表现、子物解锁等）。
- 成功开锁后，若仍可访问，再调用官方 `ItemMouseDoubleClickHandler.current.OpenContentAction` 打开内容窗（双击「打开」的语义）；失败则静默（箱子至少已按原版解锁）。

### 失败与边界

- `TryOpenLock` 在锁种不匹配时只播负面音、不毁卡；本功能在调用前已选对锁种，正常不应走到该分支。
- 已开箱 / 非上锁容器：不拦截。
- 大罐梦尘等其它双击 Prefix：本功能只认当前上锁物资箱，不认大罐 ID，互不抢夺。

### 非目标

- 不自动开非玩家箱子、不改原版拖卡开锁、不新增破拆／骇入、不改钥匙卡生成与经济。
- 不开始无关的废品场／盗贼／地下／走私活钩子。


## 已知限制：调试 Item Spawner 生成的上锁箱

玩家用官方调试「Item Spawner」（`CustomUIItemSpawner`，F8/调试面板一类入口）生成的 `sec_box` / `med_box` / `eng_box` / `evidence_box` / `service_box` 等，会表现出：**双击不解锁也能打开空容器窗**。这不是本功能的开窗 bug，也不是「有战利品被藏住」，原因如下（0.46D 原版）：

1. **生成路径不灌战利品**：调试生成走 `DirectoryMaster.Item(id)`（见 `CustomUIItemSpawner.Spawn`），目录工厂（如 `ContainerItemDirectory.SecLootBox`）只调用 `LockHelper.InitLockedContainerItem`——打上 `LOCKED_CONTAINER_TAG` / `LOCK_STATUS=true` / 锁种，并挂一个**空**库存窗。真正带货的路径是 `PreBuiltItemHelper.CreateLootCrate`（`loot_crate_*` → `ItemSpawner.Spawn` / 战利品表），会先填物品再 `LockUpContainer`；这些 `loot_crate_*` **不在** DirectoryMaster 的 GameItem 目录里，调试生成器列表里通常选不到。
2. **未走 `LockUpContainer`**：`InitLockedContainerItem` 不调用 `LockUpContainer`，因此 `contentWindow.isLocked` 仍为默认 `false`。原版 `PixelWindow.Show` 在 `isLocked` 时会直接 return、不开窗；但 spawner 箱未置位，故原版 `DoubleClickAction` → `OpenContentAction` 仍能把空窗打开，尽管 `LOCK_STATUS` 仍为 true。
3. **本模组无卡时不拦截**：无对应钥匙卡且无指挥卡时，`SelectUnlockPlan` → `None`，Prefix 放行原版双击；我们**不会**在未成功 `UnlockContainer` 时调用 `OpenContentAction`。关功能时现象相同。
4. **解锁后仍空**：对这类 spawner 空壳，即使用卡（本功能或原版拖卡）成功解锁，`UnlockContainer` → `PreBuiltItemHelper.TryRefillForBetterLuck` 也只对带 `LOOT_CRATE_ID_STRING` 的真战利品箱生效；Directory 空壳没有该标签，**不会**凭空补货。本模组故意不伪造战利品。

验收请用自然掉落 / 供货 / `ItemSpawner.Spawn("loot_crate_…")` 等会走 PreBuilt 填充的箱子，而不是调试生成的空壳。

## 验收要点

1. 拥有对应钥匙卡时：双击上锁箱 → 卡消失、箱解锁，无弹窗。
2. 仅有指挥卡：双击 → 弹窗；取消无变化；确认后耗一张热度最高的指挥卡并开箱。
3. 对应卡与指挥卡都有：只用对应卡，不弹窗、不耗指挥卡。
4. 无任何可用卡：双击行为与关功能时相同。
5. 齿轮关闭本功能：双击与弹窗均不出现本逻辑。
6. 大罐双击拆分与其它物品双击仍正常。

