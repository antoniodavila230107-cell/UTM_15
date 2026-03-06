using UTMsql.Core.Entities;
using UTMsql.Core.Repositories;
using UTMsql.Core.UseCases;

namespace UTMsql.Application;

public class FetchSalesByFilterUseCaseImpl(ISaleRepository saleRepository) : IFetchSalesByFilterUseCase
{
    public IAsyncEnumerable<Sale> ExecuteAsync(SaleFilter filter, CancellationToken cancellationToken = default) 
        => saleRepository.FindAsync(filter, cancellationToken);
}
