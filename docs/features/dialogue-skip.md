# 对话跳过

> **已移除（用户要求，t257u，2026-12-10）。** 用户认为原版空格推进对话已经够用，不需要本功能。模组加入的对话跳过代码、齿轮「访客与电话」开关（`ModFeature.DialogueSkip = 30`）及其各语言标签、规则测试均已删除；原版空格推进对话不变。下文记录的是**已移除的旧设计**，不是当前行为，请勿据此重新实现。


记录日期：2026-12-10（t255u）。原状态（已作废）：**设计已锁定，实现中／待验收**。

## 玩家可见行为

- **空格**（原版 `advance_dialogue`，默认 Space）：跳过当前正在展示的那一句，**马上显示下一句**（一次按键完成「跳过打字机 + 进入下一句」；若已在等手动继续，则直接下一句）。
- **回车**（`KeyCode.Return`／`KeypadEnter`）：**直接结束整段对话**（快进线性句并执行必要的 end／start 回调；到选项前停下，不替玩家选选项；最后一句则立即收尾）。
- 点击气泡／原有推进逻辑保留；功能关闭时完全回原版。

## 原版对照（已核实）

- 商店／电话：`StoreUIManager.Update` 在 `KeyBindHelper.GetKeyDown("advance_dialogue")` 时调用 `DialogUIManager.OnAdvancePressed` 与 `DialoguePhoneUIManager.OnAdvancePressed`。
- `advance_dialogue` 默认绑定 **Space**（`KeyBindHelper.Define(..., KeyCode.Space, ...)`）。
- 原版空格：打字机进行中时先 `SkipTypewriter`；若未开「自动下一条」，需再按一次才 `ContinueConversation`。本功能把「跳过当前句并马上下一句」合成一次空格。
- 选项：`OnAdvancePressed` 已在 `IsChoice()` 时不推进。本功能同样 **不在选项界面用空格／回车暗选选项**。
- 文本输入：`StoreUIManager.IsTyping()` 为真时不处理回车完成对话，避免打断输入框。

## 开关

- 齿轮「访客与电话」；中文「对话跳过」；`feature.DialogueSkip`；`ModFeature.DialogueSkip = 30`；**默认开启**。
- 关闭后：空格恢复原版两步推进；回车不再结束对话。

## 边界与假设

- 覆盖商店对话与电话对话；突袭 `DialogueHandler` 仍只用原版 advance 键，不在本需求扩大到战斗对话（避免误伤）。若用户要突袭也支持回车跳过，另开需求。
- 「完成对话」会沿 `nextDialogue` 快进并尽量执行每句的 end／start（与手动连按空格等价），遇到 `choices.Count > 0` 停止并显示选项。
- 依赖对话完成的交易／收尾：放在最后一句 `endAction` 的仍会在回车收尾时执行（对齐 `FinishConversationNow`）；放在未展示到的中间句上的回调会在快进中执行。

## 调试日志

- 开关应用。
- 空格：下一句／因选项或无对话跳过。
- 回车：完成／因选项停止／因输入中跳过／快进句数。

## 非目标

- 不改键位设置 UI；不自动选择对话选项；不升版本／打包／上传／提交。

## 验收要点

- 开关开：空格一句跳一句；回车结束线性对话；选项出现时两键都不代选。
- 开关关：空格回原版；回车无附加行为。
- 规则测试通过；游戏内待验收。
