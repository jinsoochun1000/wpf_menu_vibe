using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows.Input;
using net10_claude.Common;
using net10_claude.Models;
using net10_claude.Services;

namespace net10_claude.ViewModels;

public class MainViewModel : INotifyPropertyChanged
{
    private string _selectedPath = "메뉴를 선택하세요.";
    private MenuNode? _selectedTopMenu;

    public ObservableCollection<MenuNode> MenuItems { get; }

    public string SelectedPath
    {
        get => _selectedPath;
        private set => SetField(ref _selectedPath, value);
    }

    // 상단에서 선택(오픈)된 최상위 메뉴. 좌측 메뉴는 이 메뉴의 하위 메뉴만 표시한다.
    public MenuNode? SelectedTopMenu
    {
        get => _selectedTopMenu;
        private set => SetField(ref _selectedTopMenu, value);
    }

    public ICommand SelectMenuCommand { get; }

    public MainViewModel()
    {
        MenuItems = MenuProvider.GetMenuTree();
        SelectMenuCommand = new RelayCommand<MenuNode>(OnMenuSelected);
        SelectedTopMenu = MenuItems.FirstOrDefault();
    }

    public void SelectTopMenu(MenuNode node)
    {
        var top = node;
        while (top.Parent is not null)
        {
            top = top.Parent;
        }

        SelectedTopMenu = top;
    }

    private void OnMenuSelected(MenuNode? node)
    {
        if (node is null)
        {
            return;
        }

        SelectedPath = node.BreadcrumbPath;
        SelectTopMenu(node);
    }

    public event PropertyChangedEventHandler? PropertyChanged;

    private void SetField<T>(ref T field, T value, [CallerMemberName] string? propertyName = null)
    {
        if (Equals(field, value))
        {
            return;
        }

        field = value;
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}
