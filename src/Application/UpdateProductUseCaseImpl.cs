using UTMsql.Core.Entities;
using UTMsql.Core.Repositories;
using UTMsql.Core.UseCases;

namespace UTMsql.Application;

public class UpdateProductUseCaseImpl(IProductRepository productRepository) : IUpdateProductUseCase
{
    public Task ExecuteAsync(Product product, CancellationToken cancellationToken = default) 
        => productRepository.UpdateAsync(product, cancellationToken);
}
