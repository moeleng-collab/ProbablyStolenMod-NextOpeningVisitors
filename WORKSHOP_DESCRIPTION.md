# Probably Managed / 经营有方

**Version 1.8.2**  |  **Probably Stolen 0.46D**

## 中文介绍

**经营有方（Probably Managed）** 是《Probably Stolen》的综合功能模组，由 Next Opening: Suppliers & Odin 发展而来，在正式版 0.46D 上提供访客安排、风险预测、物品辅助、制造与柜台工具，以及夜间外出特性。

### 1.8.2 更新

- 新增「3D打印机芯片配置」：已配置过的芯片记入共享清单，在标题为「3D打印机」的窗口里通过「控制面板」选择配方。弹药制造芯片会按弹药种类区分显示，不再都显示为「弹药盒」。关闭该功能时，已登记芯片先退还到储藏区，储藏区满了再退到后柜台。
- 新增「污染物精准吸附」：拆开化学用品（普通）可额外得到重金属吸附剂和化学污染物吸附剂，用于对液体容器定向清除对应污染物。使用时不弹出信息窗。
- 新增「水壶滤芯直接替换」：可在原版水罐上直接换上新的滤芯，不必先取出旧芯。
- 新增「大罐梦尘与咖啡因含片」：成型机可批量制作 20 倍容量的大罐；官方「输出」仍是一份散片。大罐可双击拆成散片，不能再合成，也没有容器界面。
- 以上功能各有独立齿轮开关，默认开启；关闭后该功能不出现，原版行为保持不变。

### 开局特性：夜猫子（2 点）

- 夜间外出不限总次数，但每个地点每晚只能成功前往一次，次日恢复。
- 当晚重复地点会在地图上禁用并提示；访问记录随原生存档保存。
- 自动兼容其他 Mod 通过原生地点系统添加并使用原生旅行流程的夜间地点。
- 不绕过重伤、戒严、广场恐惧症休息期或地点事件等其他限制。

### 访客与电话

- 四位供货商与奥丁在下一次开店时优先到访，多个目标保持原有顺序。
- 合并同一联系人的普通订单、首次联系和免费样品预约，避免重复访客。此项与「电话文案改为下一次开店」固定开启，齿轮中无独立开关。
- 电话界面可一键清除目标联系人的冷却；已有预约的联系人自动跳过，不取消预约。
- 相关订单、首次联系、免费样品和奥丁对话统一显示“下一次开店”。

### 交易与调查

- 交易平板显示当前调查进度、当前案值、预计成交后案值及本次新增案值。
- 日终平板根据当前收尾人选择预测夜间案值、调查变化和次日调查进度，达到 100 时显示警示。
- 调查达到 100 后，王哥会自动来电提供付费清除服务；首次价格为 1000 现金，成功后下一价格按当前价格的 1.2 倍取整。
- 待处理报价随存档保存；拒绝、余额不足或失败不会扣款或涨价。清除只重置调查进度与案件状态，不清除案值或撤回既有调查流程。
- 收购交易平板可按「一键上货」，自动把合适商品摆上后柜台，默认总价不高于顾客预算，也可在齿轮中把上限调到高于预算 1%/5%/10%；不会自动出售，鉴定和改装客人不显示该按钮。不会从机器里取走物品。一键上货优先精确凑当前剩余预算／所选档位上限，找不到再按占格从大到小；工具箱内工具不会自动上货。精确搜索的候选与状态上限可在齿轮中调整，默认 96 / 5000；任一设为 0 可关闭精确搜索。
- 平板在「顾客预算」与「总计」下方显示利润：已买物品按实际买入价计成本，自制或没有买入价的按基础价值；买空瓶再自己灌水时，空瓶按买入价、水按基础价值。
- 右键物品可锁定或解锁出售；锁定按种类记在当前存档，一键上货会跳过，仍可手动摆放和出售。这是一键上货的附加功能，不另设齿轮开关。

### 物品与顾客辅助

- 物品高亮：绿色表示顾客需求，黄色表示赃物，红色表示违禁品；支持容器、垃圾桶和旋转物品。
- 武器定制与改造订单会高亮合适的基础武器和配件。打开可改装枪面板时，只高亮当前空槽能装的配件，已装满的槽不再提示。改造订单只高亮该订单武器能用的配件：先提示能满足基本需求的配件，达标后再提示其余可安装配件。
- 放大镜鉴定自动填入真实估值，但不自动提交；同时显示适用物品的真伪原因、逐项价值和荧光莓品质。
- 已鉴定荧光莓在物品格右上角显示品质标志：红叉发霉、紫叹号干瘪、黄减号普通、绿加号小果；未鉴定不显示。
- 放大镜可检测改造人并显示理由；改造体或通缉犯到店时直接显示身份、真名、改造等级与举报奖励，手动关闭后不重复弹出。

### 弹药、打印与芯片配置

- 新增 .45 AFP 与 12 号口径弹药（普通／穿甲／非致命），售价对齐原版 10 毫米弹药。
- 新增材料“火药”，可从退休枪械商、拾荒、材料拾荒者、小偷和扒手处获得。
- 四种口径共 12 张 3D 打印机芯片；完成一次打印会得到装满 15 发对应弹药的弹药盒。
- 新增“弹药盒”：背包占 3×3，打开后为 5×3、共 15 格的弹药专用格子；可以放进其他容器，也可以连同盒内弹药一起出售。普通商人不会出售空盒；打印直接产出装满的弹药盒。
- 「3D打印机芯片配置」把已配置过的芯片记入共享清单，不占用原版打印机芯片槽。在标题为「3D打印机」的配置窗中，通过「控制面板」选择当前配方；弹药制造芯片会按具体弹药种类显示（例如「弹药盒（.45 AFP弹药）」），以便区分。关闭该功能时，已登记芯片先退还到储藏区，储藏区满了再退到后柜台，不会放进原版芯片槽。

### 污染物精准吸附与水壶滤芯

- 拆开化学用品（普通）时，在原版产物之后额外得到重金属吸附剂和化学污染物吸附剂各一件。
- 将对应吸附剂用在液体容器上，可定向清除目标污染物；耐久不足时只清除一部分，不会透支耐久。没有目标组分或耐久不足时，行为保持不变，且不弹出信息窗。
- 「水壶滤芯直接替换」允许把合法滤芯直接装到已有滤芯的原版水罐上，旧滤芯会换下来。关闭该功能后，装芯恢复原版，必须先取出旧芯。

### 大罐梦尘与咖啡因含片

- 开启后，梦尘和咖啡因含片的成型机可批量制作大罐，容量为官方单份的 20 倍。官方「输出」仍是一份散片，不会改成大罐。
- 只为这两种成品提供大罐，没有其他大罐，也没有容器界面。
- 双击可将大罐拆成对应数量的散片；不能再把散片合成回大罐。空间不足时不会拆分。

### 普通背包升级

- 9 种普通背包可用金属锭进行三次独立尺寸升级；腰包依次为 3×3、6×6、8×8、10×10，其他背包各有独立尺寸表。提示中含「使用金属锭进行背包扩容」。
- 储藏区扩建套件可为这些背包增加页数，每套 +1 页，最多 5 页；所有页共享当前尺寸，先加页或先升尺寸结果一致。
- 尺寸等级、页数和页名按背包实例保存；关闭功能后，升级说明和升级入口都会消失，只禁止新升级，不删除既有升级。完全卸载前请备份存档。

### 1ml 滴管精准计量

- 双击滴管，或右键选择「使用」，打开精准计量窗口；整数滑条和数值输入均支持 1–1000 µl。
- 关闭窗口后仍按原版拖放操作：空滴管吸取，非空滴管挤出；单次转移不超过设定，也不超过来源余量或目标空间。
- 计量值按每支滴管随存档保存；tooltip 在不足 1ml 时显示具体 µl，满管显示 1 ml。5ml 滴管和其他容器不受影响。

### 设置与语言

- 在模组管理界面点本模组齿轮打开设置。共 22 项独立功能开关，默认全部开启，全局保存并对所有存档生效，可在该面板恢复默认或应用。载入存档前关闭某项并应用后，该功能的界面与行为不出现，原版行为保持不变。预约去重和电话文案固定开启。关掉「弹药制造」后不登记相关物品。设置只出现在该面板，按 F8 不再打开本模组设置。「锁定出售」从属于一键上货，不另设开关。
- 分组与开关标签如下。
- 访客与电话：供货商与奥丁下一次开店优先到访；电话联系人冷却一键清除；调查满值自动清除来电。
- 预测与物品高亮：交易案值与调查进度预测；夜间案值与调查进度预测；顾客需求物品高亮；治安盘查物品高亮；武器定制与改造物品高亮。
- 鉴定与身份提醒：放大镜自动填入真实估值；放大镜真伪、价值与品质详情；荧光莓鉴定后品质标志；放大镜改造人检测与理由；改造体与通缉犯到店提醒。
- 物品与制造：弹药制造；普通背包尺寸与页数升级；1ml 滴管精准计量；3D打印机芯片配置；污染物精准吸附；水壶滤芯直接替换；大罐梦尘与咖啡因含片。
- 交易与柜台：一键上货；交易利润栏。同组还可设置一键上货总价值上限，以及精确搜索候选上限与状态上限。
- 新增界面、电话、特性与提示支持全部 **11 种游戏语言**，未知语言回退英文。

### 兼容与安装

- 仅针对《Probably Stolen》正式版 **0.46D** 核对，不宣称适用于未测试的游戏版本。
- 清单 ID 为 **nextopeningvisitors**。请更新本创意工坊项目，不要新建重复项目。
- 若本地 *Mods* 文件夹中有相同 ID 的副本，加载时以本地副本为准。测试创意工坊订阅版前，请先移除或禁用该本地副本。
- 其他修改相同交易、日结、电话、调查、物品或客户规则的 Mod 可能改变补丁顺序，或使预测与真实结果不一致。测试高亮和鉴定前，建议停用功能重复的第三方 Mod 并重启。
- 升级、完全卸载或回滚前请备份存档。卸载不会自动恢复已经写入存档的预约、冷却、现金、罪案或背包升级等字段。

## English

**Probably Managed / 经营有方** is a gameplay mod for Probably Stolen, developed from Next Opening: Suppliers & Odin. On formal version 0.46D it adds visitor scheduling, risk forecasts, item assistance, manufacturing and counter tools, and a night-travel perk.

### 1.8.2 Update

- Added 3D Printer Chip Config: chips you have configured are stored in a shared registry. Choose a recipe from the Control Panel in a window titled "3D Printer". Ammo-manufacturing chips are labeled by cartridge type instead of all showing as "Ammo Case". Turning the feature off refunds registered chips to storage first, then to the back counter if storage is full.
- Added Selective Contaminant Adsorbent: dismantling Common Chemical Supplies also yields a heavy-metal adsorbent and a chemical-contaminant adsorbent, which can remove the matching contaminant from liquid containers. Use does not show an info popup.
- Added Pitcher Filter Swap: a new filter can be installed directly onto a vanilla water pitcher without first removing the old one.
- Added Large Jars of Dream Dust and Caffeine Tablets: the finisher can batch-produce large jars at 20 times the official unit volume. Official Output is still one loose unit. Double-click a large jar to split it into loose units. Jars cannot be recombined and have no container UI.
- Each of these features has its own gear toggle, on by default. Turning a toggle off hides that feature and leaves vanilla behavior.

### Starting Perk: Night Owl (2 points)

- Night travel has no nightly trip cap, but each location can be visited successfully only once per night and resets the next day.
- Repeat visits the same night are disabled on the map with a notice. Visit records are saved with the vanilla save.
- Automatically compatible with night locations other mods add through the native location system and native travel flow.
- Does not bypass injury, curfew, agoraphobia rest, location events, or other restrictions.

### Visitors and Phone

- The four suppliers and Odin are prioritized for the next opening, keeping their original order when several are queued.
- Duplicate ordinary orders, first-contact visits, and free-sample appointments for the same contact are merged, keeping the earliest. This and the next-opening phone wording are always on and have no gear toggles.
- The phone screen can clear a contact's cooldown in one click. Contacts with an existing appointment are skipped; appointments are not cancelled.
- Related order, first-contact, free-sample, and Odin lines show "next opening".

### Trade and Investigation

- The trade tablet shows current investigation progress, current crime value, estimated value after the deal, and the amount this deal would add.
- The end-of-day tablet forecasts night crime value, investigation change, and next-day investigation progress from the current closer, and warns at 100.
- When investigation reaches 100, Wang automatically calls with a paid cleanup offer. The first price is 1000 cash; after a success the next price is the current price times 1.2, rounded. Pending offers are saved with the store. Declining, insufficient cash, or failure does not charge or raise the price. Cleanup only resets investigation progress and case state; it does not clear crime value or unwind existing investigation flows.
- On a buying trade, One-click stocking can place suitable goods on the back counter. The official sale total is at or below the customer budget by default, or up to 1%/5%/10% above if chosen in the gear panel. It never sells automatically, and the button is hidden for appraisal and gunsmith customers. It will not take items out of machines. Stocking first tries an exact combination for the remaining cap, then falls back to larger occupied cells. Tools inside a toolbox are not stocked automatically. Exact-search candidate and state limits can be changed in the gear panel (defaults 96 / 5000; either value set to 0 turns exact search off).
- Below Customer Budget and Total, the tablet shows profit: purchased goods use the actual buy price as cost; crafted goods or items without a buy price use base value. If you buy an empty bottle and fill it yourself, the bottle uses the buy price and the water uses base value.
- Right-click an item to lock or unlock it for sale. Locks are recorded by item type in the current save. One-click stocking skips locked types; you can still place and sell them by hand. Lock-for-sale is a stocking add-on and has no extra toggle.

### Items and Customer Assistance

- Item highlights: green for customer demand, yellow for stolen goods, red for contraband, including containers, trash bins, and rotated items.
- Gunsmith and modification orders highlight suitable base weapons and attachments. On a modifiable gun panel, only attachments that fit the current empty slots are highlighted. For a modification order, only attachments that gun can use are highlighted: those that meet the basic need first, then other legal attachments.
- Magnifier appraisal fills in the true value automatically, but does not submit the deal. It also shows authenticity reasons, per-part values, and glowberry quality where they apply.
- Appraised glowberries show a quality mark in the top-right of the item cell: red X for moldy, purple exclamation for shriveled, yellow minus for ordinary, green plus for small fruit. Unappraised berries show no mark.
- The magnifier can detect augmented humans and show the reason. When an augmented or wanted customer arrives, their identity, real name, augmentation level, and report reward are shown; after you close the alert it does not pop up again.

### Ammo, Printing, and Chip Config

- Adds .45 AFP and 12-gauge ammunition (standard / AP / non-lethal), priced in line with official 10mm ammunition.
- Adds Gunpowder, which can be obtained from the retired gunsmith, scavenging, material scavengers, thieves, and pickpockets.
- Twelve 3D printer chips across the four calibers. A finished print yields an ammo case filled with 15 matching rounds.
- The Ammo Case occupies 3×3 in the backpack and opens to a 5×3, 15-cell ammo-only grid. It can go into other containers and can be sold together with the rounds inside. Ordinary traders do not sell empty cases; printing produces a filled case.
- 3D Printer Chip Config keeps configured chips in a shared registry and does not use the vanilla printer chip slot. In the configuration window titled "3D Printer", the Control Panel selects the current recipe. Ammo-manufacturing chips are labeled by cartridge (for example "Ammo Case (.45 AFP Ammunition)"). Turning the feature off refunds registered chips to storage first, then to the back counter if storage is full, never into the vanilla chip slot.

### Selective Contaminant Adsorbents and Pitcher Filters

- Dismantling Common Chemical Supplies also grants one heavy-metal adsorbent and one chemical-contaminant adsorbent after the vanilla outputs.
- Use the matching adsorbent on a liquid container to remove that contaminant. If durability is not enough, only part of it is removed and durability is not overspent. Missing targets and insufficient durability leave the container unchanged, and no info popup is shown.
- Pitcher Filter Swap lets a legal filter be installed directly onto a vanilla water pitcher that already has a filter; the old filter is swapped out. Turning the feature off restores vanilla installation, which requires removing the old filter first.

### Large Jars of Dream Dust and Caffeine Tablets

- When enabled, the Dream Dust and Caffeine Tablet finishers can batch-produce large jars at 20 times the official unit volume. Official Output remains one loose unit and is not changed to a jar.
- Large jars exist only for these two products. There are no other large jars and no container UI.
- Double-click a large jar to split it into the corresponding loose units. Loose units cannot be recombined into a jar. A split is not performed if there is not enough space.

### Ordinary Backpack Upgrades

- Nine ordinary backpacks have three distinct size upgrades using Metal Ingots. The Fanny Pack follows 3×3, 6×6, 8×8, then 10×10; every other backpack has its own size path. The tooltip includes "Use Metal Ingots to expand backpack size".
- Storage Bay Expansion Kits add one page to these backpacks per kit, up to five pages. All pages share the current size, and upgrading size or pages in either order gives the same result.
- Size level, pages, and tab names persist per backpack instance. Turning the feature off hides the upgrade info and upgrade actions and only blocks new upgrades; existing upgrades are not deleted. Back up the save before fully removing the mod.

### 1 ml Dropper Measurement

- Double-click the dropper or right-click Use to open the measurement window. Both the integer slider and numeric input support 1–1000 µl.
- Close the window and use the vanilla drag-and-drop flow: an empty dropper draws, while a non-empty one dispenses. Each transfer is limited by the selected dose, source remainder, and target free capacity.
- The dose persists per dropper in the save. Tooltips show exact µl below 1 ml and 1 ml when full. The 5 ml dropper and other containers are unchanged.

### Settings and Languages

- Open this mod's gear in the Modding management screen. There are 22 independent feature toggles, all on by default, saved globally for every save, with restore-defaults and apply in that panel. If you turn a feature off and apply before loading a save, that feature's UI and behavior do not appear, and vanilla behavior is preserved. Appointment deduplication and next-opening phone wording are always enabled. Turning Ammo manufacturing off prevents those items from being registered. Settings appear only in that panel; F8 no longer opens this mod's settings. Lock-for-sale belongs to one-click stocking and has no extra toggle.
- Groups and toggle labels:
- Visitors and phone: Prioritize suppliers and Odin next opening; One-click phone cooldown reset; Automatic evidence-cleanup calls.
- Forecasts and item highlights: Trade crime and investigation forecast; Nightly crime and investigation forecast; Customer-demand item highlights; Security-inspection item highlights; Gunsmith-order item highlights.
- Appraisal and identity: Automatic accurate appraisal values; Magnifier authenticity, value and quality details; Appraised glowberry quality markers; Magnifier augmented-human detection and reasons; Augmented and wanted customer arrival alerts.
- Items and manufacturing: Ammo manufacturing; Ordinary backpack size and page upgrades; 1 ml dropper precision measurement; 3D Printer Chip Config; Selective Contaminant Adsorbent; Pitcher Filter Swap; Large Jars of Dream Dust and Caffeine Tablets.
- Trade and counter: One-click stocking; Trade profit row. The same group also has the stocking value cap and the exact-search candidate and state limits.
- Added UI, phone text, perks, and notices support all **11 in-game languages**, with English fallback for unsupported languages.

### Compatibility and Install

- Checked only against formal **Probably Stolen 0.46D**. Compatibility with other game versions is not claimed.
- The manifest ID is **nextopeningvisitors**. Update this Workshop item; do not create a duplicate.
- A local copy in *Mods* with the same ID takes precedence over the Workshop subscription. Remove or disable that local copy before testing the subscribed Workshop build.
- Other mods that change the same trade, day-end, phone, investigation, item, or customer rules may alter patch order or make forecasts disagree with actual results. Before testing highlights and appraisal, consider disabling third-party mods that do the same work and restarting.
- Back up the save before upgrading, fully uninstalling, or rolling back. Uninstalling does not automatically restore appointments, cooldowns, cash, crime values, or backpack upgrades already written to the save.
