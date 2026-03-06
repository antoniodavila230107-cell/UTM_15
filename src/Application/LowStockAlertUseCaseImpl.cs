using System.Runtime.CompilerServices;
using Microsoft.Data.SqlClient;
using UTMsql.Core.Entities;
using UTMsql.Core.UseCases;
using UTMsql.Infrastructure.Data;

namespace UTMsql.Application;

/// <summary>
/// Implementación del caso de uso de alertas de bajo stock.
/// Implementa la lógica directamente sobre SqlDataReader para optimizar memoria (yield return).
/// </summary>
/// <param name="connectionFactory">Factoría de conexiones.</param>
public class LowStockAlertUseCaseImpl(IDbConnectionFactory connectionFactory) : ILowStockAlertUseCase
{
    private const string LowStockQuery = """
        SELECT ProductoID, Nombre, SKU, Marca, Precio, Stock 
        FROM [Market].[Producto] 
        WHERE Stock <= @threshold
        """;

    /// <inheritdoc />
    public async IAsyncEnumerable<Product> ExecuteAsync(int threshold, [EnumeratorCancellation] CancellationToken cancellationToken = default)
    {
        using var connection = (SqlConnection)connectionFactory.CreateConnection();
        using var command = new SqlCommand(LowStockQuery, connection);
        command.Parameters.AddWithValue("@threshold", threshold);

        await connection.OpenAsync(cancellationToken);
        using var reader = await command.ExecuteReaderAsync(cancellationToken);

        while (await reader.ReadAsync(cancellationToken))
        {
            // Mapeo manual optimizado columna por columna
            int id = reader.GetInt32(reader.GetOrdinal("ProductoID"));
            string name = reader.GetString(reader.GetOrdinal("Nombre"));
            string sku = reader.GetString(reader.GetOrdinal("SKU"));
            string? brand = reader.IsDBNull(reader.GetOrdinal("Marca")) ? null : reader.GetString(reader.GetOrdinal("Marca"));
            decimal price = reader.GetDecimal(reader.GetOrdinal("Precio"));
            int stock = reader.GetInt32(reader.GetOrdinal("Stock"));

            var product = new Product(id, sku)
            {
                Name = name,
                Brand = brand,
                Price = price,
                Stock = stock
            };

            yield return product;
        }
    }

    // Adaptar para que cumpla con la interfaz (sin el parámetro opcional de cancelación)
    IAsyncEnumerable<Product> ILowStockAlertUseCase.ExecuteAsync(int threshold)
    {
        return ExecuteAsync(threshold);
    }
}
