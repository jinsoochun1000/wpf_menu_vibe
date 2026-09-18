using System.Windows;
using System.Windows.Input;
using net10_antigravity2.ViewModels;

namespace net10_antigravity2;

/// <summary>
/// Interaction logic for MainWindow.xaml
/// </summary>
public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
    }

    private MainViewModel? ViewModel => DataContext as MainViewModel;

    /// <summary>
    /// 상단 메뉴에 마우스 진입 시 FullDown 드롭다운 패널 열기
    /// </summary>
    private void TopMenuItem_MouseEnter(object sender, MouseEventArgs e)
    {
        if (ViewModel != null)
        {
            ViewModel.IsFullDownOpen = true;
        }
    }

    /// <summary>
    /// 풀다운 패널 바깥의 딤(Dim) 영역 클릭 시 패널 닫기
    /// </summary>
    private void DimOverlay_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
    {
        if (ViewModel != null)
        {
            ViewModel.IsFullDownOpen = false;
        }
    }

    /// <summary>
    /// 풀다운 패널 영역을 벗어났을 때 자동으로 닫기
    /// </summary>
    private void FullDownMenu_MouseLeave(object sender, MouseEventArgs e)
    {
        if (ViewModel != null)
        {
            ViewModel.IsFullDownOpen = false;
        }
    }
}