using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using net100_antigravity.Models;

namespace net100_antigravity.ViewModels;

public sealed class MainWindowViewModel : INotifyPropertyChanged
{
    private MenuItemModel? selectedMenu;

    public MainWindowViewModel()
    {
        Menus = BuildMenus();
        SelectedMenu = Menus[0];
    }

    public ObservableCollection<MenuItemModel> Menus { get; }

    public MenuItemModel? SelectedMenu
    {
        get => selectedMenu;
        set
        {
            if (ReferenceEquals(selectedMenu, value))
            {
                return;
            }

            selectedMenu = value;
            OnPropertyChanged();
        }
    }

    public event PropertyChangedEventHandler? PropertyChanged;

    private static ObservableCollection<MenuItemModel> BuildMenus()
    {
        var menus = new ObservableCollection<MenuItemModel>();

        for (var menuIndex = 1; menuIndex <= 5; menuIndex++)
        {
            var menu = new MenuItemModel
            {
                Name = $"메뉴{menuIndex}",
                Description = $"메뉴{menuIndex}의 업무를 선택하세요."
            };

            for (var itemIndex = 1; itemIndex <= 5; itemIndex++)
            {
                menu.Children.Add(new MenuItemModel
                {
                    Name = $"메뉴{menuIndex}{itemIndex}",
                    Description = $"{menu.Name} · 메뉴{menuIndex}{itemIndex}"
                });
            }

            menus.Add(menu);
        }

        return menus;
    }

    private void OnPropertyChanged([CallerMemberName] string? propertyName = null)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}
