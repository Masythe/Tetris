// =====================================================================
// 文件定位：Board.cs —— 棋盘（固定方块网格）
// 功能定义：
//   - 维护网格并保存已固定方块；支持锁定、消行、插入垃圾行、深拷贝
// 依赖：
//   - TetrominoType（Enums）
// 对外接口：
//   - Board(int width, int height)
//   - this[int x, int y] : TetrominoType? —— 只读索引器
//   - InBounds(int x, int y) : bool
//   - IsEmpty(int x, int y) : bool
//   - Lock(Tetromino piece) —— 将方块写入网格
//   - ClearFullLines() : int —— 消除满行并返回消除行数
//   - AddGarbageLine(int holeColumn) —— 底部插入一行垃圾行（仅该列为空），整体上移
//   - Clone() : Board
// 关键约定：
//   - 尺寸来自 GameRules.BoardWidth/BoardHeight，本类不写死常量
//   - 网格存储 TetrominoType?（null=空），不含颜色信息
//   - 垃圾行空洞列由上层决定（对战随机、但需确定性，见 MatchEngine）
// 怎么用（用法示例）：
//   var board = new Board(GameRules.BoardWidth, GameRules.BoardHeight);
//   board.Lock(piece);                    // 固定当前方块到网格
//   int cleared = board.ClearFullLines(); // 消满行，返回消除行数
//   board.AddGarbageLine(3);              // 底部插入一行垃圾行（第 3 列留空）
//   if (board.IsEmpty(x, y)) { /* 该格为空 */ }
// =====================================================================

using Tetris.Core.Enums;

namespace Tetris.Core.Models;

public sealed class Board
{
    private readonly TetrominoType?[,] _cells;

    public int Width { get; }
    public int Height { get; }

    public Board(int width, int height)
    {
        Width = width;
        Height = height;
        _cells = new TetrominoType?[width, height];
    }

    public TetrominoType? this[int x, int y] => _cells[x, y];

    public bool InBounds(int x, int y) => x >= 0 && x < Width && y >= 0 && y < Height;

    public bool IsEmpty(int x, int y) => _cells[x, y] is null;

    public Board Clone()
    {
        var copy = new Board(Width, Height);
        Array.Copy(_cells, copy._cells, _cells.Length);
        return copy;
    }

    public void Lock(Tetromino piece) =>
        throw new NotImplementedException();

    public int ClearFullLines() =>
        throw new NotImplementedException();

    public void AddGarbageLine(int holeColumn) =>
        throw new NotImplementedException();
}
