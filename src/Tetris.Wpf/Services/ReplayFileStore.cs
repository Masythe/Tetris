// =====================================================================
// 文件定位：ReplayFileStore.cs —— 回放文件读写
// 功能定义：
//   - ReplayData 的序列化与反序列化（文件 IO）
// 依赖：
//   - Tetris.Core.Engine.ReplayData 及相关类型
// 对外接口：
//   - void Save(ReplayData data, string path)
//   - ReplayData Load(string path)
// 关键约定：
//   - 仅做 IO，不参与回放逻辑；格式可采用 JSON
//   - 序列化需完整覆盖 Seeds 与命令序列（含 PlayerIndex）
// 怎么用（用法示例）：
//   var store = new ReplayFileStore();
//   store.Save(replayData, "replay.json");
//   ReplayData data = store.Load("replay.json"); // 供 ReplayPlayer 重放
// =====================================================================

namespace Tetris.Wpf.Services;

public sealed class ReplayFileStore
{
}
