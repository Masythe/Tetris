// =====================================================================
// 文件定位：GameBoardControl.cs —— 棋盘渲染控件
// 功能定义：
//   - 将 Board 网格绘制为 12×16 棋盘，并叠加活动方块
// 依赖接口用法（本文件实际读取的外部接口）：
//   - Board.Width / Board.Height : int —— 网格尺寸，换算每格像素大小
//   - Board.this[int x, int y] : TetrominoType? —— 遍历读取每格方块类型（null=空）
//   - Tetromino.Cells : IEnumerable<Position> —— 当前活动方块的绝对坐标，叠加绘制
//   - Tetromino.Type : TetrominoType —— 取颜色
//   - TetrominoType（Enums）—— 到 Colors.xaml 画刷的键
// 对外接口（约定形态，实现时以此为准）：
//   - void SetState(Board board, Tetromino? current)
//       参数：board 要绘制的棋盘；current 当前活动方块（可为 null）
//       调用时机：每次状态变化后调用一次，触发 OnRender 重绘；双人模式各建一个实例
// 关键约定：
//   - 只读渲染，不含任何游戏逻辑
//   - 用 OnRender 自绘，避免每帧重建控件造成闪烁/GC 压力
//   - 颜色映射引用 Resources/Colors.xaml
//   - 双人模式复用两个本控件实例（各自绑定不同 Board）
// 怎么用（用法示例）：
//   var view = new GameBoardControl();
//   view.SetState(gameState.Board, gameState.Current); // 待定：绘制棋盘+活动方块
//   // 每帧或每次状态更新时调用一次；双人模式各建一个实例分别传入两个 Board
// =====================================================================

using System.Windows;

namespace Tetris.Wpf.Controls;

public sealed class GameBoardControl : FrameworkElement
{
}
