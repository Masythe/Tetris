// =====================================================================
// 文件定位：GameEngine.cs —— 单局引擎（命令驱动）
// 功能定义：
//   - 把命令应用到状态，处理移动/旋转/下落/锁定/消行/计分/升级/结束的完整流转
// 依赖：
//   - IPieceProvider（Interfaces）—— 方块来源（随机/测试替身）
//   - GameCommand、TetrominoType、GameStatus（Enums）
//   - GameState、Board、Tetromino（Models）
//   - CollisionDetector、TetrominoFactory、GameRules（Engine）
// 对外接口：
//   - GameEngine(IPieceProvider pieceProvider)
//   - NewGame() : GameState —— 创建 Ready 初始状态（含首个当前方块与 Next）
//   - Step(GameState state, GameCommand command) : GameState —— 返回演进后状态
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
