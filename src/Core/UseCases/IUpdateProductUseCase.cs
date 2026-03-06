using UTMsql.Core.Entities;

namespace UTMsql.Core.UseCases;

/// <summary>
/// Contract for updating an existing product.
/// </summary>
public interface IUpdateProductUseCase
{
    /// <summary>
    /// Executes the update logic for an existing product.
    /// </summary>
    /// <param name="product">The product domain model with updated data.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    Task ExecuteAsync(Product product, CancellationToken cancellationToken = default);
}
