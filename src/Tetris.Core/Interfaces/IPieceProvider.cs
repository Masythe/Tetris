// =====================================================================
// 文件定位：IPieceProvider.cs —— 方块来源抽象
// 功能定义：
//   - 抽象“下一个方块类型”的获取，隔离随机性，便于测试替身与回放复现
// 依赖：
//   - TetrominoType（Enums）—— Next() 的返回类型
// 对外接口（接口契约，实现方必须提供）：
//   - TetrominoType Next()
//       返回：下一个方块类型；每次调用推进内部序列
//       约定：生产实现 SeededPieceProvider（7-bag，同 seed 同序列）；
//             测试替身 SequencePieceProvider（固定序列，见 tests/TestDoubles）
//       注意：随机数只允许出现在实现内部，引擎/规则/碰撞不得产生随机数
// 关键约定：
//   - 生产实现为 7-bag 的 SeededPieceProvider（同 seed 同序列）
//   - 测试替身为 SequencePieceProvider（固定序列，见 tests/TestDoubles）
//   - 随机数只允许出现在 Provider 内，引擎/规则/碰撞均不得产生随机数
// 怎么用（实现方）：
//   public sealed class MyProvider : IPieceProvider {
//       public TetrominoType Next() => TetrominoType.T;
//   }
// 怎么用（消费方）：
//   var engine = new GameEngine(new SeededPieceProvider(42)); // 注入引擎
//   GameState state = engine.NewGame(); // 引擎内部通过 provider.Next() 取方块
// =====================================================================

using Tetris.Core.Enums;

namespace Tetris.Core.Interfaces;

public interface IPieceProvider
{
    TetrominoType Next();
}
