namespace UTMsql.Infrastructure.Models.Data;

/// <summary>
/// Entidad de datos que representa la tabla Venta.
/// Optimizada para AOT, con setters init para inmutabilidad post-creación.
/// </summary>
public partial class VentaEntity(int ventaId, string folio)
{
    /// <summary>
    /// ID único de la venta (PK).
    /// </summary>
    public int VentaId { get; init; } = ventaId;

    /// <summary>
    /// Folio único de la transacción.
    /// </summary>
    public string Folio { get; init; } = folio;

    /// <summary>
    /// Fecha y hora de la venta.
    /// </summary>
    public DateTime FechaVenta { get; init; }

    /// <summary>
    /// Número total de artículos en la venta.
    /// </summary>
    public int TotalArticulos { get; init; }

    /// <summary>
    /// Monto total de la venta.
    /// </summary>
    public decimal TotalVenta { get; init; }

    /// <summary>
    /// Estatus de la venta. Replica la restricción CHECK (1, 2, 3) de SQL.
    /// </summary>
    public byte Estatus
    {
        get => field;
        set
        {
            if (value is < 1 or > 3)
                throw new InvalidOperationException("El estatus debe ser 1 (Pendiente), 2 (Completada) o 3 (Cancelada).");
            field = value;
        }
    }
}
