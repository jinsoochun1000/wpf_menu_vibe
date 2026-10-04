using System.Windows;
using System.Windows.Controls;
using net100_antigravity.ViewModels;
using net100_antigravity.Models;

namespace net100_antigravity;

/// <summary>
/// Interaction logic for MainWindow.xaml
/// </summary>
public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
        DataContext = new MainWindowViewModel();
    }

    private void TopMenu_Click(object sender, RoutedEventArgs e)
    {
        if (sender is MenuItem menuItem &&
            ItemsControl.ItemsControlFromItemContainer(menuItem) is Menu &&
            menuItem.DataContext is MenuItemModel selectedMenu)
        {
            ((MainWindowViewModel)DataContext).SelectedMenu = selectedMenu;
        }
    }
}