// =====================================================================
// 文件定位：XmlHighScoreStore.cs —— 最高分 XML 持久化
// 功能定义：
//   - 将历史最高分读写到本地 XML；程序重启时自动读取并显示
// 依赖：无 Core 依赖
// 对外接口：
//   - int Load()
//   - void Save(int score)
// 关键约定：
//   - 存储路径使用 %APPDATA% 下的应用目录（避免安装目录不可写）
//   - 文件损坏/不存在时返回默认值 0，不抛异常
// 怎么用（用法示例）：
//   var store = new XmlHighScoreStore();
//   int high = store.Load();      // 启动时读取历史最高分
//   store.Save(newScore);         // 破纪录时保存
// =====================================================================

namespace Tetris.Wpf.Services;

public sealed class XmlHighScoreStore
{
}
