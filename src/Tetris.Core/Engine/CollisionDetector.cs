// =====================================================================
// 文件定位：CollisionDetector.cs —— 无状态碰撞检测
// 功能定义：
//   - 判断一组绝对坐标能否放入棋盘（边界内且与已固定方块不重叠）
// 依赖：
//   - Board、Position（Models）
// 对外接口：
//   - static bool CanPlace(Board board, IEnumerable<Position> cells)
// 关键约定：
//   - 无状态纯函数，不修改棋盘
//   - 输入为绝对坐标（可由 Tetromino.Cells 获得）
//   - 供 GameEngine 做移动/旋转/落块的合法性判断
// 怎么用（用法示例）：
//   bool ok = CollisionDetector.CanPlace(board, piece.Cells); // 绝对坐标
//   if (ok) state = engine.Step(state, GameCommand.MoveLeft); // 合法才应用
// =====================================================================

using Tetris.Core.Models;

namespace Tetris.Core.Engine;

public static class CollisionDetector
{
    public static bool CanPlace(Board board, IEnumerable<Position> cells) =>
        throw new NotImplementedException();
}
