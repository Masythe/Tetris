// =====================================================================
// 文件定位：ScoreTests.cs —— 计分单元测试
// 覆盖：消行计分（100×k），与等级无关
// 被测接口（签名 + 断言要点）：
//   - static int GameRules.ScoreForLines(int lines) —— 传入 0~4，断言返回 0/100/200/300/400
// 依赖：Tetris.Core.Engine.GameRules
// 约定：纯函数，直接断言返回值；验证与等级无关（固定任意 level 比较）
// =====================================================================

namespace Tetris.Tests;

public class ScoreTests
{
}
