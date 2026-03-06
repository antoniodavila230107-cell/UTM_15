using UTMsql.Core.Entities;

namespace UTMsql.Core.Repositories;

/// <summary>
/// Contrato de repositorio para la entidad Customer.
/// </summary>
public interface ICustomerRepository
{
    /// <summary>
    /// Registra un nuevo cliente en el sistema.
    /// </summary>
    /// <param name="customer">La entidad de cliente a registrar.</param>
    /// <param name="cancellationToken">Token de cancelación.</param>
    /// <returns>El identificador único generado para el cliente.</returns>
    Task<int> RegisterAsync(Customer customer, CancellationToken cancellationToken = default);

    /// <summary>
    /// Busca un cliente por su correo electrónico.
    /// </summary>
    /// <param name="email">El correo electrónico a buscar.</param>
    /// <param name="cancellationToken">Token de cancelación.</param>
    /// <returns>La entidad de cliente si se encuentra; de lo contrario, null.</returns>
    Task<Customer?> GetByEmailAsync(string email, CancellationToken cancellationToken = default);
}
