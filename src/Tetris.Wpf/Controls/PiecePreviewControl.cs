// =====================================================================
// 文件定位：PiecePreviewControl.cs —— Next 方块预览控件
// 功能定义：
//   - 绘制下一个方块的预览
// 依赖：
//   - Tetris.Core.Enums.TetrominoType
// 对外接口：
//   - （待定）SetPiece(TetrominoType type)
// 关键约定：
//   - 只读渲染，不含游戏逻辑
//   - 方块颜色引用 Resources/Colors.xaml
// 怎么用（用法示例）：
//   var preview = new PiecePreviewControl();
//   preview.SetPiece(gameState.Next); // 待定：绘制下一个方块预览
// =====================================================================

using System.Windows;

namespace Tetris.Wpf.Controls;

public sealed class PiecePreviewControl : FrameworkElement
{
}
