using UTMsql.Core.Entities;

namespace UTMsql.Core.UseCases;

/// <summary>
/// Use case for retrieving a specific sale by identity.
/// </summary>
public interface IFetchSaleByIdUseCase
{
    /// <summary>
    /// Retrieves a sale by its unique ID.
    /// </summary>
    Task<Sale?> ExecuteAsync(int saleId, CancellationToken cancellationToken = default);
}
