namespace net10_cursor.Models;

// DB의 메뉴 테이블을 이 형식으로 매핑합니다. 명칭 대신 ID로 메뉴를 식별합니다.
public sealed record MenuRecord(string Id, string? ParentId, string Name, int SortOrder);
