// =====================================================================
// 文件定位：LevelTests.cs —— 等级规则单元测试
// 覆盖：累计消行升级、下落速度随等级变化
// 被测接口（签名 + 断言要点）：
//   - static int GameRules.LevelForLines(int totalLines) —— 累计消行数推等级（每 10 行升 1 级）
//   - static int GameRules.DropIntervalMs(int level) —— 等级越高返回间隔越小
//       断言：LevelForLines(0)=1、LevelForLines(10)=2；DropIntervalMs 随 level 单调递减
// 依赖：Tetris.Core.Engine.GameRules
// 约定：纯函数，直接断言返回值
// =====================================================================

namespace Tetris.Tests;

public class LevelTests
{
}
