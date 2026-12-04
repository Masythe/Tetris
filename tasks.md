# 任务分配（4 人）

> [agreement.md](agreement.md)有所有类型的接口签名和硬性约定，本文档不重复。

---

## 总览

| 成员 | 项目 | 文件数 | 一句话任务 | 什么时候开始 |
|---|---|---|---|---|
| 成员 A | Tetris.Core | 4 | 方块、棋盘、碰撞这些底层逻辑 | 立即开始 |
| 成员 B | Tetris.Core | 4 | 引擎、对战、回放（游戏怎么跑起来） | 立即开始（对照已约定接口写，验证等 A 完成） |
| 成员 C | Tetris.Wpf | 12 | 界面、输入、存档、主窗口 | 立即开始 |
| 成员 D | Tetris.Tests | 12 | 全部单元测试 | 立即开始（已实现部分先测，未实现部分等对应模块完成） |

**工作量说明**：文件数不代表工作量。成员 B 的 4 个文件里 `GameEngine` 是全项目逻辑最重的一个；成员 C 的 12 个文件里有 4 个是小的资源/配置文件；成员 D 的测试文件单个都不大。四人实际工作量大致相当。

**并行原则**：所有接口签名已在 [agreement.md](file:///e:/CsharpWork/TetrisSolution/TetrisSolution/agreement.md) 定稿，骨架代码也已存在（方法暂为 `throw NotImplementedException()`）。因此**四人都可立即开工**，按约定接口写代码、先能编译通过；功能验证和测试等所依赖的方法真正实现后再跑：

```
成员 A（底层） ──实现完成──▶ 供 B/D 验证
成员 B（引擎） ──实现完成──▶ 供 C 装配、供 D 验证
成员 C（界面） ──最后装配──▶ 用到 A/B 的实现
成员 D（测试） ──随 A/B 进度──▶ 每完成一块就补测一块
```

---

## 成员 A —— Core 底层（4 个文件）

**目标**：把"方块长什么样、棋盘怎么存、放不放得下"这些基础逻辑写完。不依赖任何人，可以直接开始。

| # | 文件 | 要写什么 |
|---|---|---|
| 1 | `src/Tetris.Core/Engine/TetrominoFactory.cs` | ① 定义七种方块 × 4 个旋转态的点阵数据（这是纯数据，先定好）；② 实现 `Create(type, spawn)`：在出生位置、以旋转态 0 创建方块 |
| 2 | `src/Tetris.Core/Models/Tetromino.cs` | 只补 `Rotate(direction)`：+1 顺时针、-1 逆时针，切换到目标旋转态并返回**新实例**，原实例不变。其余成员已写好，不要动 |
| 3 | `src/Tetris.Core/Engine/CollisionDetector.cs` | 实现 `CanPlace(board, cells)`：任一坐标越界、或与棋盘上已固定方块重叠，返回 `false`；否则 `true`。不改棋盘 |
| 4 | `src/Tetris.Core/Models/Board.cs` | 补三个方法：`Lock(piece)` 把方块各格写入网格；`ClearFullLines()` 删掉满行、上方整体下移、返回消除行数；`AddGarbageLine(holeColumn)` 在底部加一行（只有该列是空的）、原有内容整体上移 |

**建议顺序**：1 → 2 → 3 → 4（工厂先定形状，旋转和碰撞要用形状，棋盘最后）。

**一个需要和成员 B 商量的点**：`Tetromino` 在 Models 层，不能引用 Engine 层的 `TetrominoFactory`，但 `Rotate` 又需要拿到目标旋转态的形状。两人先定好办法（例如：构造时把该方块全部 4 个旋转态的形状都传进 `Tetromino`，由工厂负责提供），定好后更新 agreement.md 再动手。

**完成标准**：
- `dotnet build` 通过，0 警告；
- 用简单代码自测：七种形状都能创建、旋转四圈回到原样、碰撞在边界和重叠时正确返回、消行后上方方块正确下移；
- 完成后通知成员 B 和成员 D。

---

## 成员 B —— Core 引擎（4 个文件）

**目标**：让游戏真正跑起来——接收命令、推进状态、双人对战、回放。

**开始条件**：接口已在 agreement.md 定稿，**现在就能开始写**——你调用的 `TetrominoFactory.Create`、`CollisionDetector.CanPlace`、`Board.Lock/ClearFullLines/AddGarbageLine` 等签名都已存在，代码能先编译通过。完整的功能验证（跑通一局、消行正确等）等成员 A 把这些方法实现后再进行。

| # | 文件 | 要写什么 |
|---|---|---|
| 1 | `src/Tetris.Core/Engine/PieceProvider.cs` | 实现 `SeededPieceProvider.Next()`：7-bag 算法——把七种方块洗牌成一组，按序发出，发完再洗下一组。同一个种子必须发出同一序列（回放全靠这一点） |
| 2 | `src/Tetris.Core/Engine/GameEngine.cs` | ① `NewGame()`：空棋盘 + 第一个方块 + Next，状态 Ready；② `Step(state, command)`：按命令处理移动、旋转、软降、硬降、Tick 下落、锁定、消行、加分、升级、暂停、重开、触顶判负 |
| 3 | `src/Tetris.Core/Engine/MatchEngine.cs` | ① `NewMatch()`：两名玩家各一局；② `Step(state, playerIndex, command)`：按 0/1 路由给对应玩家的引擎；一方一次消 2 行以上时，按 `GameRules.GarbageLinesFor` 给对方加垃圾行；一方 GameOver 则另一方获胜 |
| 4 | `src/Tetris.Core/Engine/Replay.cs` | 只补 `ReplayPlayer` 的两个方法：用数据里的种子重建 Provider，从初始状态开始按命令序列逐步 Step，返回终态。（`ReplayRecorder` 已写好，不要动） |

**必须遵守的三条**（agreement.md 有详细说明）：
1. `Step` 不修改传进来的 state，永远返回新对象；
2. 非法命令（撞墙、越界、状态不对）原样返回原状态，不消耗方块、不推进随机序列;
3. 同样的种子 + 同样的命令序列，必须得到同样的结果。

**建议顺序**：1 → 2 → 3 → 4。

**完成标准**：`dotnet build` 通过；自己手动跑一遍"开局 → 移动 → 硬降 → 消行 → 结束"确认流程通；完成后通知成员 C 和成员 D。

---

## 成员 C —— Wpf 界面（12 个文件）

**目标**：把游戏画出来、收键盘、存最高分和回放文件、最后在主窗口把所有东西装起来。

**开始条件**：Core 的接口签名已在 agreement.md 定稿，可以直接开始；最后装配 MainWindow 时会用到成员 A/B 的实现

**第一步：资源与入口（4 个文件，先做，都不依赖别人）**

| # | 文件 | 要写什么 |
|---|---|---|
| 1 | `src/Tetris.Wpf/Resources/Colors.xaml` | 定义画刷：窗口背景、七种方块各一个颜色（类型→颜色的映射就放这里） |
| 2 | `src/Tetris.Wpf/Resources/Styles.xaml` | 按钮、文字、卡片的统一样式 |
| 3 | `src/Tetris.Wpf/App.xaml` | 在 `Application.Resources` 里合并上面两个资源字典 |
| 4 | `src/Tetris.Wpf/MainWindow.xaml` | 主窗口布局：棋盘区、预览区、信息面板区、模式选择（单人/双人）的位置 |

**第二步：三个控件（各文件头注释里已写明接口形态）**

| # | 文件 | 要写什么 |
|---|---|---|
| 5 | `src/Tetris.Wpf/Controls/GameBoardControl.cs` | 用 `OnRender` 画 12×16 棋盘格 + 已固定方块 + 当前活动方块；提供 `SetState(Board, Tetromino?)` 供外部刷新 |
| 6 | `src/Tetris.Wpf/Controls/PiecePreviewControl.cs` | 画下一个方块的小预览图；提供 `SetPiece(TetrominoType)` |
| 7 | `src/Tetris.Wpf/Controls/HudControl.cs` | 显示分数（**转成十六进制显示**）、等级、已消行数；提供 `Update(GameState)` |

**第三步：四个服务**

| # | 文件 | 要写什么 |
|---|---|---|
| 8 | `src/Tetris.Wpf/Services/InputManager.cs` | 监听键盘，把按键翻译成 `GameCommand` 发出去（P1 方向键、P2 WASD）。只发命令，不碰游戏状态 |
| 9 | `src/Tetris.Wpf/Services/GameLoop.cs` | 用 `DispatcherTimer` 定时发 `Tick`；间隔取 `GameRules.DropIntervalMs(level)`，等级变了就调整间隔；支持 Start/Pause/Resume/SetSpeed |
| 10 | `src/Tetris.Wpf/Services/XmlHighScoreStore.cs` | `Load()`/`Save(int)`：最高分存到 `%APPDATA%` 下的 XML；文件坏了或不存在就返回 0，不能抛异常 |
| 11 | `src/Tetris.Wpf/Services/ReplayFileStore.cs` | `Save`/`Load`：把 `ReplayData` 序列化成 JSON 存盘、读回（种子和命令序列都要完整保存） |

**第四步：装配**

| # | 文件 | 要写什么 |
|---|---|---|
| 12 | `src/Tetris.Wpf/MainWindow.xaml.cs` | 把引擎、输入、主循环、控件、存档全部接起来：开局 → 收输入/定时 Tick → Step → 刷新界面 → 结束存最高分。（依赖成员 B 完成） |

**完成标准**：`dotnet build` 通过；最终能完整玩一局（开始、移动、旋转、下落、消行、结束、存最高分）；双人对战界面能同时显示两个棋盘。

---

## 成员 D —— 测试（12 个文件）

**目标**：给 Core 写全套单元测试，保证逻辑正确、回放可复现。

**开始条件**：不用实现的部分（`实现的部分（`GameRules` 的公式、`Position`、`GameState.Clone`、`Board` 现有的查询方法）可以直接写测试。成员 A 完成，就补上对应测试；成员 B 完成后写引擎和对战测试。

| # | 文件 | 测什么 |
|---|---|---|
| 1 | `tests/Tetris.Tests/TestDoubles/SequencePieceProvider.cs` | 先实现这个测试替身：按构造时给的序列依次返回方块类型。序列用完后的行为（循环还是抛异常）由你定，定了就在注释里写明 |
| 2 | `BoardTests.cs` | 棋盘尺寸、`Lock` 写入正确、越界判断、`Clone` 后改副本不影响原件 |
| 3 | `CollisionTests.cs` | 左/右/底边界返回 false、与已固定方块重叠返回 false、合法位置返回 true |
| 4 | `RotationTests.cs` | 四种方块旋转后形状正确；旋转失败（贴墙）时原方块不变 |
| 5 | `LineClearTests.cs` | 消 1 行、2 行、不连续多行，消后上方正确下移 |
| 6 | `ScoreTests.cs` | 消 k 行得 100×k 分，与等级无关 |
| 7 | `LevelTests.cs` | 累计消 10 行升 1 级；等级升高后下落间隔变短 |
| 8 | `PieceProviderTests.cs` | 同种子两次取序列完全相同；每 7 个一组、组内七种各一次 |
| 9 | `TetrominoFactoryTests.cs` | 七种方块的点阵正确、每种都有 4 个旋转态 |
| 10 | `GameEngineTests.cs` | 暂停后不响应操作、再暂停恢复、触顶判 GameOver、非法命令返回原状态 |
| 11 | `MatchTests.cs` | 消多行后对方棋盘出现垃圾行、一方结束后 Winner 正确 |
| 12 | `ReplayTests.cs` | 录制一局 → 回放 → 终态与原始终态完全一致 |

**两条要求**：
1. 测试里不能出现随机：要控制方块序列就用 `SequencePieceProvider` 或固定种子的 `SeededPieceProvider`；
2. 测试方法名写清楚在测什么，例如 `ClearFullLines_TwoFullRows_ReturnsTwo`。

**完成标准**：`dotnet test` 全部通过、没有跳过的用例。

---

## 通用验收标准

1. `dotnet build TetrisSolution.sln`：0 警告、0 错误；
2. 不改已有类型的公开接口签名；确需调整，先改 agreement.md 并告知其他人；
3. 遵守 agreement.md 第 2 节四条硬性约束（依赖方向、随机收敛、时间收敛、文件 IO 收敛）；
4. 文件头注释保留「功能 / 依赖 / 对外接口 / 约定 / 怎么用」五段，实现后把"待定"字样更新为实际接口。
