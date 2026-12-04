// =====================================================================
// 文件定位：GameRules.cs —— 游戏规则与参数集中地
// 功能定义：
//   - 集中定义棋盘尺寸、计分、升级、下落速度、垃圾行等所有数值规则
// 依赖：无（纯常量与公式）
// 对外接口：
//   - 常量：BoardWidth、BoardHeight、ScorePerLine、LinesPerLevel、
//           InitialDropIntervalMs、DropSpeedFactor
//   - ScoreForLines(int lines) : int
//   - LevelForLines(int totalLines) : int
//   - DropIntervalMs(int level) : int
//   - GarbageLinesFor(int clearedLines) : int
// 关键约定：
//   - 所有尺寸/数值只在此定义，禁止其他模块写魔法数字
//   - 计分为 100×k、与等级无关；等级只影响下落速度
// 怎么用（用法示例）：
//   int score = GameRules.ScoreForLines(4);   // 一次消 4 行 → 400 分
//   int level = GameRules.LevelForLines(25);  // 累计消 25 行 → 3 级
//   int ms    = GameRules.DropIntervalMs(level); // 该等级的下落间隔（毫秒）
// =====================================================================

namespace Tetris.Core.Engine;

public static class GameRules
{
    public const int BoardWidth = 12;
    public const int BoardHeight = 16;

    // 计分：一次消除 k 行得 100 × k 分（与等级无关）
    public const int ScorePerLine = 100;

    // 每累计消除 LinesPerLevel 行升 1 级
    public const int LinesPerLevel = 10;

    // 下落速度：初始间隔 + 每级衰减系数
    public const int InitialDropIntervalMs = 800;
    public const double DropSpeedFactor = 0.85;

    public static int ScoreForLines(int lines) => lines * ScorePerLine;

    public static int LevelForLines(int totalLines) => totalLines / LinesPerLevel + 1;

    public static int DropIntervalMs(int level) =>
        (int)(InitialDropIntervalMs * Math.Pow(DropSpeedFactor, level - 1));

    // 双人对战：一次消多行时向对方送入的垃圾行数
    public static int GarbageLinesFor(int clearedLines) => clearedLines switch
    {
        2 => 1,
        3 => 2,
        4 => 4,
        _ => 0
    };
}
