using UTMsql.Core.Entities;

namespace UTMsql.Core.UseCases;

/// <summary>
/// Use case for streaming all sales records.
/// </summary>
public interface IFetchAllSalesUseCase
{
    /// <summary>
    /// Executes the streaming of all sales.
    /// </summary>
    IAsyncEnumerable<Sale> ExecuteAsync(CancellationToken cancellationToken = default);
}
