namespace GdNetRavenDbExt.Extensions;

public static class PaginationExtensions
{
    private const int DefaultPageSize = 10;

    /// <summary>
    /// Get page number, default is 0 if the page number is null or less than 0
    /// </summary>
    /// <param name="pageNumber"></param>
    /// <returns></returns>
    public static int GetPageNumberOrDefault(this int? pageNumber)
    {
        if (pageNumber.HasValue && pageNumber.Value >= 0)
        {
            return pageNumber.Value;
        }

        return 0;
    }

    /// <summary>
    /// Get page size, default is 10 if the page size is null or less than or equal to 0
    /// </summary>
    /// <param name="pageSize"></param>
    /// <returns></returns>
    public static int GetPageSizeOrDefault(this int? pageSize)
    {
        if (pageSize.HasValue && pageSize.Value > 0)
        {
            return pageSize.Value;
        }

        return DefaultPageSize;
    }
}
