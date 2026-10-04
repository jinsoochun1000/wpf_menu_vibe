using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace net10_antigravity2.Models;

/// <summary>
/// DB 메뉴 테이블과 1:1 매핑 및 계층 구조를 지원하는 메뉴 모델 클래스
/// </summary>
public class MenuItemModel : INotifyPropertyChanged
{
    private string _menuId = string.Empty;
    private string? _parentId;
    private string _menuName = string.Empty;
    private string _description = string.Empty;
    private string _iconData = string.Empty;
    private int _sortOrder;
    private bool _isSelected;
    private ObservableCollection<MenuItemModel> _children = [];

    public event PropertyChangedEventHandler? PropertyChanged;

    /// <summary>
    /// 메뉴 고유 ID (예: DB의 MENU_ID)
    /// </summary>
    public string MenuId
    {
        get => _menuId;
        set => SetField(ref _menuId, value);
    }

    /// <summary>
    /// 상위 메뉴 ID (예: DB의 PARENT_MENU_ID, 대분류인 경우 null)
    /// </summary>
    public string? ParentId
    {
        get => _parentId;
        set => SetField(ref _parentId, value);
    }

    /// <summary>
    /// 메뉴 표시 명칭 (예: DB의 MENU_NAME)
    /// </summary>
    public string MenuName
    {
        get => _menuName;
        set => SetField(ref _menuName, value);
    }

    /// <summary>
    /// 메뉴 상세 설명 (툴팁 및 안내 문구용)
    /// </summary>
    public string Description
    {
        get => _description;
        set => SetField(ref _description, value);
    }

    /// <summary>
    /// XAML Path Icon 데이터 (StreamGeometry 형식의 SVG 패스)
    /// </summary>
    public string IconData
    {
        get => _iconData;
        set => SetField(ref _iconData, value);
    }

    /// <summary>
    /// 정렬 순서 (예: DB의 SORT_ORDER)
    /// </summary>
    public int SortOrder
    {
        get => _sortOrder;
        set => SetField(ref _sortOrder, value);
    }

    /// <summary>
    /// 현재 메뉴의 선택 상태 (UI 하이라이트 연동)
    /// </summary>
    public bool IsSelected
    {
        get => _isSelected;
        set => SetField(ref _isSelected, value);
    }

    /// <summary>
    /// 하위 메뉴 컬렉션
    /// </summary>
    public ObservableCollection<MenuItemModel> Children
    {
        get => _children;
        set => SetField(ref _children, value);
    }

    /// <summary>
    /// 하위 메뉴 보유 여부
    /// </summary>
    public bool HasChildren => Children.Count > 0;

    protected void OnPropertyChanged([CallerMemberName] string? propertyName = null)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }

    protected bool SetField<T>(ref T field, T value, [CallerMemberName] string? propertyName = null)
    {
        if (EqualityComparer<T>.Default.Equals(field, value)) return false;
        field = value;
        OnPropertyChanged(propertyName);
        return true;
    }
}
