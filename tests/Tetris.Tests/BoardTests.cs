// =====================================================================
// 文件定位：BoardTests.cs —— 棋盘单元测试
// 覆盖：棋盘尺寸、固定方块写入、越界判断、深拷贝
// 被测接口（签名 + 断言要点）：
//   - Board(int width, int height) —— 构造后断言 Width/Height 等于传入值（用 GameRules 常量）
//   - Board.this[int x, int y] : TetrominoType? —— Lock 后读取，断言格子类型正确；空格为 null
//   - Board.InBounds(int x, int y) : bool —— 边界内/外各取点断言
//   - Board.IsEmpty(int x, int y) : bool —— 空格 true、占用后 false
//   - Board.Lock(Tetromino piece) : void —— 用自定义 Shape 的 Tetromino 覆盖若干格后断言写入
//   - Board.ClearFullLines() : int —— 构造满行后断言返回消除行数
//   - Board.Clone() : Board —— 改副本的格子后断言原棋盘不变
// 依赖：Tetris.Core.Models.Board、Tetris.Core.Engine.GameRules、
//       Tetris.Core.Engine.TetrominoFactory（造方块）、Tetris.Core.Enums.TetrominoType
// 约定：测试不引入随机；棋盘填格通过 Lock 自定义 Shape 的 Tetromino 完成
// =====================================================================

namespace Tetris.Tests;

public class BoardTests
{
}
