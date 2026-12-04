// =====================================================================
// 文件定位：TetrominoType.cs —— 七种方块的类型枚举
// 功能定义：
//   - 定义 I/O/T/S/Z/J/L 七种方块类型，供创建方块、棋盘存储、渲染着色使用
// 依赖：无（基础枚举，位于依赖图最底层）
// 对外接口：
//   - enum TetrominoType { I, O, T, S, Z, J, L }
//       取值：I=长条、O=方块(2×2)、T=T形、S=S形、Z=Z形、J=左钩、L=右钩
//       棋盘以 TetrominoType? 存储（null=空格）；类型→颜色映射在 Wpf 的 Colors.xaml
// 关键约定：
//   - 棋盘网格以 TetrominoType? 存储（null 表示空格）
//   - 类型 → 颜色 的映射在 WPF 层 Colors.xaml 中完成，Core 不关心颜色
// 怎么用（用法示例）：
//   TetrominoType type = TetrominoType.T;      // 造一个 T 型方块类型
//   TetrominoType? cell = board[0, 0];         // 棋盘格可为空（null 表示空格）
//   if (cell == TetrominoType.T) { /* 该格是 T 型 */ }
// =====================================================================

namespace Tetris.Core.Enums;

public enum TetrominoType
{
    I,
    O,
    T,
    S,
    Z,
    J,
    L
}
