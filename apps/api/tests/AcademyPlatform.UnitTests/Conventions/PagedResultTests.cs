using AcademyPlatform.Shared.Kernel.Paging;

namespace AcademyPlatform.UnitTests.Conventions;

public class PagedResultTests
{
    [Fact]
    public void Caps_page_size_at_100_and_computes_total_pages()
    {
        var page = PagedResult<int>.Create([1, 2, 3], page: 2, pageSize: 500, totalCount: 250);

        Assert.Equal(100, page.PageSize);
        Assert.Equal(3, page.TotalPages);
        Assert.Equal(2, page.Page);
        Assert.Equal(250, page.TotalCount);
    }

    [Fact]
    public void Empty_list_has_zero_pages()
    {
        var page = PagedResult<int>.Create([], page: 1, pageSize: 20, totalCount: 0);

        Assert.Equal(0, page.TotalPages);
    }
}
