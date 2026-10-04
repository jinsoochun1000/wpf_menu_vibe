using System.Windows;
using net10_cursor;
using net10_cursor.Models;
using net10_cursor.Services;
using net10_cursor.ViewModels;

internal static class Program
{
    [STAThread]
    private static int Main()
    {
        try
        {
            var vm = new MainViewModel(new SampleMenuService());
            vm.LoadAsync().GetAwaiter().GetResult();
            Check(vm.Menus.Count == 5 && vm.MenuCount == 25, "5 groups / 25 children");
            Check(vm.SelectedMenu?.Name == "메뉴11", "Initial selection");
            Check(vm.ActiveGroup?.Name == "메뉴1" && vm.ActiveGroup!.Children.All(c => c.Parent == vm.ActiveGroup), "Initial left shows 메뉴1 children");
            foreach (var group in vm.Menus)
            {
                vm.OpenGroupCommand.Execute(group);
                Check(vm.ActiveGroup == group, "Active group follows top menu");
                Check(group.Children.Count == 5 && group.Children.All(c => c.Parent == group), "Left shows only selected group children");
                Check(group.IsSelected && vm.Menus.Count(g => g.IsSelected) == 1, "Single selected top group");
                Check(vm.SelectedMenu?.Parent == group, "Selected child belongs to top group");
                Check(!vm.IsFullMenuOpen, "Top group click does not open FullDown");
                var current = vm.SelectedMenu;
                vm.OpenGroupCommand.Execute(group);
                Check(vm.SelectedMenu == current, "Re-selecting the same group keeps the current child");
                foreach (var child in group.Children)
                {
                    vm.SelectMenuCommand.Execute(child);
                    Check(vm.SelectedMenu == child && vm.Breadcrumb == $"{group.Name}  /  {child.Name}", "Selection and breadcrumb");
                    Check(vm.ActiveGroup == group, "Left stays on selected group after child click");
                    Check(!vm.IsFullMenuOpen && group.IsSelected && group.IsExpanded, "Selection closes full menu and expands parent");
                    Check(vm.Menus.SelectMany(g => g.Children).Count(c => c.IsSelected) == 1, "Single selected child");
                }
            }
            vm.ToggleFullMenuCommand.Execute(null);
            Check(vm.IsFullMenuOpen, "Toggle open");
            vm.CloseFullMenuCommand.Execute(null);
            Check(!vm.IsFullMenuOpen, "Close command");

            var mapped = MainViewModel.BuildMenus([
                new("child", "root", "DB에서 변경한 명칭", 2),
                new("root", null, "관리", 1),
                new("first", "root", "첫 번째", 1)]);
            Check(mapped[0].Children[0].Id == "first" && mapped[0].Children[1].Name == "DB에서 변경한 명칭", "DB names, parent mapping and ordering");
            Reject([new("a", null, "A", 1), new("a", null, "B", 2)]);
            Reject([new("a", "missing", "A", 1)]);
            Reject([new("a", null, "A", 1), new("b", "a", "B", 1), new("c", "b", "C", 1)]);

            var empty = new MainViewModel(new FixedService([]));
            empty.LoadAsync().GetAwaiter().GetResult();
            Check(empty.MenuCount == 0 && empty.SelectedMenu is null && empty.ActiveGroup is null, "Empty data");
            var failure = new MainViewModel(new FixedService([new("a", "missing", "A", 1)]));
            failure.LoadAsync().GetAwaiter().GetResult();
            Check(failure.Status.Contains("불러오지 못했습니다"), "Load failure status");

            var app = new App();
            app.InitializeComponent();
            var window = new MainWindow { DataContext = vm };
            var content = (FrameworkElement)window.Content;
            foreach (var size in new[] { new Size(1280, 746), new Size(960, 546) })
            {
                vm.IsFullMenuOpen = true;
                content.Measure(size);
                content.Arrange(new Rect(size));
                content.UpdateLayout();
                Check(content.IsMeasureValid && content.IsArrangeValid, "WPF layout at " + size);
            }
            window.Close();
            app.Shutdown();
            Console.WriteLine("PASS: menu data, left filter by top group, all 25 selections, commands, DB mapping, invalid/empty data, and WPF layout.");
            return 0;
        }
        catch (Exception exception)
        {
            Console.Error.WriteLine(exception);
            return 1;
        }
    }

    private static void Check(bool condition, string message)
    {
        if (!condition) throw new InvalidOperationException(message);
    }

    private static void Reject(IReadOnlyList<MenuRecord> records)
    {
        try { MainViewModel.BuildMenus(records); }
        catch (ArgumentException) { return; }
        throw new InvalidOperationException("Invalid data should fail validation.");
    }

    private sealed class FixedService(IReadOnlyList<MenuRecord> records) : IMenuService
    {
        public Task<IReadOnlyList<MenuRecord>> GetMenusAsync(CancellationToken cancellationToken = default) => Task.FromResult(records);
    }
}
