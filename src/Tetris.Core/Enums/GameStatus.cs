// =====================================================================
// 文件定位：GameStatus.cs —— 游戏生命周期状态枚举
// 功能定义：
//   - 定义 Ready/Running/Paused/GameOver 四种状态，驱动 UI 与引擎行为
// 依赖：无
// 对外接口：
//   - enum GameStatus { Ready, Running, Paused, GameOver }
//       取值：Ready=已准备待开始；Running=进行中（唯一允许操作的状态）；
//             Paused=暂停；GameOver=结束（方块堆到顶）
// 关键约定：
//   - 仅 Running 状态下接受移动/旋转/下落等操作
//   - Paused 与 GameOver 均由命令（Pause / 触顶）驱动，Core 不依赖墙钟时间
// 怎么用（用法示例）：
//   if (state.Status == GameStatus.Running) { /* 仅此时允许移动/旋转 */ }
//   switch (state.Status) {
//       case GameStatus.GameOver: /* 显示结束画面 */ break;
//   }
// =====================================================================

namespace Tetris.Core.Enums;

public enum GameStatus
{
    Ready,
    Running,
    Paused,
    GameOver
}
