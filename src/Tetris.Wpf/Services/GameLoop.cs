// =====================================================================
// 文件定位：GameLoop.cs —— 游戏主循环
// 功能定义：
//   - 用 DispatcherTimer 定时产生 Tick 命令驱动引擎步进；处理暂停与回放倍速
// 依赖：
//   - Tetris.Core.Engine.GameEngine、Tetris.Core.Engine.GameRules
// 对外接口：
//   - （待定）Start / Pause / Resume / SetSpeed(double)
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
