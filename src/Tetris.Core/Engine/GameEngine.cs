// =====================================================================
// 文件定位：GameEngine.cs —— 单局引擎（命令驱动）
// 功能定义：
//   - 把命令应用到状态，处理移动/旋转/下落/锁定/消行/计分/升级/结束的完整流转
// 依赖接口用法（本文件实际调用的外部接口）：
//   - IPieceProvider.Next() : TetrominoType —— 取方块（开局生成当前方块/Next、锁定后取新方块）
//   - CollisionDetector.CanPlace(Board board, IEnumerable<Position> cells) : bool
//       —— 移动/旋转/下落前判断是否合法
//   - TetrominoFactory.Create(TetrominoType type, Position spawn) : Tetromino —— 生成新方块
//   - GameRules.ScoreForLines(int lines) : int —— 消行加分
//   - GameRules.LevelForLines(int totalLines) : int —— 累计消行推等级
//   - Tetromino.Move(int dx, int dy) / Rotate(int direction) : Tetromino —— 尝试变换（返回新实例）
//   - Tetromino.Cells : IEnumerable<Position> —— 取方块绝对坐标喂给碰撞检测
//   - Board.Lock(Tetromino) / ClearFullLines() : int / AddGarbageLine(int) —— 写入与消行
//   - GameState(Board, Tetromino?, TetrominoType, int, int, int, GameStatus) —— 构造新状态
//   - 枚举：GameCommand（命令分发）、GameStatus（Running 才接受操作、触顶→GameOver）、TetrominoType
// 对外接口：
//   - GameEngine(IPieceProvider pieceProvider)
//       参数：pieceProvider 方块来源（生产用 SeededPieceProvider，测试用固定序列替身）
//   - NewGame() : GameState —— 创建初始状态：空棋盘 + 首个方块 + Next，Status=Ready
//   - Step(GameState state, GameCommand command) : GameState
//       参数：state 当前状态（不被修改）；command 要应用的命令
//       返回：演进后的新状态；非法命令返回原状态的等价副本
// 关键约定：
//   - 确定性：同 provider(seed) + 同命令序列 → 同状态序列（回放基础）
//   - 不修改入参 state，始终返回新实例
//   - 失败的命令（贴墙/越界/状态不允许）返回原状态，不推进 RNG、不消耗方块
//   - 计分/升级/速度委托 GameRules，碰撞委托 CollisionDetector，创建委托 TetrominoFactory
// 怎么用（用法示例）：
//   var engine = new GameEngine(new SeededPieceProvider(42));
//   GameState state = engine.NewGame();           // 初始 Ready 状态（含首个方块与 Next）
//   state = engine.Step(state, GameCommand.MoveLeft); // 应用命令，返回新状态
//   state = engine.Step(state, GameCommand.Tick);     // 一次重力步进
// =====================================================================

using Tetris.Core.Enums;
using Tetris.Core.Interfaces;
using Tetris.Core.Models;

namespace Tetris.Core.Engine;

public sealed class GameEngine
{
    private readonly IPieceProvider _pieceProvider;

    public GameEngine(IPieceProvider pieceProvider)
    {
        _pieceProvider = pieceProvider;
    }

    public GameState NewGame()
    {
        _ = _pieceProvider; // 实现时：用 provider 生成首个当前方块与 Next
        throw new NotImplementedException();
    }

    public GameState Step(GameState state, GameCommand command)
    {
        _ = _pieceProvider; // 实现时：锁定方块后用 provider 取新 Next
        throw new NotImplementedException();
    }
}
