// =====================================================================
// 文件定位：PieceProvider.cs —— 带种子的 7-bag 方块提供器
// 功能定义：
//   - 以 7-bag 算法产出方块类型；同一 seed 产出同一序列
// 依赖接口用法（本文件实现/引用的外部接口）：
//   - IPieceProvider（Interfaces）—— 本类实现该接口，必须提供：
//       TetrominoType Next()；随机数只允许在此实现内产生
//   - TetrominoType（Enums）—— Next() 的返回类型
// 对外接口：
//   - SeededPieceProvider(int seed)
//       参数：seed 随机种子；同 seed 必产出同一序列
//   - Seed : int —— 只读，构造时传入的种子
//   - TetrominoType Next() : TetrominoType —— 返回下一个方块类型，每次调用推进序列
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
