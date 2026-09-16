using System.Collections.ObjectModel;
using net10_claude.Models;

namespace net10_claude.Services;

// TODO: 현재는 하드코딩된 메뉴이며, 차후 DB의 메뉴 테이블을 조회하여
// 동일한 MenuNode 트리 구조로 매핑하도록 교체할 예정입니다.
public static class MenuProvider
{
    public static ObservableCollection<MenuNode> GetMenuTree()
    {
        var root = new ObservableCollection<MenuNode>();

        for (var i = 1; i <= 5; i++)
        {
            var parent = new MenuNode($"메뉴{i}");

            for (var j = 1; j <= 5; j++)
            {
                parent.Children.Add(new MenuNode($"메뉴{i}{j}", parent));
            }

            root.Add(parent);
        }

        return root;
    }
}
