using net10_cursor.Models;

namespace net10_cursor.Services;

public sealed class SampleMenuService : IMenuService
{
    public Task<IReadOnlyList<MenuRecord>> GetMenusAsync(CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        var records = new List<MenuRecord>();
        for (var group = 1; group <= 5; group++)
        {
            var groupId = $"menu-{group}";
            records.Add(new(groupId, null, $"메뉴{group}", group));
            for (var child = 1; child <= 5; child++)
                records.Add(new($"{groupId}-{child}", groupId, $"메뉴{group}{child}", child));
        }
        return Task.FromResult<IReadOnlyList<MenuRecord>>(records);
    }
}
