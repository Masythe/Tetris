// =====================================================================
// 文件定位：MatchState.cs —— 双人对战快照
// 功能定义：
//   - 聚合两名玩家的 GameState 与胜负结果，作为对战与回放的载体
// 依赖：
//   - GameState（Models）
// 对外接口：
//   - MatchState(GameState player1, GameState player2, int? winner)
//   - Winner : int? —— null=进行中，1/2=对应玩家获胜
//   - Clone() : MatchState
// 关键约定：
//   - 每名玩家状态独立；垃圾行由 MatchEngine 在对战结算时写入对方 Board
// 怎么用（用法示例）：
//   MatchState match = engine.NewMatch();
//   match = engine.Step(match, 0, GameCommand.MoveLeft); // 玩家 1（索引 0）左移
//   int? winner = match.Winner;              // null=进行中；1/2=对应玩家获胜
// =====================================================================

namespace Tetris.Core.Models;

public sealed class MatchState
{
    public GameState Player1 { get; }
    public GameState Player2 { get; }
    public int? Winner { get; }

    public MatchState(GameState player1, GameState player2, int? winner)
    {
        Player1 = player1;
        Player2 = player2;
        Winner = winner;
    }

    public MatchState Clone() =>
        new(Player1.Clone(), Player2.Clone(), Winner);
}
