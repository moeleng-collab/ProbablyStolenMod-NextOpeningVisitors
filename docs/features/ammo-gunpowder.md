# 弹药、火药、打印芯片与弹药盒

状态：**弹药制造已下线（默认关闭）**（2026-12-13，用户 t306u）。原版已提供 Ammo Reloading Press / `AMMO_RELOADING` 装填玩法；经营有方不再默认提供打印制造与货表注入。物品定义在模组启用期间仍登记，避免旧存档损坏。设计见 [弹药制造下线](../ammo-manufacturing-retire.md)，技术说明见 [技术手册](../technical/ammo-manufacturing-retire.md)。可编程 3D 打印机芯片配置改动不在本文范围。

物品内容仍随既有版本存在于源码与资源中；全局「弹药制造」开关保留在模组管理齿轮中，标签为「弹药制造（已下线）」等，**默认关闭**（配置键 `feature.AmmoManufacturing.v2`）。关闭后不注入货表、芯片不挂打印机配方；开启后恢复旧制造行为。用户于 2026-11-26 曾反馈弹药相关内容测试完毕；本次下线的游戏内验收仍待确认。

## 当前行为（下线后）

- **默认**：制造关闭。兼容登记 6 种弹药、火药、12 张芯片和 `ammo_case`（无打印配方 / 无货表补丁）。
- **手动开启「弹药制造」**：恢复下文「历史制造行为」中的打印配方、打印完成装填与货表注入。
- **原版**：`ammo_press` 装填链路不由本模组关闭或改写。若原版已占用同名 ID（如 `shotgun_ammo*`），本模组 `Add` 跳过并沿用原版定义。

## 历史制造行为（仅开关开启时）

本功能曾补齐原版缺失的 .45 AFP 与 12 号口径弹药，并让四种口径都可以用 3D 打印机芯片制造弹药。另有本模组自有物品 `ammo_case`（弹药盒 / Ammo Case），不是原版 `ammo_box`，也不走官方打包／拆包。不与模组制造机合并，也不改其配方。

### 物品

- 新弹药：`revolver_ammo` / `_p` / `_nl`（口径 45），`shotgun_ammo` / `_p` / `_nl`（口径 12）。售价 30 / 36 / 24，对齐原版 10 毫米档。类型 `AMMUNITION`；普通违禁 1、穿甲 2、非致命不标违禁。弹种标签为 `NORMAL_AMMO` / `ARMOR_PIERCING_AMMO` / `NON_LETHAL_AMMO`。显示名穿甲写「（穿甲）」，与原版 .22 SR 一致，不写「（穿甲弹）」。
- 材料：`gunpowder`（火药 / Gunpowder），类型 `MATERIAL`，售价 20。图标仍是设计师提供的 48×32 PNG，未改图。背包占位在 `CreateGunpowder` 里用官方 `SetShape` 锁成完整 3×2（`GridShapeBuilder.SetData` 六个 1，宽 3）。原因：官方 `SetSpriteAndShapeFromMod` 按每格中心像素是否不透明建形；当前图标在 LoadImage 翻转后，左上格中心（对应 PNG 约 (8,7)）是透明的，会少占一格。原版废金属 / 金属锭整张不透明，不受影响。游戏内占位仍为 untested，需用户再验收。
- 12 张芯片：`printer_chip_22_ammo`、`printer_chip_10_ammo`、`printer_chip_45_ammo`、`printer_chip_12_ammo` 及各自 `_p` / `_nl`。显示名「3D打印机芯片（x{0} …）」，`{0}` 为 15。售价统一 250（对齐原版 `printer_chip_22_mag`，设计未锁定售价时的选择）。工作量 35。芯片可重复使用，只消耗材料。完成一次打印会产出 **1 个新的 `ammo_case`**，盒内装有 15 件对应弹药；不会消耗玩家已有的空盒。倒空后的盒子可由玩家继续使用。
- 弹药盒：新 ID `ammo_case`，显示名「弹药盒 / Ammo Case」。图标为设计师提供的 48×48 PNG，未改图。背包占位在 `CreateAmmoCase` 里于 `SetSpriteAndShapeFromMod` 之后用官方 `SetShape` 锁成完整 3×3（九个 1，宽 3）。即便当前图在 LoadImage 翻转后九个格子中心都不透明，仍然锁形状，不依赖图标中心像素。打开时走官方 `DirectoryUtils.CreateInventoryWindow(5, 3)` + `SetContentWindow` + 官方 Machinery 窗口，容量 15。过滤条件：已拥有、`IsGameItemType("AMMUNITION")`，并排除原版 `AMMO_BOX_TAG` 与本模组 `ammo_case`，因此只能放入 1×1 弹药。不添加 `CONTAINER_TAG` / `BACKPACK_TAG` / `LOCKED_CONTAINER_TAG`，也不添加 `AMMO_BOX_TAG` / `AMMO_BOX_PACKAGED_TAG`，所以按官方嵌套规则应能放进其它容器。空盒 `unitValue = 1`，不加 `IGNORE_CHILD_VALUE`，未上锁子物品价值会加总。不把空盒加入商人、拾荒者、小偷或战利品货表。

### 打印配方

| 弹种 | 材料 | 金属打印模组 | CNC | 产出 |
| --- | --- | --- | --- | --- |
| 普通 | 1 `scrap_metal` + 1 `gunpowder` | 需要（内部标签 `Metal Printing Module`） | 不需要 | 1 个装满 15 件对应普通弹药的 `ammo_case` |
| 穿甲 | 1 `metal_ingot` + 1 `gunpowder` | 需要 | 不需要 | 1 个装满 15 件对应穿甲弹药的 `ammo_case` |
| 非致命 | 1 `printer_plastic` + 1 `gunpowder` | 不需要 | 不需要 | 1 个装满 15 件对应非致命弹药的 `ammo_case` |

盒内每件弹药仍是 1 个库存单位，与原版「少量 / a handful」一致。打印机通过官方 `GetFinishedItem` 新建盒子后再填入弹药，不消耗已有空盒。

### 获取途径

- 新弹药：下层枪匠 `CreateGunsmith` 对新口径普通弹各做 4 次 50% 掷骰，与原版对 .22 / 10 毫米普通弹的上架方式相同，而不是固定上 4 份。物证柜 `FillEvidence` 以 33% 幸运掷骰补齐全部 6 种新弹药。安保箱 `FillSecurity` 只补 12 号三种弹药（与原版只上 10 毫米安保弹药一致，左轮不属治安部制式）。不改开局包：枪械师开局只有 .22 枪与 .22 弹药。不改按口径售货的 `ll_gun_seller`（只卖 .22）或 `merc_gun_seller` / `ul_gun_seller`（只卖 10 毫米）。不改剧情性的 Unique / Wanted / Minor 赠弹。
- 弹药芯片：退休枪械商 `CreateRetiredGunsmith` 对话结束后，普通 / 穿甲 / 非致命芯片分别按 25 / 20 / 15 掷骰上架，对齐原版 10 毫米弹匣芯片那一档。不改 `RETIRED_GUNSMITH` 解锁礼包。
- 火药：退休枪械商必上 1 份，另有 50% 再上一份。拾荒 `AddScavGeneralStock` 与材料拾荒商 `AddScavMaterialStock`（标识 `scavGenericMaterialSeller`，显示名仍是拾荒者；这是设计口中「材料商人」的落地钩子，不是新 NPC）各按与原版材料相同的声望公式独立掷两次。小偷 `CreateThief` 与扒手 `CreatePettyThief` 按 `15% × GetBMRepStockMult()` 上赃物火药。

没有独立的对话结束官方钩子时，实现会包装已有 `Dialogue.endAction`（先跑原逻辑再追加），而不会覆盖原货表。空的 `ammo_case` 不会出现在上述任何货表里。

### 出售标签

原版枪械弹药买家只接受 `GunHelper.IsAmmunitionOfCaliber` 为真的物品（物品本身带 `AMMUNITION` 标签，再加上 `GUN_CALIBER_TAG` 或 `AMMO_BOX_CONTENT_CALIBER_TAG`）。`IsClientBuyingThisItem` 还会要求每一个未上锁子物品也被接受。`GetItemMiscValue` 会把未上锁子物品价值加总，除非带 `IGNORE_CHILD_VALUE`。因此：当盒内弹药为单一口径时，给盒子 `EnableTag("AMMUNITION")`，并用 `ModifyTag` 写入 `AMMO_BOX_CONTENT_CALIBER_TAG`；盒子保持未上锁，空盒价值仍为 1，由子物品加总售价。空盒或混装不同口径时去掉这两个标签，避免弹药买家把盒子当弹药买走。内容变化时更新标签。不调用 `AmmoBoxHelper.Package` / `Unpackage`，不上锁，不改名为官方打包名，也不使用 `TransferGameItemTypeFrom`。

### 本地化与资源

新字符串走本模组既有的 11 语言 `NormalizeLocale` 源码表（中、英、日、德、俄、法、西、波、巴葡、韩、意，未知回退英文），而不是官方 `Localization/*.csv`，以避免实机 locale code 与 `zh` / `ptBR` 归一化不一致。图标放在 `Textures/Items/{id}.png`，由官方加载器写入 `LoadedMod.Sprites`。未打包任何原版贴图。

### 功能开关与禁用（下线后）

「弹药制造」仍是模组管理齿轮里的一项全局开关，标签标明已下线，**默认关闭**，对所有存档生效。可在载入存档前于模组管理界面打开并应用以恢复旧制造。按 F8 不会打开该设置。

- **关闭（默认）**：仍登记兼容物品定义；芯片不挂 `PRINTER_CHIP_TAG` / 打印配方；打印产出与火药／弹药货表 Harmony 补丁直接返回。不会自动删除已经出现在存档里的物品。
- **开启**：按历史规则挂打印配方，打印机完成时把 15 发弹药装进新盒子，并保留火药／弹药获取与货表补丁。
- 登记在开关切换时会先注销再登记，以便芯片配方与开关一致。
- 整个模组 `OnDisable` 仍会退订 `OnModItemDirectoryInit` 并移除这 20 个 ID。卸载时不会自动清空玩家背包。

## 实现要点

- 登记：`ModHook.OnModItemDirectoryInit` + `ModItemDirectory.Add` + `ItemDirectory.CreateEmptyItem` + `SetSpriteAndShapeFromMod("nextopeningvisitors", id)`。
- 火药占位：`SetSpriteAndShapeFromMod` 之后显式 `SetShape`，锁成完整 3×2，不依赖图标中心像素。
- 弹药盒占位：同样在设完精灵后显式 `SetShape`，锁成完整 3×3。
- 弹药盒窗口：官方 `CreateInventoryWindow(5, 3)` + `SetContentWindow`；过滤与出售标签由 `AmmoCaseHelper` 在内容增删时更新。
- 芯片：仅制造开启时 `MachineProgressHelper.InitProgressSourceItem`（目标物品为 `ammo_case`、数量 1）与 `SetDualAdditionalRequiredItem`。打印完成时对 `GetFinishedItem` 做窄 Harmony postfix，把 15 件目标弹药装进新盒子。
- 库存补丁：窄 Harmony postfix，目标为上述具名方法；私有货箱填充方法按名字补丁，幸运掷骰和入箱调用原版 `LuckRoll` / `TryAdd`。不给空弹药盒加货表。
- 源码：`src/ammo/`。`build.py` 递归编译 `src/**/*.cs`。

## 验收

纯规则测试覆盖 ID、售价、标签、配方常量、11 语言、下线后默认关、兼容登记与制造钩子分离、配置键 v2。构建与官方扫描结果见[当前验证记录](../validation/current.md)。本次下线的游戏内验收（原版装填机仍可用、默认关无经营有方打印配方、旧存档物品仍有定义）仍为未测。
