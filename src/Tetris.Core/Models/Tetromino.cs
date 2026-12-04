// =====================================================================
// 文件定位：Tetromino.cs —— 方块（形状 + 位置 + 旋转态）
// 功能定义：
//   - 描述一个活动方块：类型、位置、旋转态，以及当前旋转态占用的格子
// 依赖接口用法（本文件引用的外部类型与方式）：
//   - TetrominoType（Enums）—— 方块种类枚举（I/O/T/S/Z/J/L）
//       用法：作为 Type 属性的类型，以及工厂按种类取形状的索引
//   - Position（Models）—— readonly record struct Position(int X, int Y)，值语义
//       用法：new Position(5, 0) 构造；p with { Y = p.Y + 1 } 生成下移坐标
//   - 说明：本文件不调用其他文件的方法，仅声明式引用以上两个类型
// 对外接口：
//   - Tetromino(TetrominoType type, Position position, int rotation,
//               IReadOnlyList<Position> shape)
//       参数：type 方块种类；position 锚点位置（左上角）；rotation 旋转态 0~3；
//             shape 当前旋转态的相对坐标点阵（相对 position）
//   - Type : TetrominoType —— 只读，方块种类
//   - Position : Position —— 只读，锚点位置
//   - Rotation : int —— 只读，旋转态 0~3
//   - Shape : IReadOnlyList<Position> —— 只读，当前旋转态的相对坐标
//   - Cells : IEnumerable<Position> —— 只读，当前旋转态的绝对坐标（Shape + Position）
//   - Move(int dx, int dy) : Tetromino —— 平移 dx 列 / dy 行，返回新实例，原实例不变
//   - Rotate(int direction) : Tetromino —— direction +1 顺时针 / -1 逆时针，返回新实例
//   - Clone() : Tetromino —— 返回与本实例状态相同的新实例
// 关键约定：
//   - 不可变：Move/Rotate 不修改原方块；失败时由引擎决定不采用返回的新实例
//   - Shape 为相对 Position 的坐标；七种形状与 4 个旋转态由 TetrominoFactory 预定义
// 怎么用（用法示例）：
//   var piece = TetrominoFactory.Create(TetrominoType.T, new Position(5, 0));
//   var moved   = piece.Move(-1, 0);   // 左移一格，返回新实例，piece 不变
//   var rotated = piece.Rotate(+1);    // 顺时针旋转，返回新实例
//   foreach (var cell in piece.Cells) { /* 当前旋转态的绝对坐标 */ }
// =====================================================================

using Tetris.Core.Enums;

namespace Tetris.Core.Models;

public sealed class Tetromino
{
    public TetrominoType Type { get; }
    public Position Position { get; }
    public int Rotation { get; }
    public IReadOnlyList<Position> Shape { get; }

    public Tetromino(TetrominoType type, Position position, int rotation, IReadOnlyList<Position> shape)
    {
        Type = type;
        Position = position;
        Rotation = rotation;
        Shape = shape;
    }

    public IEnumerable<Position> Cells => Shape.Select(p => new Position(Position.X + p.X, Position.Y + p.Y));

    public Tetromino Move(int dx, int dy) =>
        new(Type, new Position(Position.X + dx, Position.Y + dy), Rotation, Shape);

    public Tetromino Rotate(int direction) =>
        throw new NotImplementedException();

    public Tetromino Clone() =>
        new(Type, Position, Rotation, Shape);
}
