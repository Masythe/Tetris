// =====================================================================
// 文件定位：SequencePieceProvider.cs —— 测试用固定序列方块提供器
// 功能定义：
//   - 按给定序列依次吐出方块类型，使测试不依赖随机、完全可预期
// 依赖：
//   - Tetris.Core.Interfaces.IPieceProvider
//   - Tetris.Core.Enums.TetrominoType
// 对外接口：
//   - SequencePieceProvider(params TetrominoType[] sequence)
//   - TetrominoType Next()
// 关键约定：
//   - 序列耗尽时可循环或抛异常（实现时约定其一），用于确定性测试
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
