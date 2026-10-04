using net10_antigravity2.Models;
using net10_antigravity2.Services;
using net10_antigravity2.ViewModels;
using Xunit;

namespace net10_antigravity2.Tests;

public class MenuSystemTests
{
    private readonly MainViewModel _vm;

    public MenuSystemTests()
    {
        _vm = new MainViewModel(new MockMenuService());
    }

    [Fact]
    public void Test_InitialMenuLoading()
    {
        // Assert: 상단 메뉴는 메뉴1 ~ 메뉴5 (총 5개)
        Assert.Equal(5, _vm.TopMenus.Count);
        Assert.Equal("메뉴1", _vm.TopMenus[0].MenuName);
        Assert.Equal("메뉴2", _vm.TopMenus[1].MenuName);
        Assert.Equal("메뉴3", _vm.TopMenus[2].MenuName);
        Assert.Equal("메뉴4", _vm.TopMenus[3].MenuName);
        Assert.Equal("메뉴5", _vm.TopMenus[4].MenuName);

        // Assert: 초기 선택된 상단 메뉴는 메뉴1
        Assert.NotNull(_vm.SelectedTopMenu);
        Assert.Equal("메뉴1", _vm.SelectedTopMenu.MenuName);

        // Assert: 좌측 서브메뉴는 메뉴1 소속인 메뉴11 ~ 메뉴15 (5개)만 표시되어야 함
        Assert.Equal(5, _vm.SubMenus.Count);
        Assert.Equal("메뉴11", _vm.SubMenus[0].MenuName);
        Assert.Equal("메뉴12", _vm.SubMenus[1].MenuName);
        Assert.Equal("메뉴13", _vm.SubMenus[2].MenuName);
        Assert.Equal("메뉴14", _vm.SubMenus[3].MenuName);
        Assert.Equal("메뉴15", _vm.SubMenus[4].MenuName);
    }

    [Theory]
    [InlineData(0, "메뉴1", new[] { "메뉴11", "메뉴12", "메뉴13", "메뉴14", "메뉴15" })]
    [InlineData(1, "메뉴2", new[] { "메뉴21", "메뉴22", "메뉴23", "메뉴24", "메뉴25" })]
    [InlineData(2, "메뉴3", new[] { "메뉴31", "메뉴32", "메뉴33", "메뉴34", "메뉴35" })]
    [InlineData(3, "메뉴4", new[] { "메뉴41", "메뉴42", "메뉴43", "메뉴44", "메뉴45" })]
    [InlineData(4, "메뉴5", new[] { "메뉴51", "메뉴52", "메뉴53", "메뉴54", "메뉴55" })]
    public void Test_TopMenuSelection_FiltersLeftSubMenus(int topIndex, string expectedTopName, string[] expectedSubNames)
    {
        // Act: 상단 메뉴 선택
        var targetTopMenu = _vm.TopMenus[topIndex];
        _vm.SelectTopMenuCommand.Execute(targetTopMenu);

        // Assert: 상단 메뉴 선택 일치
        Assert.Equal(expectedTopName, _vm.SelectedTopMenu?.MenuName);

        // Assert: 좌측 메뉴는 상단 메뉴 소속 하위 메뉴만 정확히 5개 보여야 함
        Assert.Equal(5, _vm.SubMenus.Count);
        for (int i = 0; i < expectedSubNames.Length; i++)
        {
            Assert.Equal(expectedSubNames[i], _vm.SubMenus[i].MenuName);
        }

        // Assert: 첫 번째 소속 메뉴가 기본 선택되어야 함
        Assert.Equal(expectedSubNames[0], _vm.SelectedSubMenu?.MenuName);
    }

    [Fact]
    public void Test_FullDownMenu_ItemSelection_SyncsTopAndLeftMenu()
    {
        // Arrange: 풀다운 열기
        _vm.OpenFullDownCommand.Execute(null);
        Assert.True(_vm.IsFullDownOpen);

        // Act: 풀다운 메뉴에서 다른 그룹(메뉴4)의 하위 항목 '메뉴43'을 클릭
        var topMenu4 = _vm.TopMenus[3]; // 메뉴4
        var subItem43 = topMenu4.Children.First(c => c.MenuName == "메뉴43");

        _vm.SelectSubMenuCommand.Execute(subItem43);

        // Assert:
        // 1. 풀다운 창이 자동으로 닫혔는지 확인
        Assert.False(_vm.IsFullDownOpen);

        // 2. 상단 메뉴가 '메뉴4'로 자동 전환되었는지 확인
        Assert.NotNull(_vm.SelectedTopMenu);
        Assert.Equal("메뉴4", _vm.SelectedTopMenu.MenuName);

        // 3. 좌측 메뉴가 '메뉴4'의 하위 메뉴(메뉴41~45)로 갱신되었는지 확인
        Assert.Equal(5, _vm.SubMenus.Count);
        Assert.Equal("메뉴41", _vm.SubMenus[0].MenuName);
        Assert.Equal("메뉴45", _vm.SubMenus[4].MenuName);

        // 4. 선택된 서브 메뉴가 '메뉴43'인지 확인
        Assert.NotNull(_vm.SelectedSubMenu);
        Assert.Equal("메뉴43", _vm.SelectedSubMenu.MenuName);

        // 5. 브레드크럼 확인
        Assert.Equal("홈 > 메뉴4 > 메뉴43", _vm.BreadcrumbText);
    }

    [Fact]
    public void Test_ToggleFullDownCommand()
    {
        Assert.False(_vm.IsFullDownOpen);

        _vm.ToggleFullDownCommand.Execute(null);
        Assert.True(_vm.IsFullDownOpen);

        _vm.ToggleFullDownCommand.Execute(null);
        Assert.False(_vm.IsFullDownOpen);
    }
}
