using UTMsql.Core.Entities;
using UTMsql.Core.Repositories;
using UTMsql.Core.UseCases;

namespace UTMsql.Application;

public class FetchSaleByIdUseCaseImpl(ISaleRepository saleRepository) : IFetchSaleByIdUseCase
{
    public Task<Sale?> ExecuteAsync(int saleId, CancellationToken cancellationToken = default) 
        => saleRepository.GetByIdAsync(saleId, cancellationToken);
}
