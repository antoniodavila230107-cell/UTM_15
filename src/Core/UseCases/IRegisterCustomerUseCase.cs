using UTMsql.Core.Entities;

namespace UTMsql.Core.UseCases;

/// <summary>
/// Contrato para el caso de uso de registro de clientes.
/// </summary>
public interface IRegisterCustomerUseCase
{
    /// <summary>
    /// Ejecuta el proceso de registro de un nuevo cliente.
    /// </summary>
    /// <param name="customer">La entidad de cliente a registrar.</param>
    /// <param name="cancellationToken">Token de cancelación.</param>
    /// <returns>El identificador único del cliente registrado.</returns>
    Task<int> ExecuteAsync(Customer customer, CancellationToken cancellationToken = default);
}
