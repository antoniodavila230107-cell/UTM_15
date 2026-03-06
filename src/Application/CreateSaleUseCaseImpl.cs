using UTMsql.Core.Entities;
using UTMsql.Core.Repositories;
using UTMsql.Core.UseCases;

namespace UTMsql.Application;

public class CreateSaleUseCaseImpl(ISaleRepository saleRepository, IProductRepository productRepository) : ICreateSaleUseCase
{
    public async Task<Sale> ExecuteAsync(Sale sale, CancellationToken cancellationToken = default)
    {
        // Business Rule: A sale must contain at least one detail
        if (sale.TotalItems == 0)
            throw new InvalidOperationException("A sale cannot be processed without items.");

        // Atomic stock check (Business logic in Application layer)
        foreach (var detail in sale.Details)
        {
            var product = await productRepository.GetByIdAsync(detail.Product.ProductId, cancellationToken);
            if (product is null || product.Stock < detail.Quantity)
                throw new InvalidOperationException($"Insufficient stock for product '{detail.Product.Name}' (ID: {detail.Product.ProductId}).");
        }

        return await saleRepository.AddAsync(sale, cancellationToken);
    }
}
