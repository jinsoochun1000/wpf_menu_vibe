using net10_cursor.Infrastructure;
using net10_cursor.Models;

namespace net10_cursor.ViewModels;

public sealed class MenuItemViewModel(MenuRecord record) : ObservableObject
{
    public string Id => record.Id;
    public string Name => record.Name;
    public MenuItemViewModel? Parent { get; init; }
    public List<MenuItemViewModel> Children { get; } = [];
    private bool _isSelected;
    public bool IsSelected { get => _isSelected; set => SetProperty(ref _isSelected, value); }
    private bool _isExpanded;
    public bool IsExpanded { get => _isExpanded; set => SetProperty(ref _isExpanded, value); }
}
