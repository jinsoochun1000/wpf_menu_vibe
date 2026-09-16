using System.Collections.ObjectModel;
using System.Windows.Input;
using net10_cursor.Infrastructure;
using net10_cursor.Models;
using net10_cursor.Services;

namespace net10_cursor.ViewModels;

public sealed class MainViewModel : ObservableObject
{
    private readonly IMenuService _menuService;
    public ObservableCollection<MenuItemViewModel> Menus { get; } = [];
    public ICommand ToggleFullMenuCommand { get; }
    public ICommand CloseFullMenuCommand { get; }
    public ICommand SelectMenuCommand { get; }
    public ICommand OpenGroupCommand { get; }

    public MainViewModel(IMenuService menuService)
    {
        _menuService = menuService;
        ToggleFullMenuCommand = new RelayCommand(_ => IsFullMenuOpen = !IsFullMenuOpen);
        CloseFullMenuCommand = new RelayCommand(_ => IsFullMenuOpen = false);
        SelectMenuCommand = new RelayCommand(item => { if (item is MenuItemViewModel menu) Select(menu); });
        OpenGroupCommand = new RelayCommand(item => { if (item is MenuItemViewModel group) OpenGroup(group); });
    }

    private bool _isFullMenuOpen;
    public bool IsFullMenuOpen { get => _isFullMenuOpen; set => SetProperty(ref _isFullMenuOpen, value); }
    private MenuItemViewModel? _selectedMenu;
    public MenuItemViewModel? SelectedMenu { get => _selectedMenu; private set => SetProperty(ref _selectedMenu, value); }
    private MenuItemViewModel? _activeGroup;
    public MenuItemViewModel? ActiveGroup { get => _activeGroup; private set => SetProperty(ref _activeGroup, value); }
    public string Breadcrumb => SelectedMenu is null ? "메뉴를 선택해 주세요" : $"{SelectedMenu.Parent?.Name}  /  {SelectedMenu.Name}";
    public int MenuCount => Menus.Sum(group => group.Children.Count);
    private string _status = "메뉴를 불러오는 중입니다.";
    public string Status { get => _status; private set => SetProperty(ref _status, value); }

    public async Task LoadAsync()
    {
        try
        {
            var records = await _menuService.GetMenusAsync();
            var groups = BuildMenus(records);
            Menus.Clear();
            foreach (var group in groups) Menus.Add(group);
            OnPropertyChanged(nameof(MenuCount));
            var first = Menus.SelectMany(group => group.Children).FirstOrDefault();
            if (first is not null) Select(first);
            else ActiveGroup = Menus.FirstOrDefault();
            Status = first is null ? "등록된 하위 메뉴가 없습니다." : "메뉴를 선택하여 작업을 시작하세요.";
        }
        catch (Exception)
        {
            Status = "메뉴를 불러오지 못했습니다. 메뉴 데이터와 연결 상태를 확인해 주세요.";
        }
    }

    // 현재 화면은 2단계 메뉴 구조를 사용합니다. 잘못된 관계를 조용히 누락하지 않습니다.
    public static IReadOnlyList<MenuItemViewModel> BuildMenus(IReadOnlyList<MenuRecord> records)
    {
        if (records.Any(r => string.IsNullOrWhiteSpace(r.Id) || string.IsNullOrWhiteSpace(r.Name)))
            throw new ArgumentException("메뉴 ID와 명칭은 필수입니다.");
        var lookup = records.ToDictionary(r => r.Id);
        foreach (var record in records.Where(r => r.ParentId is not null))
            if (!lookup.TryGetValue(record.ParentId!, out var parent) || parent.ParentId is not null)
                throw new ArgumentException("하위 메뉴는 최상위 메뉴를 부모로 지정해야 합니다.");

        return records.Where(r => r.ParentId is null).OrderBy(r => r.SortOrder).ThenBy(r => r.Id)
            .Select(record =>
            {
                var group = new MenuItemViewModel(record);
                group.Children.AddRange(records.Where(r => r.ParentId == record.Id)
                    .OrderBy(r => r.SortOrder).ThenBy(r => r.Id)
                    .Select(child => new MenuItemViewModel(child) { Parent = group }));
                return group;
            }).ToList();
    }

    private void OpenGroup(MenuItemViewModel item)
    {
        var group = item.Parent ?? item;
        if (SelectedMenu?.Parent != group)
        {
            var first = group.Children.FirstOrDefault();
            if (first is not null)
            {
                Select(first);
                return;
            }
        }

        SetActiveGroup(group);
    }

    private void Select(MenuItemViewModel menu)
    {
        if (menu.Parent is null) return;
        foreach (var group in Menus)
        {
            group.IsSelected = group == menu.Parent;
            group.IsExpanded = group == menu.Parent;
            foreach (var child in group.Children) child.IsSelected = child == menu;
        }
        ActiveGroup = menu.Parent;
        SelectedMenu = menu;
        OnPropertyChanged(nameof(Breadcrumb));
        IsFullMenuOpen = false;
    }

    private void SetActiveGroup(MenuItemViewModel? group)
    {
        ActiveGroup = group;
        foreach (var item in Menus)
        {
            item.IsSelected = item == group;
            item.IsExpanded = item == group;
        }
    }
}
