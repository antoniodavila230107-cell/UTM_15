using UTMsql.Core.Entities;
using UTMsql.Core.Repositories;
using UTMsql.Core.UseCases;

namespace UTMsql.Application;

public class UpdateSaleStatusUseCaseImpl(ISaleRepository saleRepository) : IUpdateSaleStatusUseCase
{
    public async Task ExecuteAsync(int saleId, SaleStatus newStatus, CancellationToken cancellationToken = default)
    {
        var sale = await saleRepository.GetByIdAsync(saleId, cancellationToken);
        
        if (sale is null)
            throw new KeyNotFoundException($"Sale with ID {saleId} was not found.");

        sale.Status = newStatus;
        await saleRepository.UpdateAsync(sale, cancellationToken);
    }
}
