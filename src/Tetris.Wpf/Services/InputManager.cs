// =====================================================================
// 文件定位：InputManager.cs —— 键盘到命令的映射
// 功能定义：
//   - 将按键转换为 GameCommand，支持双人各自独立按键
// 依赖接口用法（本文件实际使用的外部接口）：
//   - GameCommand（Enums）—— 把按键翻译成的目标命令
//   - 说明：只产出命令，不调用引擎；引擎调用由订阅方（MainWindow）完成
// 对外接口（约定形态，实现时以此为准）：
//   - InputManager(UIElement source)
//       参数：source 监听键盘事件的界面元素（通常为主窗口）
//   - event Action<int, GameCommand>? CommandReceived
//       事件参数：playerIndex 0=玩家1 / 1=玩家2；command 翻译后的命令
//       约定：P1 方向键、P2 WASD（可配置）；每次按键触发一次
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
