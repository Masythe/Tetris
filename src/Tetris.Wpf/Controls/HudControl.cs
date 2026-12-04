// =====================================================================
// 文件定位：HudControl.cs —— 信息面板控件
// 功能定义：
//   - 显示分数（十六进制）、等级、已消行数
// 依赖接口用法（本文件实际读取的外部接口）：
//   - GameState.Score : int —— 分数，格式化为十六进制显示
//   - GameState.Level : int —— 等级
//   - GameState.LinesCleared : int —— 已消行数
// 对外接口（约定形态，实现时以此为准）：
//   - void Update(GameState state)
//       参数：state 最新单局状态
//       调用时机：每次状态变化后调用，刷新显示；Core 的 Score 始终为 int，十六进制仅在此格式化
// 关键约定：
//   - 分数的十六进制格式化仅在此层完成，Core 中 Score 始终为 int
// 怎么用（用法示例）：
//   var hud = new HudControl();
//   hud.Update(gameState); // 待定：显示分数（十六进制）、等级、已消行数
// =====================================================================

using System.Windows;

namespace Tetris.Wpf.Controls;

public sealed class HudControl : FrameworkElement
{
}
