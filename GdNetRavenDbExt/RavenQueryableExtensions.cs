using GdNet.Common;
using Raven.Client.Documents;
using Raven.Client.Documents.Linq;
using Raven.Client.Documents.Session;

namespace GdNetRavenDbExt;

public static class RavenQueryableExtensions
{
    /// <summary>
    /// Get a paginated list of items from the queryable source.
    /// </summary>
    /// <typeparam name="T">Entity type</typeparam>
    /// <param name="query">The source query</param>
    /// <param name="pageNumber">Page number, zero based</param>
    /// <param name="pageSize">Page size, must be >= 1</param>
    /// <returns>A paginated list from whole source</returns>
    public static async Task<PaginatedResult<T>> GetPaginatedList<T>(this IRavenQueryable<T> query, int pageNumber, int pageSize, QueryStatistics stats)
    {
        return await ((IQueryable<T>)query).GetPaginatedList(pageNumber, pageSize, stats);
    }

    /// <summary>
    /// Get a paginated list of items from the queryable source.
    /// </summary>
    /// <typeparam name="T">Entity type</typeparam>
    /// <param name="query">The source query</param>
    /// <param name="pageNumber">Page number, zero based</param>
    /// <param name="pageSize">Page size, must be >= 1</param>
    /// <returns>A paginated list from whole source</returns>
    public static async Task<PaginatedResult<T>> GetPaginatedList<T>(this IQueryable<T> query, int pageNumber, int pageSize, QueryStatistics stats)
    {
        var items = await query
            .Skip(pageNumber * pageSize)
            .Take(pageSize)
            .ToListAsync();

        return PaginatedResult.Create(items, stats.TotalResults, pageNumber, pageSize);
    }
}
