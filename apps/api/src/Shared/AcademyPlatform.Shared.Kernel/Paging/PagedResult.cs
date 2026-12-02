namespace AcademyPlatform.Shared.Kernel.Paging;

/// <summary>Formato común de listas: <c>{ items, page, pageSize, totalCount, totalPages }</c>.</summary>
public sealed record PagedResult<T>(IReadOnlyList<T> Items, int Page, int PageSize, int TotalCount, int TotalPages)
{
    public const int MaxPageSize = 100;

    public static PagedResult<T> Create(IReadOnlyList<T> items, int page, int pageSize, int totalCount)
    {
        ArgumentNullException.ThrowIfNull(items);
        ArgumentOutOfRangeException.ThrowIfNegative(totalCount);

        int safePage = Math.Max(page, 1);
        int safePageSize = Math.Clamp(pageSize, 1, MaxPageSize);
        int totalPages = (int)Math.Ceiling(totalCount / (double)safePageSize);
        return new PagedResult<T>(items, safePage, safePageSize, totalCount, totalPages);
    }
}
