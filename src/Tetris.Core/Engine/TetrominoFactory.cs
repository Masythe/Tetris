// =====================================================================
// 文件定位：TetrominoFactory.cs —— 方块工厂
// 功能定义：
//   - 维护七种方块的形状（含 4 个旋转态点阵），在出生位置创建方块
// 依赖接口用法（本文件实际调用的外部接口）：
//   - TetrominoType（Enums）—— 按 type 查预定义形状表
//   - Position（Models）—— 作为方块锚点：new Position(spawn.X, spawn.Y)
//   - Tetromino 构造函数（Models）—— new Tetromino(type, position, rotation, shape)
//       参数：type 种类；position 锚点；rotation 初始旋转态 0；shape 对应点阵
// 对外接口：
//   - static Tetromino Create(TetrominoType type, Position spawn)
//       参数：type 要创建的方块种类；spawn 出生位置（锚点坐标）
//       返回：旋转态为 0 的新方块实例；七种形状与 4 个旋转态点阵由本类预定义
// 关键约定：
//   - 旋转采用预定义点阵（4 个旋转态），不做矩阵运算
//   - 不实现 wall kick：贴墙/重叠时旋转直接失败（由引擎回退）
//   - 出生位置与初始旋转态由本类约定
// 怎么用（用法示例）：
//   var piece = TetrominoFactory.Create(TetrominoType.I, new Position(5, 0));
//   var rotated = piece.Rotate(+1); // 后续用 piece.Move/Rotate 平移旋转
// =====================================================================

using Tetris.Core.Enums;
using Tetris.Core.Models;

namespace Tetris.Core.Engine;

public static class TetrominoFactory
{
    public static Tetromino Create(TetrominoType type, Position spawn) =>
        throw new NotImplementedException();
}
