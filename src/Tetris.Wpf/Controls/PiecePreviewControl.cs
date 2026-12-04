// =====================================================================
// 文件定位：PiecePreviewControl.cs —— Next 方块预览控件
// 功能定义：
//   - 绘制下一个方块的预览
// 依赖接口用法（本文件实际调用的外部接口）：
//   - TetrominoFactory.Create(TetrominoType type, Position spawn) : Tetromino —— 取该类型形状（spawn 用原点）
//   - Tetromino.Cells : IEnumerable<Position> —— 预览绘制依据的绝对坐标
//   - TetrominoType（Enums）—— 到 Colors.xaml 画刷的键
// 对外接口（约定形态，实现时以此为准）：
//   - void SetPiece(TetrominoType type)
//       参数：type 下一个方块的种类
//       调用时机：Next 变化时调用，触发重绘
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
