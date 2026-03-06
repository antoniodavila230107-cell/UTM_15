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
/// Implementación de alto rendimiento del repositorio de ventas optimizada para Native AOT.
/// Utiliza ADO.NET puro para evitar la reflexión y maneja la jerarquía de agregados manualmente.
/// </summary>
/// <param name="connectionFactory">Factoría de conexiones inyectada.</param>
/// <param name="productRepository">Repositorio de productos para reconstruir el agregado de dominio.</param>
public class SaleRepositoryImpl(
    IDbConnectionFactory connectionFactory, 
    IProductRepository productRepository) : ISaleRepository
{
    private const string SelectSaleBase = "SELECT VentaId, Folio, FechaVenta, TotalArticulos, TotalVenta, Estatus FROM [Market].[Venta]";
    private const string SelectDetailsBySaleId = "SELECT DetalleId, VentaId, ProductoId, PrecioUnitario, Cantidad, TotalDetalle FROM [Market].[DetalleVenta] WHERE VentaId = @VentaId";

    /// <inheritdoc />
    public async IAsyncEnumerable<Sale> GetAllAsync([EnumeratorCancellation] CancellationToken cancellationToken = default)
    {
        using var connection = (SqlConnection)connectionFactory.CreateConnection();
        await connection.OpenAsync(cancellationToken);

        using var command = new SqlCommand(SelectSaleBase, connection);
        using var reader = await command.ExecuteReaderAsync(cancellationToken);

        var ventas = new List<VentaEntity>();
        while (await reader.ReadAsync(cancellationToken))
        {
            ventas.Add(MapVentaFromReader(reader));
        }
        await reader.CloseAsync();

        foreach (var ventaEntity in ventas)
        {
            yield return await GetFullSaleAsync(ventaEntity, connection, cancellationToken);
        }
    }

    /// <inheritdoc />
    public async Task<Sale?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        using var connection = (SqlConnection)connectionFactory.CreateConnection();
        await connection.OpenAsync(cancellationToken);

        using var command = new SqlCommand($"{SelectSaleBase} WHERE VentaId = @Id", connection);
        command.Parameters.AddWithValue("@Id", id);

        using var reader = await command.ExecuteReaderAsync(cancellationToken);
        if (!await reader.ReadAsync(cancellationToken)) return null;

        var ventaEntity = MapVentaFromReader(reader);
        await reader.CloseAsync();

        return await GetFullSaleAsync(ventaEntity, connection, cancellationToken);
    }

    /// <inheritdoc />
    public async IAsyncEnumerable<Sale> FindAsync(SaleFilter filter, [EnumeratorCancellation] CancellationToken cancellationToken = default)
    {
        using var connection = (SqlConnection)connectionFactory.CreateConnection();
        await connection.OpenAsync(cancellationToken);

        var query = SelectSaleBase + " WHERE 1=1";
        using var command = new SqlCommand();
        command.Connection = connection;

        if (filter.StartDate.HasValue)
        {
            query += " AND FechaVenta >= @Start";
            command.Parameters.AddWithValue("@Start", filter.StartDate.Value);
        }
        if (filter.EndDate.HasValue)
        {
            query += " AND FechaVenta <= @End";
            command.Parameters.AddWithValue("@End", filter.EndDate.Value);
        }
        if (filter.Status.HasValue)
        {
            query += " AND Estatus = @Status";
            command.Parameters.AddWithValue("@Status", (byte)filter.Status.Value);
        }

        command.CommandText = query;
        using var reader = await command.ExecuteReaderAsync(cancellationToken);
        
        var ventas = new List<VentaEntity>();
        while (await reader.ReadAsync(cancellationToken))
        {
            ventas.Add(MapVentaFromReader(reader));
        }
        await reader.CloseAsync();

        foreach (var ventaEntity in ventas)
        {
            yield return await GetFullSaleAsync(ventaEntity, connection, cancellationToken);
        }
    }

    /// <inheritdoc />
    public async Task<Sale> AddAsync(Sale sale, CancellationToken cancellationToken = default)
    {
        var (header, details) = sale.ToEntity()!.Value;

        using var connection = (SqlConnection)connectionFactory.CreateConnection();
        await connection.OpenAsync(cancellationToken);
        using var transaction = connection.BeginTransaction();

        try
        {
            const string insertSale = @"
                INSERT INTO [Market].[Venta] (Folio, FechaVenta, TotalArticulos, TotalVenta, Estatus)
                VALUES (@Folio, @Fecha, @TotalArt, @TotalVenta, @Estatus);
                SELECT SCOPE_IDENTITY();";

            using var cmdHeader = new SqlCommand(insertSale, connection, transaction);
            cmdHeader.Parameters.AddWithValue("@Folio", header.Folio);
            cmdHeader.Parameters.AddWithValue("@Fecha", header.FechaVenta);
            cmdHeader.Parameters.AddWithValue("@TotalArt", header.TotalArticulos);
            cmdHeader.Parameters.AddWithValue("@TotalVenta", header.TotalVenta);
            cmdHeader.Parameters.AddWithValue("@Estatus", header.Estatus);

            var newId = Convert.ToInt32(await cmdHeader.ExecuteScalarAsync(cancellationToken));

            const string insertDetail = @"
                INSERT INTO [Market].[DetalleVenta] (VentaId, ProductoId, PrecioUnitario, Cantidad, TotalDetalle)
                VALUES (@VentaId, @ProductoId, @Precio, @Cantidad, @TotalDet);";

            const string updateStock = @"
                UPDATE [Market].[Producto] SET Stock = Stock - @Cantidad 
                WHERE ProductoId = @ProductoId;";

            foreach (var detail in details)
            {
                using var cmdDetail = new SqlCommand(insertDetail, connection, transaction);
                cmdDetail.Parameters.AddWithValue("@VentaId", newId);
                cmdDetail.Parameters.AddWithValue("@ProductoId", detail.ProductoId);
                cmdDetail.Parameters.AddWithValue("@Precio", detail.PrecioUnitario);
                cmdDetail.Parameters.AddWithValue("@Cantidad", detail.Cantidad);
                cmdDetail.Parameters.AddWithValue("@TotalDet", detail.TotalDetalle);
                await cmdDetail.ExecuteNonQueryAsync(cancellationToken);

                using var cmdStock = new SqlCommand(updateStock, connection, transaction);
                cmdStock.Parameters.AddWithValue("@ProductoId", detail.ProductoId);
                cmdStock.Parameters.AddWithValue("@Cantidad", detail.Cantidad);
                await cmdStock.ExecuteNonQueryAsync(cancellationToken);
            }

            await transaction.CommitAsync(cancellationToken);
            
            // Retornamos el objeto reconstruido con su nuevo ID
            return (await GetByIdAsync(newId, cancellationToken))!;
        }
        catch
        {
            await transaction.RollbackAsync(cancellationToken);
            throw;
        }
    }

    /// <inheritdoc />
    public async Task UpdateAsync(Sale sale, CancellationToken cancellationToken = default)
    {
        var (header, details) = sale.ToEntity()!.Value;

        using var connection = (SqlConnection)connectionFactory.CreateConnection();
        await connection.OpenAsync(cancellationToken);
        using var transaction = connection.BeginTransaction();

        try
        {
            const string updateSale = @"
                UPDATE [Market].[Venta] SET TotalArticulos = @TotalArt, TotalVenta = @TotalVenta, Estatus = @Estatus
                WHERE VentaId = @Id";

            using var cmdHeader = new SqlCommand(updateSale, connection, transaction);
            cmdHeader.Parameters.AddWithValue("@Id", header.VentaId);
            cmdHeader.Parameters.AddWithValue("@TotalArt", header.TotalArticulos);
            cmdHeader.Parameters.AddWithValue("@TotalVenta", header.TotalVenta);
            cmdHeader.Parameters.AddWithValue("@Estatus", header.Estatus);
            await cmdHeader.ExecuteNonQueryAsync(cancellationToken);

            // Por simplicidad en este ejemplo, borramos y reinsertamos detalles
            // En producción se preferiría un Sync (Merge)
            using var cmdDelete = new SqlCommand("DELETE FROM [Market].[DetalleVenta] WHERE VentaId = @Id", connection, transaction);
            cmdDelete.Parameters.AddWithValue("@Id", header.VentaId);
            await cmdDelete.ExecuteNonQueryAsync(cancellationToken);

            const string insertDetail = @"
                INSERT INTO [Market].[DetalleVenta] (VentaId, ProductoId, PrecioUnitario, Cantidad, TotalDetalle)
                VALUES (@VentaId, @ProductoId, @Precio, @Cantidad, @TotalDet);";

            foreach (var detail in details)
            {
                using var cmdDetail = new SqlCommand(insertDetail, connection, transaction);
                cmdDetail.Parameters.AddWithValue("@VentaId", header.VentaId);
                cmdDetail.Parameters.AddWithValue("@ProductoId", detail.ProductoId);
                cmdDetail.Parameters.AddWithValue("@Precio", detail.PrecioUnitario);
                cmdDetail.Parameters.AddWithValue("@Cantidad", detail.Cantidad);
                cmdDetail.Parameters.AddWithValue("@TotalDet", detail.TotalDetalle);
                await cmdDetail.ExecuteNonQueryAsync(cancellationToken);
            }

            await transaction.CommitAsync(cancellationToken);
        }
        catch
        {
            await transaction.RollbackAsync(cancellationToken);
            throw;
        }
    }

    private async Task<Sale> GetFullSaleAsync(VentaEntity header, SqlConnection connection, CancellationToken ct)
    {
        var details = new List<DetalleVentaEntity>();
        using (var cmd = new SqlCommand(SelectDetailsBySaleId, connection))
        {
            cmd.Parameters.AddWithValue("@VentaId", header.VentaId);
            using var reader = await cmd.ExecuteReaderAsync(ct);
            while (await reader.ReadAsync(ct))
            {
                details.Add(MapDetailFromReader(reader));
            }
        }

        // Recuperar productos necesarios para el mapeo de dominio
        var products = new List<Product>();
        foreach (var detail in details)
        {
            var product = await productRepository.GetByIdAsync(detail.ProductoId, ct);
            if (product != null) products.Add(product);
        }

        return header.ToDomain(details, products)!;
    }

    private static VentaEntity MapVentaFromReader(SqlDataReader reader)
    {
        return new VentaEntity(
            reader.GetInt32(reader.GetOrdinal("VentaId")),
            reader.GetString(reader.GetOrdinal("Folio")))
        {
            FechaVenta = reader.GetDateTime(reader.GetOrdinal("FechaVenta")),
            TotalArticulos = reader.GetInt32(reader.GetOrdinal("TotalArticulos")),
            TotalVenta = reader.GetDecimal(reader.GetOrdinal("TotalVenta")),
            Estatus = reader.GetByte(reader.GetOrdinal("Estatus"))
        };
    }

    private static DetalleVentaEntity MapDetailFromReader(SqlDataReader reader)
    {
        return new DetalleVentaEntity(
            reader.GetInt32(reader.GetOrdinal("DetalleId")),
            reader.GetInt32(reader.GetOrdinal("VentaId")),
            reader.GetInt32(reader.GetOrdinal("ProductoId")))
        {
            PrecioUnitario = reader.GetDecimal(reader.GetOrdinal("PrecioUnitario")),
            Cantidad = reader.GetInt32(reader.GetOrdinal("Cantidad")),
            TotalDetalle = reader.GetDecimal(reader.GetOrdinal("TotalDetalle"))
        };
    }
}
