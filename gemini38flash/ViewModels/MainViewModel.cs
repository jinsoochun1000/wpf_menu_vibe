using System.Collections.ObjectModel;
using System.Windows.Input;
using net10_antigravity2.Models;
using net10_antigravity2.Services;

namespace net10_antigravity2.ViewModels;

public class MainViewModel : ViewModelBase
{
    private readonly IMenuService _menuService;

    private ObservableCollection<MenuItemModel> _topMenus = [];
    private ObservableCollection<MenuItemModel> _subMenus = [];
    private MenuItemModel? _selectedTopMenu;
    private MenuItemModel? _selectedSubMenu;
    private bool _isFullDownOpen;
    private string _currentStatusMessage = "시스템이 정상 가동 중입니다.";

    public MainViewModel(IMenuService menuService)
    {
        _menuService = menuService;

        // Commands
        SelectTopMenuCommand = new RelayCommand<MenuItemModel>(OnSelectTopMenu);
        SelectSubMenuCommand = new RelayCommand<MenuItemModel>(OnSelectSubMenu);
        ToggleFullDownCommand = new RelayCommand(OnToggleFullDown);
        OpenFullDownCommand = new RelayCommand(() => IsFullDownOpen = true);
        CloseFullDownCommand = new RelayCommand(() => IsFullDownOpen = false);

        // 초기 데이터 로드
        LoadMenus();
    }

    public MainViewModel() : this(new MockMenuService())
    {
    }

    #region Properties

    /// <summary>
    /// 상단 대분류 메뉴 컬렉션 (메뉴1 ~ 메뉴5)
    /// </summary>
    public ObservableCollection<MenuItemModel> TopMenus
    {
        get => _topMenus;
        set => SetProperty(ref _topMenus, value);
    }

    /// <summary>
    /// 좌측 네비게이션에 바인딩될 현재 상단 메뉴의 소속 하위 메뉴 목록
    /// </summary>
    public ObservableCollection<MenuItemModel> SubMenus
    {
        get => _subMenus;
        set => SetProperty(ref _subMenus, value);
    }

    /// <summary>
    /// 현재 선택된 상단 대분류 메뉴
    /// </summary>
    public MenuItemModel? SelectedTopMenu
    {
        get => _selectedTopMenu;
        set
        {
            if (SetProperty(ref _selectedTopMenu, value))
            {
                UpdateTopMenuSelection(value);
                UpdateSubMenusForTopMenu(value);
                OnPropertyChanged(nameof(BreadcrumbText));
                OnPropertyChanged(nameof(SelectedTopMenuTitle));
            }
        }
    }

    /// <summary>
    /// 현재 선택된 좌측 소분류 메뉴
    /// </summary>
    public MenuItemModel? SelectedSubMenu
    {
        get => _selectedSubMenu;
        set
        {
            if (SetProperty(ref _selectedSubMenu, value))
            {
                UpdateSubMenuSelection(value);
                OnPropertyChanged(nameof(BreadcrumbText));
                OnPropertyChanged(nameof(CurrentViewTitle));
            }
        }
    }

    /// <summary>
    /// 상단 전체 풀다운(Full-Down Mega Menu) 열림 여부
    /// </summary>
    public bool IsFullDownOpen
    {
        get => _isFullDownOpen;
        set => SetProperty(ref _isFullDownOpen, value);
    }

    /// <summary>
    /// 상태바 메시지
    /// </summary>
    public string CurrentStatusMessage
    {
        get => _currentStatusMessage;
        set => SetProperty(ref _currentStatusMessage, value);
    }

    /// <summary>
    /// 좌측 메뉴 상단에 표시될 헤더 타이틀
    /// </summary>
    public string SelectedTopMenuTitle => SelectedTopMenu != null
        ? $"{SelectedTopMenu.MenuName} 하위 메뉴"
        : "메뉴 목록";

    /// <summary>
    /// 현재 화면 제목
    /// </summary>
    public string CurrentViewTitle => SelectedSubMenu != null
        ? $"{SelectedSubMenu.MenuName} 상세 화면"
        : "메인 대시보드";

    /// <summary>
    /// 현재 위치 네비게이션 텍스트 (예: 홈 > 메뉴1 > 메뉴12)
    /// </summary>
    public string BreadcrumbText
    {
        get
        {
            if (SelectedTopMenu != null && SelectedSubMenu != null)
                return $"홈 > {SelectedTopMenu.MenuName} > {SelectedSubMenu.MenuName}";
            if (SelectedTopMenu != null)
                return $"홈 > {SelectedTopMenu.MenuName}";
            return "홈";
        }
    }

    #endregion

    #region Commands

    public ICommand SelectTopMenuCommand { get; }
    public ICommand SelectSubMenuCommand { get; }
    public ICommand ToggleFullDownCommand { get; }
    public ICommand OpenFullDownCommand { get; }
    public ICommand CloseFullDownCommand { get; }

    #endregion

    #region Methods

    private void LoadMenus()
    {
        var items = _menuService.GetMenuItems();
        TopMenus = new ObservableCollection<MenuItemModel>(items);

        // 첫 번째 상단 메뉴 기본 선택
        if (TopMenus.Count > 0)
        {
            SelectTopMenu(TopMenus[0]);
        }
    }

    private void OnSelectTopMenu(MenuItemModel? menu)
    {
        if (menu == null) return;
        SelectTopMenu(menu);
        IsFullDownOpen = false; // 풀다운 메뉴 닫기
    }

    private void OnSelectSubMenu(MenuItemModel? subMenu)
    {
        if (subMenu == null) return;

        // 만약 풀다운 메뉴에서 다른 상위 메뉴에 속한 하위 메뉴를 클릭했을 경우 상위 메뉴도 함께 전환
        if (!string.IsNullOrEmpty(subMenu.ParentId) &&
            (SelectedTopMenu == null || SelectedTopMenu.MenuId != subMenu.ParentId))
        {
            var parent = TopMenus.FirstOrDefault(m => m.MenuId == subMenu.ParentId);
            if (parent != null)
            {
                SelectedTopMenu = parent;
            }
        }

        SelectedSubMenu = subMenu;
        IsFullDownOpen = false; // 선택 후 풀다운 닫기
        CurrentStatusMessage = $"'{subMenu.MenuName}' 화면이 활성화되었습니다.";
    }

    private void SelectTopMenu(MenuItemModel menu)
    {
        SelectedTopMenu = menu;

        // 소속 하위 메뉴 중 첫 번째 항목 자동 선택
        if (SubMenus.Count > 0)
        {
            SelectedSubMenu = SubMenus[0];
        }
        else
        {
            SelectedSubMenu = null;
        }

        CurrentStatusMessage = $"'{menu.MenuName}' 영역으로 이동했습니다.";
    }

    private void UpdateSubMenusForTopMenu(MenuItemModel? topMenu)
    {
        if (topMenu != null && topMenu.Children != null)
        {
            SubMenus = new ObservableCollection<MenuItemModel>(topMenu.Children);
        }
        else
        {
            SubMenus.Clear();
        }
    }

    private void UpdateTopMenuSelection(MenuItemModel? selected)
    {
        foreach (var item in TopMenus)
        {
            item.IsSelected = (item == selected);
        }
    }

    private void UpdateSubMenuSelection(MenuItemModel? selected)
    {
        foreach (var item in SubMenus)
        {
            item.IsSelected = (item == selected);
        }

        // 전체 풀다운 내부의 하위메뉴들도 동기화
        foreach (var top in TopMenus)
        {
            foreach (var child in top.Children)
            {
                child.IsSelected = (child == selected);
            }
        }
    }

    private void OnToggleFullDown()
    {
        IsFullDownOpen = !IsFullDownOpen;
    }

    #endregion
}
