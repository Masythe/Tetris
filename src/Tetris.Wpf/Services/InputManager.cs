// =====================================================================
// 文件定位：InputManager.cs —— 键盘到命令的映射
// 功能定义：
//   - 将按键转换为 GameCommand，支持双人各自独立按键
// 依赖：
//   - Tetris.Core.Enums.GameCommand
// 对外接口：
//   - （待定）订阅 KeyDown，按玩家分发命令（事件/回调）
// 关键约定：
//   - P1 方向键、P2 WASD（具体按键可配置）
//   - 只产出命令，不直接修改游戏状态
// 怎么用（用法示例）：
//   var input = new InputManager();
//   input.CommandReceived += cmd => state = engine.Step(state, cmd); // 待定：订阅命令回调
// =====================================================================

namespace Tetris.Wpf.Services;

public sealed class InputManager
{
}
