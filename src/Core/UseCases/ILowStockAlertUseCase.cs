using UTMsql.Core.Entities;

namespace UTMsql.Core.UseCases;

/// <summary>
/// Caso de uso para obtener alertas de bajo stock.
/// </summary>
public interface ILowStockAlertUseCase
{
    /// <summary>
    /// Obtiene los productos con stock inferior o igual al umbral especificado.
    /// </summary>
    /// <param name="threshold">Umbral de stock.</param>
    /// <returns>Flujo asíncrono de productos con bajo stock.</returns>
    IAsyncEnumerable<Product> ExecuteAsync(int threshold);
}
