// =====================================================================
// 文件定位：CollisionTests.cs —— 碰撞检测单元测试
// 覆盖：左右边界、底部越界、与固定方块重叠
// 被测接口（签名 + 断言要点）：
//   - static bool CollisionDetector.CanPlace(Board board, IEnumerable<Position> cells)
//       入参：空棋盘 new Board(w,h) + 一组绝对坐标；断言合法位置 true、越界/重叠 false
// 依赖：Tetris.Core.Engine.CollisionDetector、Tetris.Core.Models.Board、
//       Tetris.Core.Models.Position、Tetris.Core.Engine.GameRules
// 约定：直接构造 Position 列表作 cells，不依赖随机
// =====================================================================

namespace Tetris.Tests;

public class CollisionTests
{
}
