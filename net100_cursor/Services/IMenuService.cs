using net10_cursor.Models;

namespace net10_cursor.Services;

public interface IMenuService
{
    Task<IReadOnlyList<MenuRecord>> GetMenusAsync(CancellationToken cancellationToken = default);
}
