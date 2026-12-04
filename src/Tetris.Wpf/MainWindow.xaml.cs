using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

// =====================================================================
// 文件定位：MainWindow.xaml.cs —— 主窗口（装配层）
// 功能定义：
//   - 组装引擎、输入、主循环、控件与存档；驱动单局/双人对战的完整运行流程
// 依赖接口用法（本文件装配并调用的外部接口）：
//   - GameEngine.NewGame() / Step(GameState, GameCommand) : GameState —— 单局驱动
//   - MatchEngine.NewMatch() / Step(MatchState, int, GameCommand) : MatchState —— 双人驱动
//   - GameLoop.Start(Pause/Resume/SetSpeed) —— 定时 Tick；其回调刷新界面
//   - InputManager.CommandReceived 事件 —— 收按键命令并路由给引擎
//   - GameBoardControl.SetState(Board, Tetromino?) —— 刷新棋盘（双人各一个实例）
//   - PiecePreviewControl.SetPiece(TetrominoType) —— 刷新 Next 预览
//   - HudControl.Update(GameState) —— 刷新分数/等级/行数
//   - XmlHighScoreStore.Load() : int / Save(int) : void —— 最高分持久化
//   - ReplayFileStore.Save / Load —— 回放存档（可选功能）
// 对外接口：
//   - MainWindow() —— 构造函数（调用 InitializeComponent 加载 XAML 并完成装配）
// 关键约定：
//   - 装配逻辑集中于此；各控件/服务保持单一职责，不在此之外串联
// =====================================================================

namespace Tetris.Wpf;

/// <summary>
/// Interaction logic for MainWindow.xaml
/// </summary>
public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
    }
}