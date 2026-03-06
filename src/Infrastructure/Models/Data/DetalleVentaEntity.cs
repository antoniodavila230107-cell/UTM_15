namespace UTMsql.Infrastructure.Models.Data;

/// <summary>
/// Entidad de datos que representa la tabla DetalleVenta.
/// Optimizada para AOT, con setters init para inmutabilidad post-creación.
/// </summary>
public partial class DetalleVentaEntity(int detalleId, int ventaId, int productoId)
{
    /// <summary>
    /// ID único del detalle (PK).
    /// </summary>
    public int DetalleId { get; init; } = detalleId;

    /// <summary>
    /// ID de la venta a la que pertenece (FK).
    /// </summary>
    public int VentaId { get; init; } = ventaId;

    /// <summary>
    /// ID del producto vendido (FK).
    /// </summary>
    public int ProductoId { get; init; } = productoId;

    /// <summary>
    /// Precio del producto en la venta. Replica la restricción CHECK (>= 0) de SQL.
    /// </summary>
    public decimal PrecioUnitario
    {
        get => field;
        set
        {
            if (value < 0)
                throw new InvalidOperationException("El precio unitario no puede ser negativo.");
            field = value;
        }
    }

    /// <summary>
    /// Cantidad de unidades vendidas. Replica la restricción CHECK (> 0) de SQL.
    /// </summary>
    public int Cantidad
    {
        get => field;
        set
        {
            if (value <= 0)
                throw new InvalidOperationException("La cantidad debe ser mayor a cero.");
            field = value;
        }
    }

    /// <summary>
    /// Total de la línea (PrecioUnitario * Cantidad).
    /// </summary>
    public decimal TotalDetalle { get; init; }
}
