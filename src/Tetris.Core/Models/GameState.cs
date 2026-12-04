// =====================================================================
// 文件定位：GameState.cs —— 单局游戏快照
// 功能定义：
//   - 聚合单局全部可观察状态：棋盘、当前方块、Next、分数、等级、已消行数、状态
//   - 可独立于界面创建与深拷贝，是回放与测试断言的统一载体
// 依赖接口用法（本文件实际调用的外部接口）：
//   - Board.Clone() : Board —— Clone() 时深拷贝棋盘
//   - Tetromino.Clone() : Tetromino —— Clone() 时复制当前方块（Current 非空时）
//   - TetrominoType（Enums）—— Next 字段类型
//   - GameStatus（Enums）—— Status 字段类型
//   - 说明：本类是纯数据容器，不调用业务方法，仅在 Clone 中调用上述两个 Clone
// 对外接口（所有属性只读）：
//   - GameState(Board board, Tetromino? current, TetrominoType next,
//               int score, int level, int linesCleared, GameStatus status)
//   - Board : Board —— 棋盘
//   - Current : Tetromino? —— 当前活动方块（可能为 null）
//   - Next : TetrominoType —— 下一个方块类型
//   - Score : int —— 当前分数
//   - Level : int —— 当前等级
//   - LinesCleared : int —— 已累计消除行数
//   - Status : GameStatus —— 生命周期状态
//   - Clone() : GameState —— 深拷贝（Board 与 Current 均复制）
// 关键约定：
//   - 纯数据快照，不含随机源；seed 由引擎的 IPieceProvider 持有、由 Replay 记录
//   - 所有字段只读，状态演进由 GameEngine.Step 返回新实例实现，绝不原地修改
// 怎么用（用法示例）：
//   GameState state = engine.NewGame();
//   state = engine.Step(state, GameCommand.MoveLeft);  // 返回新状态，旧状态不变
//   int score = state.Score;                 // 读分数
//   var snapshot = state.Clone();            // 深拷贝快照（回放/断言用）
// =====================================================================

using Tetris.Core.Enums;

namespace Tetris.Core.Models;

public sealed class GameState
{
    public Board Board { get; }
    public Tetromino? Current { get; }
    public TetrominoType Next { get; }
    public int Score { get; }
    public int Level { get; }
    public int LinesCleared { get; }
    public GameStatus Status { get; }

    public GameState(
        Board board,
        Tetromino? current,
        TetrominoType next,
        int score,
        int level,
        int linesCleared,
        GameStatus status)
    {
        Board = board;
        Current = current;
        Next = next;
        Score = score;
        Level = level;
        LinesCleared = linesCleared;
        Status = status;
    }

    public GameState Clone() =>
        new(Board.Clone(), Current?.Clone(), Next, Score, Level, LinesCleared, Status);
}
