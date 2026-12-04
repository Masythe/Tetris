// =====================================================================
// 文件定位：GameCommand.cs —— 统一输入命令枚举
// 功能定义：
//   - 将设备输入抽象为与按键无关的命令，供引擎处理与回放记录共用
// 依赖：无
// 对外接口：
//   - enum GameCommand { MoveLeft, MoveRight, RotateClockwise,
//                        RotateCounterClockwise, SoftDrop, HardDrop,
//                        Tick, Pause, Restart }
// 关键约定：
//   - 键盘→命令 的映射在 WPF 层 InputManager 完成，Core 不认识具体按键
//   - Tick 表示一次重力步进，由外部 GameLoop 定时触发
//   - 回放按 (tick序号, 玩家, 命令) 记录；命令序列 + seed 即可复现整局
// 怎么用（用法示例）：
//   state = engine.Step(state, GameCommand.MoveLeft);   // 左移一格
//   state = engine.Step(state, GameCommand.Tick);       // 一次重力步进
//   state = engine.Step(state, GameCommand.HardDrop);   // 硬降到底
// =====================================================================

namespace Tetris.Core.Enums;

public enum GameCommand
{
    MoveLeft,
    MoveRight,
    RotateClockwise,
    RotateCounterClockwise,
    SoftDrop,
    HardDrop,
    Tick,
    Pause,
    Restart
}
