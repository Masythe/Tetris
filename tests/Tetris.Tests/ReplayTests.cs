// =====================================================================
// 文件定位：ReplayTests.cs —— 录制回放单元测试
// 覆盖：同 seed + 同命令序列 → 同终态（确定性）
// 被测接口（签名 + 断言要点）：
//   - ReplayRecorder.Start(IReadOnlyList<int> seeds) : void —— 开始录制，清空旧记录
//   - ReplayRecorder.Record(int tick, int playerIndex, GameCommand command) : void —— 追加命令
//   - ReplayRecorder.ToData() : ReplayData —— 断言 Seeds/Commands 与录制内容一致
//   - ReplayPlayer.ReplaySingle(ReplayData data) : GameState —— 重放后断言与实时对局终态一致
//   - ReplayPlayer.ReplayMatch(ReplayData data) : MatchState —— 双人重放终态一致
// 依赖：Tetris.Core.Engine.Replay 相关类型、Tetris.Core.Engine.GameEngine（对照用）
// 约定：用固定 seed + 固定命令序列，断言回放结果与直接跑引擎完全一致
// =====================================================================

namespace Tetris.Tests;

public class ReplayTests
{
}
