namespace UTMsql.Infrastructure.Models.Data;

/// <summary>
/// Entidad de datos que representa la tabla Producto.
/// optimizada para AOT, usando setters init para inmutabilidad post-creación.
/// </summary>
public partial class ProductoEntity(int productoId, string sku)
{
    /// <summary>
    /// ID único del producto (PK).
    /// </summary>
    public int ProductoId { get; init; } = productoId;

    /// <summary>
    /// Nombre descriptivo del producto.
    /// </summary>
    public required string Nombre { get; init; }

    /// <summary>
    /// Código de Almacenamiento (SKU).
    /// </summary>
    public string Sku { get; init; } = sku;

    /// <summary>
    /// Marca del producto (opcional).
    /// </summary>
    public string? Marca { get; init; }

    /// <summary>
    /// Precio de venta del producto. Replica la restricción CHECK (>= 0) de SQL.
    /// </summary>
    public decimal Precio
    {
        get => field;
        set
        {
            if (value < 0)
                throw new InvalidOperationException("El precio no puede ser un valor negativo.");
            field = value;
        }
    }

    /// <summary>
    /// Unidades disponibles. Replica la restricción CHECK (>= 0) de SQL.
    /// </summary>
    public int Stock
    {
        get => field;
        set
        {
            if (value < 0)
                throw new InvalidOperationException("El stock no puede ser un valor negativo.");
            field = value;
        }
    }
}
