using UTMsql.Core.Entities;

namespace UTMsql.Core.UseCases;

/// <summary>
/// Use case for orchestrating the creation of a new sale.
/// </summary>
public interface ICreateSaleUseCase
{
    /// <summary>
    /// Persists a new sale aggregate.
    /// </summary>
    /// <returns>The persisted sale with its generated identity.</returns>
    Task<Sale> ExecuteAsync(Sale sale, CancellationToken cancellationToken = default);
}
