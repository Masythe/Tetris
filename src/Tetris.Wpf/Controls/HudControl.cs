// =====================================================================
// 文件定位：HudControl.cs —— 信息面板控件
// 功能定义：
//   - 显示分数（十六进制）、等级、已消行数
// 依赖：
//   - Tetris.Core.Models.GameState
// 对外接口：
//   - （待定）Update(GameState state) 或数据绑定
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
