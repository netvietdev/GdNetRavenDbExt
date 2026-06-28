using GdNet.Common;
using GdNetDDD.Domain.Queries;
using GdNetDDD.Models;
using GdNetDDD.Models.Errors;
using Raven.Client.Documents;
using Raven.Client.Documents.Linq;
using Raven.Client.Documents.Session;

namespace GdNetRavenDbExt.Extensions;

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

    public static IRavenQueryable<TEntity> ApplySortOptions<TEntity>(this IRavenQueryable<TEntity> query, params SortOption<TEntity>[] sortOptions)
    {
        IRavenQueryable<TEntity> orderedQuery = null!;

        foreach (var option in sortOptions)
        {
            if (orderedQuery == null)
            {
                orderedQuery = (option.Direction == SortDirection.Asc)
                    ? query.OrderBy(option.Property)
                    : query.OrderByDescending(option.Property);
            }
            else
            {
                orderedQuery = (option.Direction == SortDirection.Asc)
                    ? orderedQuery.ThenBy(option.Property)
                    : orderedQuery.ThenByDescending(option.Property);
            }
        }

        return orderedQuery ?? query;
    }

    public static IRavenQueryable<TEntity> FilterByStatus<TEntity, TStatus>(this IRavenQueryable<TEntity> query, object value, QueryOperator filterOperator)
        where TEntity : IHasStatus<TStatus>
        where TStatus : Enum
    {
        if (filterOperator == QueryOperator.In)
        {
            return query.Where(t => t.Status.In(value));
        }

        if (filterOperator == QueryOperator.NotIn)
        {
            return query.Where(t => !t.Status.In(value));
        }

        if (filterOperator == QueryOperator.Equals)
        {
            var statuses = GetStatusAsList();
            return query.Where(t => t.Status.In(statuses));
        }

        if (filterOperator == QueryOperator.NotEquals)
        {
            var statuses = GetStatusAsList();
            return query.Where(t => !t.Status.In(statuses));
        }

        throw new DomainException($"Operator {filterOperator} is not supported.", default!);

        IEnumerable<TStatus> GetStatusAsList()
        {
            return [(TStatus)value];
        }
    }
}
