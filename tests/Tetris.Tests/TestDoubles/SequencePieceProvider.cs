// =====================================================================
// 文件定位：SequencePieceProvider.cs —— 测试用固定序列方块提供器
// 功能定义：
//   - 按给定序列依次吐出方块类型，使测试不依赖随机、完全可预期
// 依赖接口用法（本文件实现的外部接口）：
//   - IPieceProvider（Interfaces）—— 实现其契约，必须提供：
//       TetrominoType Next()；序列耗尽策略在本类内决定
//   - TetrominoType（Enums）—— Next() 的返回类型
// 对外接口：
//   - SequencePieceProvider(params TetrominoType[] sequence)
//       参数：sequence 固定方块序列（可变参数，也可传数组）；内部拷贝，调用方后续修改不影响
//   - TetrominoType Next() : TetrominoType —— 按顺序取下一个；序列耗尽后从头循环
// 关键约定：
//   - 仅用于测试，不进入生产代码（生产用 SeededPieceProvider）；保证测试完全可预期
// 怎么用（用法示例）：
//   var provider = new SequencePieceProvider(TetrominoType.T, TetrominoType.I);
//   TetrominoType first = provider.Next(); // T
//   var engine = new GameEngine(provider); // 注入引擎，得到可预期的序列
// =====================================================================

using Tetris.Core.Enums;
using Tetris.Core.Interfaces;

namespace Tetris.Tests.TestDoubles;

public sealed class SequencePieceProvider : IPieceProvider
{
    public TetrominoType Next() =>
        throw new NotImplementedException();
}
