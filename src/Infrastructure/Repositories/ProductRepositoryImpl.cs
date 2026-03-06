using System.Data;
using System.Runtime.CompilerServices;
using Microsoft.Data.SqlClient;
using UTMsql.Core.Entities;
using UTMsql.Core.Repositories;
using UTMsql.Infrastructure.Data;
using UTMsql.Infrastructure.Mappers;
using UTMsql.Infrastructure.Models.Data;

namespace UTMsql.Infrastructure.Repositories;

/// <summary>
/// Implementación concreta de <see cref="IProductRepository"/> optimizada para .NET 10 Native AOT.
/// Utiliza mapeo manual con <see cref="SqlDataReader"/> para evitar la reflexión en tiempo de ejecución.
/// </summary>
/// <param name="connectionFactory">Factoría para la creación de conexiones SQL Server.</param>
public class ProductRepositoryImpl(IDbConnectionFactory connectionFactory) : IProductRepository
{
    private const string SelectAllQuery = "SELECT ProductoId, Nombre, Sku, Marca, Precio, Stock FROM [Market].[Producto]";
    private const string SelectByIdQuery = "SELECT ProductoId, Nombre, Sku, Marca, Precio, Stock FROM [Market].[Producto] WHERE ProductoId = @Id";
    private const string FindQuery = "SELECT ProductoId, Nombre, Sku, Marca, Precio, Stock FROM [Market].[Producto] WHERE (@Nombre IS NULL OR Nombre LIKE @Nombre) AND (@Marca IS NULL OR Marca = @Marca)";
    private const string InsertQuery = "INSERT INTO [Market].[Producto] (Nombre, Sku, Marca, Precio, Stock) VALUES (@Nombre, @Sku, @Marca, @Precio, @Stock)";
    private const string UpdateQuery = "UPDATE [Market].[Producto] SET Nombre = @Nombre, Sku = @Sku, Marca = @Marca, Precio = @Precio, Stock = @Stock WHERE ProductoId = @Id";
    private const string UpdateStockQuery = "UPDATE [Market].[Producto] SET Stock = @Stock WHERE ProductoId = @Id";

    /// <inheritdoc />
    public async IAsyncEnumerable<Product> GetAllAsync([EnumeratorCancellation] CancellationToken cancellationToken = default)
    {
        using var connection = (SqlConnection)connectionFactory.CreateConnection();
        using var command = new SqlCommand(SelectAllQuery, connection);
        
        await connection.OpenAsync(cancellationToken);
        using var reader = await command.ExecuteReaderAsync(cancellationToken);

        while (await reader.ReadAsync(cancellationToken))
        {
            yield return MapFromReader(reader).ToDomain()!;
        }
    }

    /// <inheritdoc />
    public async Task<Product?> GetByIdAsync(int productId, CancellationToken cancellationToken = default)
    {
        using var connection = (SqlConnection)connectionFactory.CreateConnection();
        using var command = new SqlCommand(SelectByIdQuery, connection);
        command.Parameters.AddWithValue("@Id", productId);

        await connection.OpenAsync(cancellationToken);
        using var reader = await command.ExecuteReaderAsync(cancellationToken);

        if (await reader.ReadAsync(cancellationToken))
        {
            return MapFromReader(reader).ToDomain();
        }

        return null;
    }

    /// <inheritdoc />
    public async IAsyncEnumerable<Product> FindAsync(
        string? name = null,
        string? brand = null,
        [EnumeratorCancellation] CancellationToken cancellationToken = default)
    {
        using var connection = (SqlConnection)connectionFactory.CreateConnection();
        using var command = new SqlCommand(FindQuery, connection);
        
        command.Parameters.AddWithValue("@Nombre", (object?)name ?? DBNull.Value);
        command.Parameters.AddWithValue("@Marca", (object?)brand ?? DBNull.Value);

        await connection.OpenAsync(cancellationToken);
        using var reader = await command.ExecuteReaderAsync(cancellationToken);

        while (await reader.ReadAsync(cancellationToken))
        {
            yield return MapFromReader(reader).ToDomain()!;
        }
    }

    /// <inheritdoc />
    public async Task AddAsync(Product product, CancellationToken cancellationToken = default)
    {
        var entity = product.ToEntity()!;
        using var connection = (SqlConnection)connectionFactory.CreateConnection();
        using var command = new SqlCommand(InsertQuery, connection);

        command.Parameters.AddWithValue("@Nombre", entity.Nombre);
        command.Parameters.AddWithValue("@Sku", entity.Sku);
        command.Parameters.AddWithValue("@Marca", (object?)entity.Marca ?? DBNull.Value);
        command.Parameters.AddWithValue("@Precio", entity.Precio);
        command.Parameters.AddWithValue("@Stock", entity.Stock);

        await connection.OpenAsync(cancellationToken);
        await command.ExecuteNonQueryAsync(cancellationToken);
    }

    /// <inheritdoc />
    public async Task UpdateAsync(Product product, CancellationToken cancellationToken = default)
    {
        var entity = product.ToEntity()!;
        using var connection = (SqlConnection)connectionFactory.CreateConnection();
        using var command = new SqlCommand(UpdateQuery, connection);

        command.Parameters.AddWithValue("@Id", entity.ProductoId);
        command.Parameters.AddWithValue("@Nombre", entity.Nombre);
        command.Parameters.AddWithValue("@Sku", entity.Sku);
        command.Parameters.AddWithValue("@Marca", (object?)entity.Marca ?? DBNull.Value);
        command.Parameters.AddWithValue("@Precio", entity.Precio);
        command.Parameters.AddWithValue("@Stock", entity.Stock);

        await connection.OpenAsync(cancellationToken);
        await command.ExecuteNonQueryAsync(cancellationToken);
    }

    /// <inheritdoc />
    public async Task UpdateStockAsync(int productId, int newStock, CancellationToken cancellationToken = default)
    {
        using var connection = (SqlConnection)connectionFactory.CreateConnection();
        using var command = new SqlCommand(UpdateStockQuery, connection);

        command.Parameters.AddWithValue("@Id", productId);
        command.Parameters.AddWithValue("@Stock", newStock);

        await connection.OpenAsync(cancellationToken);
        await command.ExecuteNonQueryAsync(cancellationToken);
    }

    /// <summary>
    /// Realiza el mapeo manual de un <see cref="SqlDataReader"/> a <see cref="ProductoEntity"/>.
    /// Este método es crucial para la compatibilidad con Native AOT ya que evita el uso de reflexión.
    /// </summary>
    private static ProductoEntity MapFromReader(SqlDataReader reader)
    {
        return new ProductoEntity(
            reader.GetInt32(reader.GetOrdinal("ProductoId")),
            reader.GetString(reader.GetOrdinal("Sku")))
        {
            Nombre = reader.GetString(reader.GetOrdinal("Nombre")),
            Marca = reader.IsDBNull(reader.GetOrdinal("Marca")) ? null : reader.GetString(reader.GetOrdinal("Marca")),
            Precio = reader.GetDecimal(reader.GetOrdinal("Precio")),
            Stock = reader.GetInt32(reader.GetOrdinal("Stock"))
        };
    }
}
