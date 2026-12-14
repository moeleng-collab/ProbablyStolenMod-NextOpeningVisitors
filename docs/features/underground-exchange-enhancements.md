# 地下交易所增强（无限兑换 · 垃圾桶提醒 · 清单直显）

- 当前状态：**源码已实现**（2026-12-09）；第 3 条于 2026-12-09 晚修正为同时识别交易所交付的回报（用户反馈：夜里放梦尘和工程卡，第二天桶里是工程箱和三个奥克莫希，垃圾桶没亮）。**完整游戏内验收未执行**（需完整退出游戏再进）。第 3 条于 2026-12-10 凌晨再次修正（用户 t244u 反馈仍没有高亮）：高亮原先只在拉起卷帘时判定，清晨（`storeState = MORNING`）拉卷帘之前不会亮；现改为清晨开始时和读入清晨存档时也判定。第 3 条于 2026-12-10 早上第三次修正（用户 t245u：看到边框了，但很不明显，要求完全和垃圾桶贴边，并有颜色慢慢变化的彩虹发光特效）：去掉按占格画的虚线矩形框，改为按垃圾桶精灵的不透明像素生成贴边轮廓线，外加柔和的外发光，颜色每 8 秒完整循环一次彩虹。
- 目标游戏：《Probably Stolen》`0.46D`
- 开关：`ModFeature.UndergroundExchangeEnhancements`（齿轮「交易与柜台」，默认开启）
- 配置键：`feature.UndergroundExchangeEnhancements`
- 相关技术手册：[地下交易所增强](../technical/underground-exchange-enhancements.md)
- 对应待办：`docs/todo.md` 第 2、3、4 条（用户归为一类，共用一个开关）

## 动机

原版地下交易所在保洁夜间结算时，每种交易条目每晚最多兑换 1 次；多放进去的可兑换物会在清扫时被销毁而拿不到对应回报。交易清单只挂在 `exchange_directive` 纸片上，垃圾桶本身不提示其中是否仍有可兑物品。本功能在**不改交易配方与优先级**的前提下：取消每晚次数上限、开店时高亮提醒垃圾桶内仍有可兑物、解锁后打开垃圾桶即可看到原版交易清单面板。

## 原版机制（0.46D，已核对）

| 事实 | 证据 |
| --- | --- |
| 兑换输入物来自 `EmporiumEntry.Instance.trashcan` 内子物品 | `ExchangeBarter.GetRequiredItems` |
| 每条 `ExchangeBarter.barterCounterPerNight` 默认 `1`；`CanAccept` 要求 `currentBarterCounter > 0` | `ExchangeBarter` |
| `ExchangeManager.HandleExchange` 按 priority 降序，对每条满足 `CanAccept` 的配方只 `Accept` 一次，并 `ModProgressReputation(75)` | `ExchangeManager.HandleExchange` |
| 夜间保洁：`isExchangeUnlocked && !BM_DISTRUSTED` 时 `Reset` → `HandleExchange` → `ClearTrash` → `TransferBuffer` | `PlayerStore.HandleJanitorial` |
| 解锁标志 `exchangeManager.isExchangeUnlocked`；Sawyer 日 1／日 25 对话或部分开局设为 true，并给予 `exchange_directive` | `StoreClientListStory` / `StoreClientManager` / `NewGameData` |
| `exchange_directive` 激活时 `ExchangeUIManager.OpenPanel`；面板里促销区按 `activePromotionalBarterIds` 显隐，常驻清单在 Unity 预制体中 | `MiscItemDirectory.ExchangeDirective` / `ExchangeUIManager` |
| 开店卷帘：`StoreShutterButton.OpenShutter` 触发 `ModHook.OnShutterOpenedEarly/Late` | `StoreShutterButton` / `ModHook` |
| 清晨：`PlayerStore.EndNight` 末尾 `storeState = MORNING`；随后 `EndOfDayUIManager` 自动 `SaveGame`，再调用 `StartOfDayUIManager.OpenUI` → `ModHook.OnWakingUpEarly/Late`。清晨读档走 `OnGameLoadedLate`，不触发醒来钩子 | `PlayerStore` / `EndOfDayUIManager` / `StartOfDayUIManager` |
| 垃圾桶为 `MiscItemDirectory.Trashcan`，内容窗为 10×10 格；`contentWindow.IsVisible()` 表示已打开 | `MiscItemDirectory` / `PixelWindow` |

## 行为规格

### 共用开关

- 名称：地下交易所增强 / Underground Exchange Enhancements。
- 默认开启。关闭后：兑换次数恢复原版每晚每条 1 次；不出现垃圾桶高亮；打开垃圾桶不会打开交易清单面板；其它模组功能不受影响。
- 用户将待办 2／3／4 归为一类，故**只用一个齿轮开关**，不拆成三项。

### 2. 不限制每日兑换次数

- 触发：原版仍只在保洁结算路径调用 `HandleExchange`（需已解锁且无 `BM_DISTRUSTED`）。
- 功能开启时：对排序后的每条配方，在仍满足「所需物品齐套」时**循环** `Accept`，直到无法再兑或触及安全上限；每成功一次仍按原版 `+75` 黑市进度声望。
- 功能关闭：完全走原版「每条每晚至多一次」。
- **不**改配方条件、优先级、促销池、奖励生成或 `ClearTrash`／`TransferBuffer` 顺序。
- 假设（已写入）：「放进去的所有东西都可按交易清单完成兑换」= 凡能凑齐一条配方所需的多套输入物，应全部兑完，而不是改写「不在清单上的物品也能兑」。不在清单上的物品仍留在桶内直至原版清扫逻辑处理。

### 3. 垃圾桶高亮提醒

- 触发（满足其一即判定），且地下交易所已解锁、本功能开启：
  1. **清晨开始**：`ModHook.OnWakingUpLate`（`StartOfDayUIManager.OpenUI`，夜间保洁兑换与 `TransferBuffer` 之后）。此时玩家还没拉卷帘，就能看到垃圾桶高亮。
  2. **读入清晨存档**：`ModHook.OnGameLoadedLate` 且 `storeState == MORNING`（夜里结算后自动存档，第二天读档属于这种情况）。
  3. **拉起卷帘**：`OnShutterOpenedLate`（保留原判定）。
- 日志证据（2026-12-09 23:14 会话）：23:17:02 记录 14 件交付物，23:17:03 醒来进入第 6 天，之后到 23:23 退出都没有判定日志，因为旧代码只在卷帘打开时判定。
- 条件（满足其一即高亮）：
  1. **交易所交付的回报仍在垃圾桶里**：夜间保洁 `TransferBuffer` 把 `itemsBuffer` 里的回报放进垃圾桶。模组在 `TransferBuffer` 前后各对垃圾桶内容（含嵌套）做一次快照，以 `GameItem.uniqueId` 识别：交付后新出现的物品，以及因堆叠而使数量增加的已有物品，记为「交易所交付物」。开店时只要其中任意一件仍在垃圾桶里就高亮。
  2. **未兑换的投入物仍在垃圾桶里**（例如保洁没有执行）：垃圾桶内存在至少一件能被**当前有效配方集**（常驻 `activeBarter` + 当日已激活促销）任一条 `BarterCondition.IsItemValid` 命中的物品。
- 不高亮：只剩与交易所无关的保留垃圾（`smuggler_bay_mod`、高危废料），除非那件东西本身就是交易所交付的（例如走私配方回报 `smuggler_bay_mod`，或回报堆叠进了已保留的同类物品）。
- 垃圾桶满导致回报被销毁（`TryAcceptAllOrDestroy`）的，不会进入垃圾桶，不记录。
- 持久化：交付记录以 `uniqueId` 列表写入本存档的 `ModHelper` mod data（键 `underground_exchange.delivered_unique_ids`，`PlayerStore.modData` 随存档保存）。日终流程在夜间结算之后自动 `SaveGame`，所以夜里结算后退出、第二天读档再开店，记录仍在。读档 `OnGameLoadedLate` 时重新载入；新开局清空。早于本次修复的旧存档没有记录，那一晚的交付不会补亮。
- 后续夜晚：再次 `TransferBuffer` 时，仍留在桶里的旧交付记录保留，已被清扫销毁的丢弃，再加入本次新交付。
- 结果：垃圾桶本体出现贴边的彩虹轮廓发光（独立于顾客需求／盘查高亮，不改 `DemandHighlightUI` 行为）。
- 消失：玩家**打开**垃圾桶内容窗（`trashcan.contentWindow.IsVisible()` 由 false 变为 true）后清除，并记为“本清晨已查看”。同一清晨随后拉起卷帘不会再亮；下一个清晨重新按条件判定。只看“当前是否可见”会有风险：若内容窗在玩家没打开时就报可见，会每帧清掉高亮，因此改为只认关闭→打开的变化；商店刚出现后的第一次采样只记录状态。
- 旧边框问题（t245u）：旧边框按垃圾桶的占格形状（实心 6×9，96×144 像素）画矩形，左右竖边每格内缩，所以是断开的虚线；而垃圾桶精灵四周有透明留白（左 6、上 7、右 7、下 6 像素），矩形框因此离垃圾桶画面有明显间隙；颜色固定为浅蓝。
- 新的视觉（2026-12-10，t245u）：
  - **贴边轮廓线**：一条清晰的彩色线，紧贴垃圾桶画面的外轮廓，包括左上方斜切的盖子边缘和右下方斜切的侧面，不再是矩形。
  - **外发光**：轮廓线外侧有一圈柔和光晕，向外约 5 个精灵像素逐渐变淡；垃圾桶四周的透明留白至少 6 像素，光晕不会被裁掉。
  - **彩虹变色**：轮廓线与光晕同色，色相随时间缓慢连续变化，**每 8 秒完整循环一次**彩虹，不闪烁。
  - 发光层放在垃圾桶精灵节点（`background`）的正后方，所以垃圾桶画面本身不会被染色；轮廓线和光晕都在轮廓之外，仍然可见。
  - 像素风：发光贴图使用点采样（Point），轮廓线保持清晰的像素阶梯。
- 轮廓的来源：运行时读取垃圾桶当前精灵的 alpha 通道生成（alpha > 16 视为画面部分；图集留白的 alpha 为 3，视为透明）。透明像素中，离最近画面像素不超过 1.5 像素（含斜对角相邻）的是轮廓线；再往外到 5.5 像素之间按距离衰减为光晕；画面内部和光晕之外全透明。生成的是白色＋透明度蒙版，颜色由节点颜色逐帧着色。贴图不可读时，经 RenderTexture 拷贝后再读取。**不打包原版垃圾桶贴图**。精灵变化（例如垃圾桶满度换图）时重新生成。
- 对齐：发光节点挂在 `rotator` 下（与精灵节点 `background` 同级），完整复制 `background` 的锚点、轴心、尺寸、位置、缩放和旋转，蒙版精灵与原精灵使用相同的矩形尺寸、轴心和 pixels-per-unit，因此与画面逐像素对齐；节点被场景销毁后会重建。
- 诊断日志（状态变化时各记一次，不逐帧）：`Trash exchange highlight (morning started / save loaded in morning / shutter opened): pending=…, inputs=…, exchangeDeliveries=….`；`Trash exchange highlight cleared: …`；`Trash exchange highlight shown: silhouette glow, sprite=…, rect=…, alpha=readable/rendertexture, opaque=…, line=…, glow=…, spriteNodeSize=…, behindSprite=yes/no, rotator=active/inactive, cycle=8s.`；`Trash exchange highlight hidden: <原因>.`（旧的 `frame shown: edges=…` 已不再输出）。
- 调试日志开关（t246u，2026-12-10）：上述诊断日志改为经 `DebugLog.Log` 写出，带 `[debug] ` 前缀，仅在齿轮「调试」分组的「调试日志」开关（默认开启）开启时写入；失败警告不受影响。视觉效果不变。见 [调试日志开关](debug-logging.md)。
- 关闭功能或未解锁：不显示、立即清理。

### 4. 垃圾桶直接显示交易清单

- 条件：本功能开启 **且** `isExchangeUnlocked == true`（用户追加约束）。
- 行为：打开垃圾桶内容窗时，调用原版 `ExchangeUIManager.Instance.OpenPanel(...)`，复用原版清单／促销面板，不自绘第二套清单。
- 关闭垃圾桶内容窗时：若本次清单是由本功能打开的，则 `ClosePanel`，避免面板悬空；不强制关闭玩家自行用 `exchange_directive` 打开的面板（以「是否由本功能打开」标记区分）。
- 未解锁或关闭功能：打开垃圾桶不触碰 `ExchangeUIManager`。

### 非目标

- 不改保洁是否雇佣、不改 `BM_DISTRUSTED` 封锁、不改配方表与促销抽选。
- 不打包原版贴图、不改 Module Crafter、不升版本／不上传 Workshop／不提交 git。
- 不恢复已取消的化学家废料提炼。

## 验收要点（游戏内，需完整退出再进）

- [ ] 开关默认开；关闭后兑换／高亮／桶上清单均回原版。
- [ ] 解锁后：桶内放够多套同配方输入，一夜后得到多套回报（而非只兑一套）。
- [ ] 未解锁：桶上不出现清单面板；开店不因桶内物品误亮。
- [ ] 解锁且桶内有可兑物：开店后垃圾桶高亮；打开桶后高亮消失。
- [ ] 解锁且夜间交易所把回报放进桶（如工程箱）：第二天清晨（还没拉卷帘）垃圾桶本体出现贴边的彩虹轮廓发光：轮廓线紧贴画面外轮廓（含左上斜盖和右下斜边），外侧有柔和光晕，颜色约 8 秒缓慢循环一次彩虹；打开桶后消失；之后拉卷帘不再亮。
- [ ] 日志出现 `Trash exchange highlight (morning started)` 且 `exchangeDeliveries=True`，随后 `Trash exchange highlight shown: silhouette glow …`。
- [ ] 夜里结算后退出游戏、第二天读档再开店：交付的回报仍让垃圾桶高亮。
- [ ] 桶里只剩与交易所无关的保留垃圾（`smuggler_bay_mod`、高危废料）且没有交付：不高亮。
- [ ] 打开桶可见原版交易清单面板；关桶后面板随之关闭（本功能打开的那次）。