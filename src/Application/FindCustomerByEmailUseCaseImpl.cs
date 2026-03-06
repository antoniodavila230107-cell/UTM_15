using UTMsql.Core.Entities;
using UTMsql.Core.Repositories;
using UTMsql.Core.UseCases;

namespace UTMsql.Application;

/// <summary>
/// Implementación del caso de uso para buscar un cliente por su correo electrónico.
/// </summary>
/// <param name="customerRepository">Repositorio de clientes.</param>
public class FindCustomerByEmailUseCaseImpl(ICustomerRepository customerRepository) : IFindCustomerByEmailUseCase
{
    /// <inheritdoc />
    public async Task<Customer?> ExecuteAsync(string email, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(email))
        {
            throw new ArgumentException("El correo electrónico no puede estar vacío.", nameof(email));
        }

        return await customerRepository.GetByEmailAsync(email, cancellationToken);
    }
}
