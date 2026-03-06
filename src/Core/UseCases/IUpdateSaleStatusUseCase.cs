using UTMsql.Core.Entities;

namespace UTMsql.Core.UseCases;

/// <summary>
/// Use case for updating only the status of an existing sale.
/// </summary>
public interface IUpdateSaleStatusUseCase
{
    /// <summary>
    /// Updates the sale status.
    /// </summary>
    Task ExecuteAsync(int saleId, SaleStatus newStatus, CancellationToken cancellationToken = default);
}
