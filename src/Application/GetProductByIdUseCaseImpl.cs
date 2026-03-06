using UTMsql.Core.Entities;
using UTMsql.Core.Repositories;
using UTMsql.Core.UseCases;

namespace UTMsql.Application;

public class GetProductByIdUseCaseImpl(IProductRepository productRepository) : IGetProductByIdUseCase
{
    public Task<Product?> ExecuteAsync(int productId, CancellationToken cancellationToken = default) 
        => productRepository.GetByIdAsync(productId, cancellationToken);
}
