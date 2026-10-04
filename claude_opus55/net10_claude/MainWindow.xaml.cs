using System.Windows;
using System.Windows.Controls;
using net10_claude.Models;
using net10_claude.ViewModels;

namespace net10_claude;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
        DataContext = new MainViewModel();
    }

    // 상단 풀다운 메뉴가 열릴 때 해당 최상위 메뉴를 좌측 메뉴 필터 기준으로 지정한다.
    private void TopMenuItem_SubmenuOpened(object sender, RoutedEventArgs e)
    {
        if (sender is MenuItem { DataContext: MenuNode node } && DataContext is MainViewModel viewModel)
        {
            viewModel.SelectTopMenu(node);
        }
    }
}
