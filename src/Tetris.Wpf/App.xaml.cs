using System.Configuration;
using System.Data;
using System.Windows;

// =====================================================================
// 文件定位：App.xaml.cs —— 应用入口（Application 子类的代码隐藏）
// 功能定义：
//   - WPF 应用的启动入口；资源字典合并在 App.xaml 中完成（Colors.xaml / Styles.xaml）
// 依赖：
//   - Resources/Colors.xaml、Resources/Styles.xaml（在 App.xaml 中以 MergedDictionaries 合并）
// 对外接口：无公共 API —— 由 WPF 框架实例化并启动 MainWindow
// 关键约定：
//   - 本文件只放启动级逻辑；游戏装配在 MainWindow 中进行
// =====================================================================

namespace Tetris.Wpf;

/// <summary>
/// Interaction logic for App.xaml
/// </summary>
public partial class App : Application
{
}

