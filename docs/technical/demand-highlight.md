# 物品高亮占格贴合技术手册

- 版本身份：`1.7.5`（随本版本打包）
- 目标游戏：《Probably Stolen》`0.46D`
- 状态：**已实现并对账**（2026-11-28）。纯规则在 `src/DemandHighlightShapeRules.cs`，描边在 `src/DemandHighlightUI.cs` 的 `DemandHighlightFrame`。
- 隶属功能：[顾客需求与治安盘查高亮](../features/demand-highlight.md)
- 日期：2026-11-28（Asia/Shanghai）

## 1. 动机与范围

用户反馈库存／收购格子里，细长撬棍等物品被套在一块包含周围空格的绿色轴对齐大矩形里，手枪也同样是外接矩形，而不是物品实际占格。这是现有高亮功能的描边修正，不是新功能，不加新的齿轮开关。

非目标：不改匹配／颜色／扫描范围／改造订单与打开面板的配件规则；不调用 `Texture2D.LoadImage`；不打包或再分发原版贴图或反编译源码；不升版本、不打发布包。

## 2. 原版机制与证据（0.46D）

- 物品元素的外接像素尺寸是整块形状包围盒，不是占用格集合：`GameItemElement.widthPixels` / `heightPixels` 为 `UISettings.current.gridSize * modifiedShape.width` / `height`（`analysis/v046d/Assembly-CSharp/GameItemElement.cs`）。
- 现有模组边框（`DemandHighlightFrame`）在 `rotator` / `fakeRotator` 上用四条拉伸锚点边框包住整个元素矩形，因此空心或细长物品会带上周围空格。
- 官方「固定」角标已经按占格放置：`UpdatePinOverlay` 遍历 `modifiedShape.minX/minY..maxX/maxY`，仅当 `modifiedShape.Get(j, i) != 0` 时，在 `middle` / `fakeMiddle` 上放置节点，坐标为 `((j - minX) * gridSize, -(i - minY) * gridSize)`，锚点与轴心为左上 `(0, 1)`，边长 `gridSize`。
- `GridShape.Get` 会做官方旋转／翻转逆变换后读 `GetLocal`。`modifiedShape` 含官方配件合并后的占格。
- 官方从贴图生成占格时，只看每格中心像素 `a > 0`（见正式作者说明与 `SetSpriteAndShapeFromMod`）。高亮只读取已有 `GridShape`，不重采样贴图。

## 3. 分层

- **纯规则**（`DemandHighlightShapeRules`，不引用 Unity）：由宽、高和按行主序的占用字节（非 0 为占用）得到占用格集合，以及只保留与空邻格交界的外轮廓边（上／下／左／右）。相邻占用格的共用边丢弃。
- **适配／UI**（`DemandHighlightFrame`）：从 `GameItemElement.modifiedShape`（空则 `shape`）取出包围盒上的 `Get(x,y)`，调用纯规则，在 `middle` / `fakeMiddle` 上按官方角标同一坐标系放置边段。颜色、厚度 `BorderWidth`、`raycastTarget = false`、拖拽层显隐与原先一致。
- 扫描、分类、开关仍走现有 `DemandHighlightUI` / `DemandHighlightRules` / `FeatureSettings`，不得放宽 `TryFindOneValidInventorySlot` 合同。

## 4. 描边规则

对包围盒内每个局部格 `(lx, ly)`（对应全局 `(minX+lx, minY+ly)`）：

- 占用：`shape.Get(minX+lx, minY+ly) != 0`
- 上边：上方邻格未占用（或越界）则画；下、左、右同理

边段放在 `middle`（拖拽层为 `fakeMiddle`）：

- 与官方角标相同的左上锚点／轴心 `(0,1)`
- 格子左上角：`(lx * gridSize, -ly * gridSize)`
- 水平边长度为 `gridSize`、厚度为 `BorderWidth`；竖直边高度为 `gridSize`，厚度相同，上下各内缩一个厚度以免转角重复加粗（与旧四边框竖直边 `sizeDelta.y = -2 * width` 的意图一致）

按 Q 旋转后以官方已更新的 `modifiedShape` 重算占格，不把边框挂在 `rotator` 上再转一次，以免与库存轴对齐占格错位。

实心矩形的外轮廓应等于包围盒四边；L／T／细长／空心形状不得补上未占用的角或孔。

## 5. 失败与清理

形状或 `UISettings.current` 不可用时隐藏边框，不抛到扫描循环外。无匹配、关闭开关、销毁物品或禁用模组时回收或隐藏池中节点。不 `Destroy` 原生物品或官方网格。

## 6. 测试

纯规则必须覆盖：

- 实心 2×2／3×2 的外轮廓等于包围盒四边，内部邻边不画
- 细长 1×N（撬棍式）只描占用行／列，不得把包围盒里的空格算进去
- L 形与缺角包围盒的边集合不同，缺角的内折边要出现
- 中空形状画出内孔边
- 全空形状没有边

不实例化 Unity UI。游戏内：细长工具、带配件的枪、L／T 或空心占格的绿／黄／红框是否贴合占格，以及旋转、拖拽层，仍待用户复验。
