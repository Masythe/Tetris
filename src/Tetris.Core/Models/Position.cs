// =====================================================================
// 文件定位：Position.cs —— 二维坐标值类型
// 功能定义：
//   - 表示棋盘网格中的一个坐标（X 列、Y 行），用于方块形状与碰撞计算
// 依赖：无（基础值类型，位于依赖图最底层）
// 对外接口：
//   - readonly record struct Position(int X, int Y)
//       字段：X : int 列号（向右增大）；Y : int 行号（向下增大）
//       说明：值语义，按 (X,Y) 相等比较；支持 with 表达式生成新坐标
// 关键约定：
//   - 值语义：按坐标相等比较
//   - 原点 (0,0) 在左上角，X 向右、Y 向下
//   - 合法范围：0 <= X < Width、0 <= Y < Height（尺寸由 GameRules 给出）
// 怎么用（用法示例）：
//   var p = new Position(3, 5);        // 第 3 列、第 5 行
//   var q = p with { Y = p.Y + 1 };    // 下移一行（record struct 支持 with）
//   bool same = p == q;                // 值相等比较（相同坐标即相等）
// =====================================================================

namespace Tetris.Core.Models;

public readonly record struct Position(int X, int Y);
