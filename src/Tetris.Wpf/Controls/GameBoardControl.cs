// =====================================================================
// 文件定位：GameBoardControl.cs —— 棋盘渲染控件
// 功能定义：
//   - 将 Board 网格绘制为 12×16 棋盘，并叠加活动方块
// 依赖：
//   - Tetris.Core.Models.Board、Tetris.Core.Models.Tetromino
//   - Tetris.Core.Enums.TetrominoType
// 对外接口：
//   - （待定）SetState(Board board, Tetromino? current) 或改用数据绑定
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
