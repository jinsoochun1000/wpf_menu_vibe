using System.Windows;
using net10_codex.Services;
using net10_codex.ViewModels;

namespace net10_codex;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
        // DB 연동 시 IMenuService 구현체를 교체합니다.
        var viewModel = new MainViewModel(new SampleMenuService());
        DataContext = viewModel;
        Loaded += async (_, _) => await viewModel.LoadAsync();
    }
}
