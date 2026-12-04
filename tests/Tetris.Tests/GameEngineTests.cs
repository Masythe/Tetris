// =====================================================================
// 文件定位：GameEngineTests.cs —— 单局引擎单元测试
// 覆盖：暂停/继续、游戏结束判定、非 Running 状态下的操作限制
// 被测接口（签名 + 断言要点）：
//   - GameEngine(IPieceProvider pieceProvider) —— 注入方块来源
//   - GameState NewGame() : GameState —— 断言初始 Status=Ready、空棋盘、有当前方块与 Next
//   - GameState Step(GameState state, GameCommand command) : GameState
//       断言：非 Running 状态下移动/旋转命令返回状态不变；Pause 切换状态；堆到顶→GameOver
// 依赖：Tetris.Core.Engine.GameEngine、Tetris.Core.Models.GameState、
//       Tetris.Core.Enums.GameCommand、Tetris.Core.Enums.GameStatus、
//       TestDoubles.SequencePieceProvider
// 约定：用 SequencePieceProvider 固定序列，保证每局可重复以精确断言
// =====================================================================

namespace Tetris.Tests;

public class GameEngineTests
{
}
