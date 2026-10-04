using net10_codex.Models;

namespace net10_codex.Services;

public interface IMenuService
{
    Task<IReadOnlyList<MenuRecord>> GetMenusAsync(CancellationToken cancellationToken = default);
}
