// =====================================================================
// 文件定位：ReplayFileStore.cs —— 回放文件读写
// 功能定义：
//   - ReplayData 的序列化与反序列化（文件 IO）
// 依赖接口用法（本文件读写的外部类型）：
//   - ReplayData —— 含 Seeds (IReadOnlyList<int>) 与 Commands (IReadOnlyList<ReplayCommand>)
//   - ReplayCommand —— 含 Tick / PlayerIndex / Command
//   - 说明：只做序列化/反序列化与文件 IO，不参与回放逻辑；格式采用 JSON
// 对外接口：
//   - void Save(ReplayData data, string path)
//       参数：data 要保存的回放数据；path 目标文件路径
//   - ReplayData Load(string path)
//       参数：path 回放文件路径；返回反序列化后的 ReplayData（供 ReplayPlayer 重放）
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
