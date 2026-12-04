// =====================================================================
// 文件定位：PieceProvider.cs —— 带种子的 7-bag 方块提供器
// 功能定义：
//   - 以 7-bag 算法产出方块类型；同一 seed 产出同一序列
// 依赖：
//   - IPieceProvider（Interfaces）
//   - TetrominoType（Enums）
// 对外接口：
//   - SeededPieceProvider(int seed)
//   - TetrominoType Next()
// 关键约定：
//   - 7-bag：每 7 个方块为一组，组内七种各出现一次（公平且便于测试）
//   - 确定性：同 seed 同序列，是回放可复现的前提；随机只来自这里
// 怎么用（用法示例）：
//   var provider = new SeededPieceProvider(1234);
//   TetrominoType t = provider.Next();          // 每次调用推进序列
//   var engine = new GameEngine(provider);      // 注入引擎
// =====================================================================

using Tetris.Core.Enums;
using Tetris.Core.Interfaces;

namespace Tetris.Core.Engine;

public sealed class SeededPieceProvider : IPieceProvider
{
    public int Seed { get; }

    public SeededPieceProvider(int seed)
    {
        Seed = seed;
    }

    public TetrominoType Next() =>
        throw new NotImplementedException();
}
