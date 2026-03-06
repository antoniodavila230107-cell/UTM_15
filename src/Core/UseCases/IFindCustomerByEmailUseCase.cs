using UTMsql.Core.Entities;

namespace UTMsql.Core.UseCases;

/// <summary>
/// Caso de uso para buscar un cliente por su correo electrónico.
/// </summary>
public interface IFindCustomerByEmailUseCase
{
    /// <summary>
    /// Ejecuta la búsqueda del cliente.
    /// </summary>
    /// <param name="email">El correo electrónico a buscar.</param>
    /// <param name="cancellationToken">Token de cancelación.</param>
    /// <returns>La entidad de cliente si se encuentra; de lo contrario, null.</returns>
    Task<Customer?> ExecuteAsync(string email, CancellationToken cancellationToken = default);
}
