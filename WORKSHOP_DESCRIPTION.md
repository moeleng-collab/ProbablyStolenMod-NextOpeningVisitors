# Probably Managed / 经营有方

**Version 1.7.5**  |  **Probably Stolen 0.46D**

### 1.7.5 更新

- 修复右键「锁定出售／解锁出售」不显示：改用独立原生单行窗口，稳定显示在整个官方右键菜单下方，并随官方菜单同步关闭。
- 保留官方「固定」及其他已有按钮，不再扩展、移动或替换官方右键网格。
- 锁定仍按商品种类保存在当前存档；一键上货跳过已锁定种类，仍可手动摆放和出售，不新增开关。
- 物品高亮外轮廓改为沿实际占格绘制，改善细长、旋转和异形物品的贴合。

## 中文介绍

**集访客安排、风险预测、物品辅助与夜间外出于一体的综合功能 Mod。**

### 开局特性：夜猫子（2 点）

- 夜间外出不限总次数，但每个地点每晚只能成功前往一次，次日恢复。
- 当晚重复地点会在地图上禁用并提示；访问记录随原生存档保存。
- 自动兼容其他 Mod 通过原生地点系统添加并使用原生旅行流程的夜间地点。
- 不绕过重伤、戒严、广场恐惧症休息期或地点事件等其他限制。

### 访客与电话

- 四位供货商与奥丁在下一次开店时优先到访，多个目标保持原有顺序。
- 合并同一联系人的普通订单、首次联系和免费样品预约，避免重复访客。
- 电话界面可一键清除目标联系人的冷却；已有预约的联系人自动跳过，不取消预约。
- 相关订单、首次联系、免费样品和奥丁对话统一显示“下一次开店”。

### 交易与调查

- 交易平板显示当前调查进度、当前案值、预计成交后案值及本次新增案值。
- 日终平板根据当前收尾人选择预测夜间案值、调查变化和次日调查进度，达到 100 时显示警示。
- 调查达到 100 后，王哥会自动来电提供付费清除服务；首次价格为 1000 现金，成功后下一价格按当前价格的 1.2 倍取整。
- 待处理报价随存档保存；拒绝、余额不足或失败不会扣款或涨价。清除只重置调查进度与案件状态，不清除案值或撤回既有调查流程。
- 收购交易平板可按「一键上货」，自动把合适商品摆上后柜台，默认总价不高于顾客预算，也可在齿轮中把上限调到高于预算 1%/5%/10%；不会自动出售，鉴定和改装客人不显示该按钮。不会从机器里取走物品。
- 平板在「顾客预算」与「总计」下方显示利润：已买物品按实际买入价计成本，自制或没有买入价的按基础价值；买空瓶再自己灌水时，空瓶按买入价、水按基础价值。
- 右键物品可锁定或解锁出售；锁定按种类记在当前存档，一键上货会跳过，仍可手动摆放和出售。

### 物品与顾客辅助

- 物品高亮：绿色表示顾客需求，黄色表示赃物，红色表示违禁品；支持容器、垃圾桶和旋转物品。
- 武器定制与改造订单会高亮合适的基础武器和配件。打开可改装枪面板时，只高亮当前空槽能装的配件，已装满的槽不再提示。改造订单只高亮该订单武器能用的配件：先提示能满足基本需求的配件，达标后再提示其余可安装配件。
- 放大镜鉴定自动填入真实估值，但不自动提交；同时显示适用物品的真伪原因、逐项价值和荧光莓品质。
- 已鉴定荧光莓在物品格右上角显示品质标志：红叉发霉、紫叹号干瘪、黄减号普通、绿加号小果；未鉴定不显示。
- 放大镜可检测改造人并显示理由；改造体或通缉犯到店时直接显示身份、真名、改造等级与举报奖励，手动关闭后不重复弹出。

### 弹药与打印

- 新增 .45 AFP 与 12 号口径弹药（普通／穿甲／非致命），售价对齐原版 10 毫米弹药。
- 新增材料“火药”，可从退休枪械商、拾荒、材料拾荒者、小偷和扒手处获得。
- 四种口径共 12 张 3D 打印机芯片；完成一次打印会得到装满 15 发对应弹药的弹药盒。
- 新增“弹药盒”：背包占 3×3，打开后为 5×3、共 15 格的弹药专用格子；可以放进其他容器，也可以连同盒内弹药一起出售。普通商人不会出售空盒；打印直接产出装满的弹药盒。

### 设置与语言

- 在模组管理界面点齿轮打开设置：16 项功能（含「弹药制造」「一键上货」和「交易利润栏」）可独立开关，设置全局保存并对所有存档生效；预约去重和电话文案固定开启。关掉「弹药制造」后不会登记相关物品。可使用官方「恢复默认设置」和「应用」。设置只出现在该面板，按 F8 不再打开本模组设置。「锁定出售」是一键上货的附加功能，不另设开关。
- 新增界面、电话、特性与提示支持游戏内 **11 种语言**，未支持的语言回退为英文。

---

## English Description

**Version 1.7.5**  |  **Probably Stolen 0.46D**

### 1.7.5 Update

- Fixed Lock for sale / Unlock for sale missing from the item context menu. It now uses a standalone native single-row window below the official menu and closes with it.
- Preserves Pin and all existing buttons; the official context grid is no longer expanded, moved, or replaced.
- Locks still persist per item type in the current save. One-click stocking skips locked types, while manual placement and selling remain unchanged. No extra toggle.
- Item highlight outlines now follow occupied cells for a better fit on long, rotated, and irregular items.

**An all-in-one mod for visitor scheduling, risk forecasts, item assistance, and nightly outings.**

### Night Owl — 2-Point Starting Perk

- Unlimited total nightly outings, but each location can only be visited successfully once per night, resetting the next day.
- Repeated locations are disabled on the map with a notice; visit history uses the native save data.
- Automatically supports third-party locations registered through the native location system and travel flow.
- Serious wounds, crackdowns, Agoraphobia rest, location events, and other restrictions still apply.

### Visitors and Phone

- All four suppliers and Odin arrive first at your next opening while preserving their relative order.
- Regular orders, first-contact visits, and free-sample appointments are deduplicated per contact.
- Clear target phone cooldowns with one click; contacts with pending appointments are skipped and appointments are preserved.
- Supplier orders, introductions, free samples, and Odin's dialogue consistently refer to your next opening.

### Trade and Investigation

- The negotiation tablet shows current investigation progress, current crime value, projected post-sale value, and the added amount.
- The end-of-day tablet forecasts nightly crime value, investigation changes, and next-day progress based on the selected fixer, with a warning at 100.
- At 100 investigation, Wild automatically calls with a paid cleanup offer. The first cleanup costs 1000 cash; each success raises the next price to 1.2 times the current price, rounded.
- Pending offers persist with the save. Declining, insufficient cash, and failures never charge you or raise the price. Cleanup resets investigation progress and case state only; it does not erase crime values or reverse existing investigation processes.
- On buying trades, One-click stocking places suitable items on the back counter. The stocked total stays at or below the customer's budget by default, or you can raise the cap to 1%/5%/10% above budget in the gear panel. It never auto-sells, and the button is hidden for appraisal and gunsmith visitors. It will not take items out of machines.
- A Profit row appears under the customer budget and sale total. Bought items use the price you paid; self-made items or items with no purchase price use base value. If you bought an empty bottle and filled it yourself, the empty bottle is costed at the paid price and the water at base value.
- Right-click an item to lock or unlock it for sale. Locks are stored per item type in the current save; one-click stocking skips locked types, but you can still place and sell them by hand.

### Item and Visitor Assistance

- Item highlights: green for customer demand, yellow for stolen goods, and red for contraband, including containers, trash, and rotated items.
- Weapon customization and modification orders highlight compatible base weapons and parts. Opening a moddable gun panel highlights parts that fit currently empty slots, and filled slots no longer show matching parts. For gunsmith modification orders, only parts usable on the current order gun are highlighted: first the parts that meet basic requirements, then other compatible parts after those are met.
- The magnifier fills accurate appraisal values without submitting, and shows applicable authenticity reasons, value breakdowns, and Glowberry quality.
- Appraised Glowberries show a corner marker: red cross for moldy, purple exclamation for shriveled, yellow minus for normal, and green plus for small. Unappraised berries show none.
- Detect augmented humans with the magnifier and see the reason. Augmented or wanted visitors trigger identity, real-name, augmentation-tier, and bounty alerts; dismissed alerts do not reopen for that visitor.

### Ammunition and Printing

- Adds .45 AFP and 12-gauge ammunition (standard, AP, and non-lethal), priced like official 10mm ammo.
- Adds Gunpowder, available from the retired gun merchant, scavenging, material scavengers, thieves, and pickpockets.
- 12 3D-printer chips cover all four calibers; each print job produces a filled Ammo Case containing 15 rounds of that type.
- New Ammo Case: occupies a 3×3 inventory space and opens to a 5×3, 15-slot ammo-only grid. It can be placed inside other containers and sold with its contents. Ordinary merchants do not sell empty cases; printing produces a filled case.

### Settings and Languages

- Open this mod's gear in the Modding management screen for 16 independent feature toggles, including Ammo manufacturing, One-click stocking, and the Profit row. Settings are saved globally for all saves and can be restored to defaults or applied there. Appointment deduplication and phone dialogue are always enabled. Turning Ammo manufacturing off prevents those items from being registered. Settings appear only in that panel; F8 no longer opens this mod's settings. Lock-for-sale is a stocking add-on and has no extra toggle.
- Added UI, phone text, perks, and notices support all **11 in-game languages**, with English fallback for unsupported languages.
