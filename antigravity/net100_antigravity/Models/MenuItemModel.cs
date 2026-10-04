using System.Collections.ObjectModel;

namespace net100_antigravity.Models;

public sealed class MenuItemModel
{
    public string Name { get; init; } = string.Empty;

    public string Description { get; init; } = string.Empty;

    public ObservableCollection<MenuItemModel> Children { get; } = [];
}
