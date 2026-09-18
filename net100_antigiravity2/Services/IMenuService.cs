using net10_antigravity2.Models;

namespace net10_antigravity2.Services;

/// <summary>
/// 메뉴 데이터 조회 인터페이스 (차후 DB 연동 시 이 인터페이스를 구현하는 DbMenuService로 교체 가능)
/// </summary>
public interface IMenuService
{
    /// <summary>
    /// 전체 계층형 메뉴 목록을 조회합니다.
    /// </summary>
    Task<List<MenuItemModel>> GetMenuItemsAsync();

    /// <summary>
    /// 동기식 전체 계층형 메뉴 목록 조회
    /// </summary>
    List<MenuItemModel> GetMenuItems();
}
