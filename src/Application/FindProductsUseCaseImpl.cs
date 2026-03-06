using UTMsql.Core.Entities;
using UTMsql.Core.Repositories;
using UTMsql.Core.UseCases;

namespace UTMsql.Application;

public class FindProductsUseCaseImpl(IProductRepository productRepository) : IFindProductsUseCase
{
    public IAsyncEnumerable<Product> ExecuteAsync(ProductFilter filter, CancellationToken cancellationToken = default)
        => productRepository.FindAsync(filter.Name, filter.Brand, cancellationToken);
}
