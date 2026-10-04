using System.Collections.ObjectModel;

namespace net10_claude.Models;

public class MenuNode
{
    public string Header { get; }
    public MenuNode? Parent { get; }
    public ObservableCollection<MenuNode> Children { get; } = new();

    public MenuNode(string header, MenuNode? parent = null)
    {
        Header = header;
        Parent = parent;
    }

    public string BreadcrumbPath =>
        Parent is null ? Header : $"{Parent.BreadcrumbPath} > {Header}";
}
