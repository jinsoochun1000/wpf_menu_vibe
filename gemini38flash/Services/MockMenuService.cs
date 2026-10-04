using System.Collections.ObjectModel;
using net10_antigravity2.Models;

namespace net10_antigravity2.Services;

/// <summary>
/// DB 메뉴 테이블 데이터를 시뮬레이션하는 서비스 구현체
/// 플랫한 DB 레코드(Id, ParentId)를 계층형 트리 구조로 변환하여 제공합니다.
/// </summary>
public class MockMenuService : IMenuService
{
    // DB의 메뉴 테이블(TB_MENU) 레코드를 가정한 DTO
    private record DbMenuRecord(string MenuId, string? ParentId, string MenuName, string Description, string IconData, int SortOrder);

    // 공통 벡터 아이콘 데이터 정의
    private const string IconHome = "M10 20v-6h4v6h5v-8h3L12 3 2 12h3v8z";
    private const string IconDashboard = "M3 13h8V3H3v10zm0 8h8v-6H3v6zm10 0h8V11h-8v10zm0-18v6h8V3h-8z";
    private const string IconSettings = "M19.14 12.94c.04-.3.06-.61.06-.94 0-.32-.02-.64-.07-.94l2.03-1.58c.18-.14.23-.41.12-.61l-1.92-3.32c-.12-.22-.37-.29-.59-.22l-2.39.96c-.5-.38-1.03-.7-1.62-.94l-.36-2.54c-.04-.24-.24-.41-.48-.41h-3.84c-.24 0-.43.17-.47.41l-.36 2.54c-.59.24-1.13.57-1.62.94l-2.39-.96c-.22-.08-.47 0-.59.22L2.74 8.87c-.12.21-.08.47.12.61l2.03 1.58c-.05.3-.09.63-.09.94s.02.64.07.94l-2.03 1.58c-.18.14-.23.41-.12.61l1.92 3.32c.12.22.37.29.59.22l2.39-.96c.5.38 1.03.7 1.62.94l.36 2.54c.05.24.24.41.48.41h3.84c.24 0 .44-.17.47-.41l.36-2.54c.59-.24 1.13-.56 1.62-.94l2.39.96c.22.08.47 0 .59-.22l1.92-3.32c.12-.22.07-.47-.12-.61l-2.01-1.58zM12 15.6c-1.98 0-3.6-1.62-3.6-3.6s1.62-3.6 3.6-3.6 3.6 1.62 3.6 3.6-1.62 3.6-3.6 3.6z";
    private const string IconAnalytics = "M19 3H5c-1.1 0-2 .9-2 2v14c0 1.1.9 2 2 2h14c1.1 0 2-.9 2-2V5c0-1.1-.9-2-2-2zM9 17H7v-7h2v7zm4 0h-2V7h2v10zm4 0h-2v-4h2v4z";
    private const string IconFolder = "M10 4H4c-1.1 0-1.99.9-1.99 2L2 18c0 1.1.9 2 2 2h16c1.1 0 2-.9 2-2V8c0-1.1-.9-2-2-2h-8l-2-2z";
    private const string IconSubItem = "M9 16.17L4.83 12l-1.42 1.41L9 19 21 7l-1.41-1.41z";

    public Task<List<MenuItemModel>> GetMenuItemsAsync()
    {
        return Task.FromResult(GetMenuItems());
    }

    public List<MenuItemModel> GetMenuItems()
    {
        // 1. 차후 DB 테이블(TB_MENU)에서 SELECT * FROM TB_MENU WHERE IS_USE = 'Y' ORDER BY SORT_ORDER 로 가져올 데이터 예시
        var rawDbRecords = new List<DbMenuRecord>
        {
            // 상단 대분류 메뉴 1~5
            new("M01", null, "메뉴1", "시스템 및 대시보드 관리", IconDashboard, 1),
            new("M02", null, "메뉴2", "업무 운영 및 프로세스", IconFolder, 2),
            new("M03", null, "메뉴3", "통계 분석 및 리포팅", IconAnalytics, 3),
            new("M04", null, "메뉴4", "환경설정 및 정책관리", IconSettings, 4),
            new("M05", null, "메뉴5", "사용자 및 보안/권한", IconHome, 5),

            // 메뉴1 소속 하위 메뉴
            new("M01_01", "M01", "메뉴11", "메뉴1 소속 상세 기능 1", IconSubItem, 1),
            new("M01_02", "M01", "메뉴12", "메뉴1 소속 상세 기능 2", IconSubItem, 2),
            new("M01_03", "M01", "메뉴13", "메뉴1 소속 상세 기능 3", IconSubItem, 3),
            new("M01_04", "M01", "메뉴14", "메뉴1 소속 상세 기능 4", IconSubItem, 4),
            new("M01_05", "M01", "메뉴15", "메뉴1 소속 상세 기능 5", IconSubItem, 5),

            // 메뉴2 소속 하위 메뉴
            new("M02_01", "M02", "메뉴21", "메뉴2 소속 상세 기능 1", IconSubItem, 1),
            new("M02_02", "M02", "메뉴22", "메뉴2 소속 상세 기능 2", IconSubItem, 2),
            new("M02_03", "M02", "메뉴23", "메뉴2 소속 상세 기능 3", IconSubItem, 3),
            new("M02_04", "M02", "메뉴24", "메뉴2 소속 상세 기능 4", IconSubItem, 4),
            new("M02_05", "M02", "메뉴25", "메뉴2 소속 상세 기능 5", IconSubItem, 5),

            // 메뉴3 소속 하위 메뉴
            new("M03_01", "M03", "메뉴31", "메뉴3 소속 상세 기능 1", IconSubItem, 1),
            new("M03_02", "M03", "메뉴32", "메뉴3 소속 상세 기능 2", IconSubItem, 2),
            new("M03_03", "M03", "메뉴33", "메뉴3 소속 상세 기능 3", IconSubItem, 3),
            new("M03_04", "M03", "메뉴34", "메뉴3 소속 상세 기능 4", IconSubItem, 4),
            new("M03_05", "M03", "메뉴35", "메뉴3 소속 상세 기능 5", IconSubItem, 5),

            // 메뉴4 소속 하위 메뉴
            new("M04_01", "M04", "메뉴41", "메뉴4 소속 상세 기능 1", IconSubItem, 1),
            new("M04_02", "M04", "메뉴42", "메뉴4 소속 상세 기능 2", IconSubItem, 2),
            new("M04_03", "M04", "메뉴43", "메뉴4 소속 상세 기능 3", IconSubItem, 3),
            new("M04_04", "M04", "메뉴44", "메뉴4 소속 상세 기능 4", IconSubItem, 4),
            new("M04_05", "M04", "메뉴45", "메뉴4 소속 상세 기능 5", IconSubItem, 5),

            // 메뉴5 소속 하위 메뉴
            new("M05_01", "M05", "메뉴51", "메뉴5 소속 상세 기능 1", IconSubItem, 1),
            new("M05_02", "M05", "메뉴52", "메뉴5 소속 상세 기능 2", IconSubItem, 2),
            new("M05_03", "M05", "메뉴53", "메뉴5 소속 상세 기능 3", IconSubItem, 3),
            new("M05_04", "M05", "메뉴54", "메뉴5 소속 상세 기능 4", IconSubItem, 4),
            new("M05_05", "M05", "메뉴55", "메뉴5 소속 상세 기능 5", IconSubItem, 5),
        };

        // 2. DB Flat 데이터를 계층형(Tree) MenuItemModel 리스트로 매핑
        var menuDict = rawDbRecords.ToDictionary(
            r => r.MenuId,
            r => new MenuItemModel
            {
                MenuId = r.MenuId,
                ParentId = r.ParentId,
                MenuName = r.MenuName,
                Description = r.Description,
                IconData = r.IconData,
                SortOrder = r.SortOrder,
                Children = new ObservableCollection<MenuItemModel>()
            }
        );

        var topLevelMenus = new List<MenuItemModel>();

        foreach (var record in rawDbRecords.OrderBy(r => r.SortOrder))
        {
            var item = menuDict[record.MenuId];
            if (string.IsNullOrEmpty(record.ParentId))
            {
                topLevelMenus.Add(item);
            }
            else if (menuDict.TryGetValue(record.ParentId, out var parentItem))
            {
                parentItem.Children.Add(item);
            }
        }

        return topLevelMenus;
    }
}
