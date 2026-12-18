namespace AcademyPlatform.Shared.Kernel.Paging;

/// <summary>The page a list was asked for, inside the limits of the API: 20 items by default, 100 at most.</summary>
public readonly record struct PageWindow(int Number, int Size)
{
    private const int DefaultSize = 20;

    public int Skip => (Number - 1) * Size;

    public static PageWindow From(int? page, int? pageSize)
    {
        int size = Math.Clamp(pageSize ?? DefaultSize, 1, PagedResult<object>.MaxPageSize);
        return new PageWindow(Math.Clamp(page ?? 1, 1, int.MaxValue / size), size); // the offset must fit in an int
    }

    public PagedResult<T> ToResult<T>(IReadOnlyList<T> items, int totalCount) => PagedResult<T>.Create(items, Number, Size, totalCount);
}
