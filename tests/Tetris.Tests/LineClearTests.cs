// =====================================================================
// 文件定位：LineClearTests.cs —— 消行单元测试
// 覆盖：单行、双行、多行消除及返回行数
// 被测接口（签名 + 断言要点）：
//   - Board.ClearFullLines() : int —— 构造含满行的棋盘，断言返回消除行数与上方下移正确
//   - Board.Lock(Tetromino piece) : void —— 用自定义 Shape 覆盖整行来构造满行
// 依赖：Tetris.Core.Models.Board、Tetris.Core.Models.Tetromino、
//       Tetris.Core.Models.Position、Tetris.Core.Enums.TetrominoType
// 约定：直接 new Tetromino(type, pos, 0, customCells) 构造覆盖整行的方块来填棋盘
// =====================================================================

namespace Tetris.Tests;

public class LineClearTests
{
}
