using UTMsql.Core.Repositories;
using UTMsql.Core.UseCases;

namespace UTMsql.Application;

public class UpdateProductStockUseCaseImpl(IProductRepository productRepository) : IUpdateProductStockUseCase
{
    public Task ExecuteAsync(int productId, int newStock, CancellationToken cancellationToken = default)
    {
        if (newStock < 0)
            throw new ArgumentOutOfRangeException(nameof(newStock), "Stock value cannot be negative.");

        return productRepository.UpdateStockAsync(productId, newStock, cancellationToken);
    }
}
