# 3D 打印机周期回调可发现性兼容（2026-12-17）

## 现象

第三方模组若检查 onCycleEndSlotItemFunc 调用列表里是否仍有原版 MachinePrinter 周期回调，则在经营有方附着打印机后会失败（例如升级工具无效、物品进输入栏）。与芯片配置开关无关。

## 原因

旧 Attach 将 onCycleEndSlotItemFunc 整段替换为 OnWrappedCycle，原版回调不在调用列表上。

## 修复

1. Attach **不再替换**周期委托（仍附着 mayAdd / 指向等）；原版或第三方包装留在列表上可被发现。
2. 用 Harmony 前缀挂在原版 Printer 闭包周期方法上（0.46D 字面目标 MachinePrinter+<>c__DisplayClass27_0 / <Printer>b__4）：免放置功能需接管时 RunFeatureCycle 并跳过原版；否则放行，只执行一次。
3. 不引用第三方类型/程序集/ID。卸载第三方后列表为原版回调，前缀仍只作用于 MachinePrinter 闭包，本功能不坏。
4. 官方扫描：Refused: False，Capabilities: none（不用 AccessTools.Method/Field 作用在计算类型上）。

## 验证

- python build.py --no-install、
un_tests.py（6092）、
un_scan.py 通过。
- 未安装到 Mods\（游戏侧 DLL 仍为旧哈希）。
- 游戏内升级工具 / 芯片配置开闭 / 卸载第三方后回归：**未实测**。

## 2026-12-17 芯片配置在生产线升级后失效

升级工具恢复后，已升级的 3D 打印机芯片配置不生效。原因：不再替换 `onCycleEndSlotItemFunc` 后，升级过的打印机周期入口是生产线包装。芯片槽为空时，包装在调用原版 `<Printer>b__4` 之前就返回，挂在原版方法上的前缀到不了，免放置打印不会执行。涡轮增压器也是调用同一个周期委托，所以同样无效。

处理：保留原版周期委托不替换。另外把免放置打印挂到 `onCycleEndEarlySlotItemFunc`。夜间周期和涡轮增压器都会先调用 early，再调用普通周期。early 已经执行过功能打印时做标记，若原版周期随后被调用，前缀跳过原版且不再执行第二次功能打印。

生产线 2、3 的芯片面板 role 为 `line2_chip`、`line3_chip`。免放置时把它们换成同一套配置面板；关闭功能或退回实体芯片时恢复原内容。不引用伽百莉程序集。

编译：`python build.py --no-install`。测试 6092 通过。扫描 Refused False。未升版本。
