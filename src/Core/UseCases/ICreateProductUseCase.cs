using UTMsql.Core.Entities;

namespace UTMsql.Core.UseCases;

/// <summary>
/// Contract for creating a new product in the system.
/// </summary>
public interface ICreateProductUseCase
{
    /// <summary>
    /// Executes the creation logic for a product.
    /// </summary>
    /// <param name="product">The product domain model to create.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    Task ExecuteAsync(Product product, CancellationToken cancellationToken = default);
}
