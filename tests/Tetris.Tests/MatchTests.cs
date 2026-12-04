// =====================================================================
// 文件定位：MatchTests.cs —— 双人对战单元测试
// 覆盖：消多行向对方注入垃圾行、胜负判定
// 被测接口（签名 + 断言要点）：
//   - MatchEngine(IPieceProvider player1Provider, IPieceProvider player2Provider) —— 注入两人 provider
//   - MatchState NewMatch() : MatchState —— 断言两名玩家各为 Ready 且 Winner 为 null
//   - MatchState Step(MatchState state, int playerIndex, GameCommand command) : MatchState
//       playerIndex 0/1；断言操作只影响指定玩家；消多行后对方收到垃圾行；一方 GameOver 时 Winner 置位
// 依赖：Tetris.Core.Engine.MatchEngine、Tetris.Core.Models.MatchState、
//       Tetris.Core.Models.GameState、TestDoubles.SequencePieceProvider
// 约定：用 SequencePieceProvider 固定方块序列，避免随机干扰断言
// =====================================================================

namespace Tetris.Tests;

public class MatchTests
{
}
