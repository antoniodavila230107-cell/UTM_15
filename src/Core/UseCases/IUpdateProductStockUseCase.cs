namespace UTMsql.Core.UseCases;

/// <summary>
/// Contract for specifically updating a product's stock levels.
/// </summary>
public interface IUpdateProductStockUseCase
{
    /// <summary>
    /// Executes the stock update for a product.
    /// </summary>
    /// <param name="productId">The unique ID of the product.</param>
    /// <param name="newStock">The new total stock amount.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    Task ExecuteAsync(int productId, int newStock, CancellationToken cancellationToken = default);
}
