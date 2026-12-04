// =====================================================================
// 文件定位：Replay.cs —— 录制与回放
// 功能定义：
//   - 以“种子 + 命令序列”记录整局，支持确定性回放
// 依赖：
//   - GameCommand（Enums）
//   - GameState、MatchState（Models）
//   - GameEngine、MatchEngine（Engine）—— 回放时驱动重演
// 对外接口：
//   - ReplayCommand(int Tick, int PlayerIndex, GameCommand Command)
//   - ReplayData(IReadOnlyList<int> Seeds, IReadOnlyList<ReplayCommand> Commands)
//   - ReplayRecorder.Start(IReadOnlyList<int> seeds) / Record(tick, player, cmd) / ToData()
//   - ReplayPlayer.ReplaySingle(ReplayData) : GameState / ReplayMatch(ReplayData) : MatchState
// 关键约定：
//   - Tick 为重力步进序号，命令按 tick 排序，保证回放精确到每一步
//   - 单人：Seeds 含 1 个；双人：Seeds 含 2 个（对应 Player1/Player2）
//   - 文件读写不在 Core：由 WPF 层 ReplayFileStore 负责序列化
//   - 回放暂停/倍速由调用方控制推进节奏，本层只做确定性重放
// 怎么用（录制 → 回放）：
//   var rec = new ReplayRecorder();
//   rec.Start(new[] { 42 });                  // 单人：1 个 seed；双人：2 个
//   rec.Record(0, 0, GameCommand.MoveLeft);   // tick 0、玩家 0 左移
//   ReplayData data = rec.ToData();
//   var player = new ReplayPlayer();
//   GameState end = player.ReplaySingle(data); // 确定性重建整局终态
// =====================================================================

using Tetris.Core.Enums;
using Tetris.Core.Models;

namespace Tetris.Core.Engine;

public sealed record ReplayCommand(int Tick, int PlayerIndex, GameCommand Command);

public sealed record ReplayData(IReadOnlyList<int> Seeds, IReadOnlyList<ReplayCommand> Commands);

public sealed class ReplayRecorder
{
    private readonly List<int> _seeds = new();
    private readonly List<ReplayCommand> _commands = new();

    public void Start(IReadOnlyList<int> seeds)
    {
        _seeds.Clear();
        _seeds.AddRange(seeds);
        _commands.Clear();
    }

    public void Record(int tick, int playerIndex, GameCommand command) =>
        _commands.Add(new ReplayCommand(tick, playerIndex, command));

    public ReplayData ToData() => new(_seeds, _commands);
}

public sealed class ReplayPlayer
{
    public GameState ReplaySingle(ReplayData data) =>
        throw new NotImplementedException();

    public MatchState ReplayMatch(ReplayData data) =>
        throw new NotImplementedException();
}
