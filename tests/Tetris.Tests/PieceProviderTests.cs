// =====================================================================
// 文件定位：PieceProviderTests.cs —— 方块提供器单元测试
// 覆盖：同 seed 产生同序列、7-bag 每轮七种各出现一次
// 被测接口（签名 + 断言要点）：
//   - SeededPieceProvider(int seed) —— 构造；同 seed 断言 Seed 属性一致
//   - TetrominoType Next() : TetrominoType —— 连续调用，断言同 seed 产出同一序列
//       断言 7-bag：每 7 个为一组，组内七种各出现一次；多次调用各类型频次均衡
// 依赖：Tetris.Core.Engine.SeededPieceProvider、Tetris.Core.Enums.TetrominoType
// 约定：不依赖墙钟；用固定 seed 保证可重复
// =====================================================================

namespace Tetris.Tests;

public class PieceProviderTests
{
}
