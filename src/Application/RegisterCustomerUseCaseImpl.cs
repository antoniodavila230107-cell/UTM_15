using UTMsql.Core.Entities;
using UTMsql.Core.Repositories;
using UTMsql.Core.UseCases;

namespace UTMsql.Application;

/// <summary>
/// Implementación del caso de uso para registrar un nuevo cliente.
/// Encapsula la lógica de orquestación para la creación de clientes.
/// </summary>
/// <param name="customerRepository">El repositorio de clientes.</param>
public class RegisterCustomerUseCaseImpl(ICustomerRepository customerRepository) : IRegisterCustomerUseCase
{
    /// <inheritdoc />
    public async Task<int> ExecuteAsync(Customer customer, CancellationToken cancellationToken = default)
    {
        if (customer is null)
            throw new ArgumentNullException(nameof(customer));

        // Validaciones adicionales de dominio si fueran necesarias podrían ir aquí.
        // El repositorio se encarga de la persistencia.
        return await customerRepository.RegisterAsync(customer, cancellationToken);
    }
}
