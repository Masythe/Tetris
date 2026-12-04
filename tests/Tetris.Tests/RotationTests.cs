// =====================================================================
// 文件定位：RotationTests.cs —— 旋转单元测试
// 覆盖：正常旋转、旋转失败不改变原方块
// 被测接口（签名 + 断言要点）：
//   - Tetromino.Rotate(int direction) : Tetromino —— direction +1 顺时针 / -1 逆时针
//       断言：返回新实例的 Shape/Cells 符合目标旋转态；原实例的 Rotation 与 Shape 不变
//   - Tetromino.Move(int dx, int dy) : Tetromino —— 辅助：平移后再旋转
// 依赖：Tetris.Core.Models.Tetromino、Tetris.Core.Engine.TetrominoFactory、
//       Tetris.Core.Enums.TetrominoType、Tetris.Core.Models.Position
// 约定：用 TetrominoFactory.Create 造方块；不引入随机
// =====================================================================

namespace Tetris.Tests;

public class RotationTests
{
}
