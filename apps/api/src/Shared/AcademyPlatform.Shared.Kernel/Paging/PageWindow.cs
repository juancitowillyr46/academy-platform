namespace AcademyPlatform.Shared.Kernel.Paging;

public readonly record struct PageWindow(int Number, int Size)
{
    private const int DefaultSize = 20;

    public int Skip => (Number - 1) * Size;

    public static PageWindow From(int? page, int? pageSize)
    {
        int size = Math.Clamp(pageSize ?? DefaultSize, 1, PagedResult<object>.MaxPageSize);
        int lastPageWhoseSkipFitsInAnInt = int.MaxValue / size;
        return new PageWindow(Math.Clamp(page ?? 1, 1, lastPageWhoseSkipFitsInAnInt), size);
    }

    public PagedResult<T> ToResult<T>(IReadOnlyList<T> items, int totalCount) => PagedResult<T>.Create(items, Number, Size, totalCount);
}
