// =====================================================================
// 文件定位：GameLoop.cs —— 游戏主循环
// 功能定义：
//   - 用 DispatcherTimer 定时产生 Tick 命令驱动引擎步进；处理暂停与回放倍速
// 依赖接口用法（本文件实际调用的外部接口）：
//   - GameEngine.Step(GameState state, GameCommand command) : GameState —— 每次定时 Tick 推进状态
//   - GameRules.DropIntervalMs(int level) : int —— 由当前等级算定时器间隔
//   - GameState.Level : int —— 取当前等级以调整速度
//   - GameCommand.Tick —— 定时发出的命令
// 对外接口（约定形态，实现时以此为准）：
//   - GameLoop(GameEngine engine, Action<GameState> onStateChanged)
//       参数：engine 单局引擎；onStateChanged 每次推进后回调，接收新状态（供界面刷新）
//   - void Start(GameState initialState) —— 以初始状态开始，按 DropIntervalMs 间隔定时 Tick
//   - void Pause() —— 暂停计时，不推进状态
//   - void Resume() —— 从暂停处恢复计时
//   - void SetSpeed(double multiplier) —— 倍速（1.0=正常；实际间隔 = DropIntervalMs(level) / multiplier）
// 关键约定：
//   - 间隔取自 GameRules.DropIntervalMs(level)，随等级加速
//   - Core 不感知墙钟时间，时间节奏完全由本层控制
// 怎么用（用法示例）：
//   var loop = new GameLoop(engine); // 待定：注入引擎
//   loop.Start();                    // 开始按 DropIntervalMs 定时 Tick
//   loop.Pause(); loop.Resume();     // 暂停 / 继续
//   loop.SetSpeed(2.0);              // 回放倍速
// =====================================================================

namespace Tetris.Wpf.Services;

public sealed class GameLoop
{
}
