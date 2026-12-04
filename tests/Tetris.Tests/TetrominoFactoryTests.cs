// =====================================================================
// 文件定位：TetrominoFactoryTests.cs —— 方块工厂单元测试
// 覆盖：七种方块形状点阵正确、旋转态数量正确
// 被测接口（签名 + 断言要点）：
//   - static Tetromino TetrominoFactory.Create(TetrominoType type, Position spawn)
//       断言：返回方块的 Type/Position 与传入一致；每种类型 Shape 格数正确（I=4 等）
//   - Tetromino.Rotate(int direction) : Tetromino —— 断言四次 +1 旋转回到原形状
// 依赖：Tetris.Core.Engine.TetrominoFactory、Tetris.Core.Models.Tetromino、
//       Tetris.Core.Models.Position、Tetris.Core.Enums.TetrominoType
// 约定：纯构造与变换，不引入随机
// =====================================================================

namespace Tetris.Tests;

public class TetrominoFactoryTests
{
}
