namespace UTMsql.Core.Entities;

/// <summary>
/// Define los posibles estados de una venta en el dominio.
/// </summary>
public enum SaleStatus
{
    /// <summary>
    /// La venta ha sido registrada pero aún no se ha completado el proceso.
    /// </summary>
    Pending = 1,

    /// <summary>
    /// La venta se ha finalizado y pagado exitosamente.
    /// </summary>
    Completed = 2,

    /// <summary>
    /// La venta ha sido anulada.
    /// </summary>
    Cancelled = 3
}
