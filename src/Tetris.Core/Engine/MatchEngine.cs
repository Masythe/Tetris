// =====================================================================
// 文件定位：MatchEngine.cs —— 双人对战编排层
// 功能定义：
//   - 编排两名玩家的独立对局，处理“一方消多行→对方垃圾行”与胜负判定
// 依赖：
//   - IPieceProvider（Interfaces）—— 两名玩家各自的方块来源
//   - GameCommand（Enums）
//   - MatchState、GameState（Models）
//   - GameRules（Engine）—— 垃圾行数量规则
// 对外接口：
//   - MatchEngine(IPieceProvider player1Provider, IPieceProvider player2Provider)
//   - NewMatch() : MatchState —— 创建双人初始状态
//   - Step(MatchState state, int playerIndex, GameCommand command) : MatchState
// 关键约定：
//   - playerIndex 取值 0/1（对应 Player1/Player2），非法值视为无效命令
//   - 垃圾行：某玩家一次消 k 行，按 GameRules.GarbageLinesFor(k) 向对方 AddGarbageLine
//   - 垃圾行空洞列由对应玩家的随机源生成，保证回放确定
//   - 胜负：任一玩家 Status 变为 GameOver 时，另一方胜（记录到 MatchState.Winner）
// 怎么用（用法示例）：
//   var engine = new MatchEngine(new SeededPieceProvider(1), new SeededPieceProvider(2));
//   MatchState match = engine.NewMatch();
//   match = engine.Step(match, 0, GameCommand.SoftDrop); // 玩家 1（索引 0）
//   match = engine.Step(match, 1, GameCommand.Tick);     // 玩家 2（索引 1）
// =====================================================================

using Tetris.Core.Enums;
using Tetris.Core.Interfaces;
using Tetris.Core.Models;

namespace Tetris.Core.Engine;

public sealed class MatchEngine
{
    private readonly IPieceProvider _player1Provider;
    private readonly IPieceProvider _player2Provider;

    public MatchEngine(IPieceProvider player1Provider, IPieceProvider player2Provider)
    {
        _player1Provider = player1Provider;
        _player2Provider = player2Provider;
    }

    public MatchState NewMatch()
    {
        _ = _player1Provider; // 实现时：为两名玩家各生成初始方块
        _ = _player2Provider;
        throw new NotImplementedException();
    }

    public MatchState Step(MatchState state, int playerIndex, GameCommand command)
    {
        _ = _player1Provider; // 实现时：按 playerIndex 路由到对应玩家
        _ = _player2Provider;
        throw new NotImplementedException();
    }
}
