using Microsoft.EntityFrameworkCore;

namespace project_mvc.Models;

public class PaginatedList<T> : List<T>
{
    public int PageIndex { get; }
    public int TotalPages { get; }
    public int TotalCount { get; }
    public int PageSize { get; }

    public PaginatedList(IEnumerable<T> items, int count, int pageIndex, int pageSize)
    {
        TotalCount = count;
        PageSize = pageSize;
        TotalPages = (int)Math.Ceiling(count / (double)pageSize);
        PageIndex = TotalPages == 0 ? 1 : Math.Clamp(pageIndex, 1, TotalPages);

        AddRange(items);
    }

    public bool HasPreviousPage => PageIndex > 1;
    public bool HasNextPage => PageIndex < TotalPages;

    public static async Task<PaginatedList<T>> CreateAsync(
        IQueryable<T> source,
        int pageIndex,
        int pageSize)
    {
        pageSize = Math.Clamp(pageSize, 1, 100);
        pageIndex = Math.Max(1, pageIndex);

        var count = await source.CountAsync();
        var totalPages = (int)Math.Ceiling(count / (double)pageSize);
        if (totalPages > 0 && pageIndex > totalPages)
        {
            pageIndex = totalPages;
        }

        var items = await source
            .Skip((pageIndex - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        return new PaginatedList<T>(items, count, pageIndex, pageSize);
    }
}
