using UTMsql.Core.Entities;

namespace UTMsql.Core.UseCases;

/// <summary>
/// Contract for retrieving all products in the system.
/// Uses streaming for high performance.
/// </summary>
public interface IGetAllProductsUseCase
{
    /// <summary>
    /// Executes the use case to stream all products.
    /// </summary>
    IAsyncEnumerable<Product> ExecuteAsync(CancellationToken cancellationToken = default);
}
