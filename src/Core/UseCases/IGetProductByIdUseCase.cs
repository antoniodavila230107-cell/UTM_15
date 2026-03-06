using UTMsql.Core.Entities;

namespace UTMsql.Core.UseCases;

/// <summary>
/// Contract for retrieving a single product by its unique identifier.
/// </summary>
public interface IGetProductByIdUseCase
{
    /// <summary>
    /// Executes the use case to find a product by ID.
    /// </summary>
    /// <param name="productId">The unique identifier of the product.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The product domain object or null if not found.</returns>
    Task<Product?> ExecuteAsync(int productId, CancellationToken cancellationToken = default);
}
