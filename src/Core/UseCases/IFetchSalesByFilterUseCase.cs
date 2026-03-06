using UTMsql.Core.Entities;
using UTMsql.Core.Repositories;

namespace UTMsql.Core.UseCases;

/// <summary>
/// Use case for filtering sales based on criteria.
/// </summary>
public interface IFetchSalesByFilterUseCase
{
    /// <summary>
    /// Executes the search using the provided filter.
    /// </summary>
    IAsyncEnumerable<Sale> ExecuteAsync(SaleFilter filter, CancellationToken cancellationToken = default);
}
