using System.Collections.ObjectModel;

namespace UTMsql.Core.Entities;

/// <summary>
/// Agregado Raíz que representa una transacción de venta completa.
/// Contiene una colección de detalles de venta y calcula los totales.
/// </summary>
public class Sale(int saleId, string folio)
{
    private readonly List<SaleDetail> _details = new();

    /// <summary>
    /// Identificador único de la venta.
    /// </summary>
    public int SaleId { get; } = saleId;

    /// <summary>
    /// Folio único de la transacción.
    /// </summary>
    public string Folio { get; } = folio;

    /// <summary>
    /// Fecha y hora en que se registró la venta. Se inicializa automáticamente con la fecha actual pero puede ser modificada.
    /// </summary>
    public DateTime SaleDate { get; set; } = DateTime.Now;

    /// <summary>
    /// Estado actual de la venta (Pendiente, Completada, Cancelada).
    /// </summary>
    public SaleStatus Status { get; set; } = SaleStatus.Pending;

    /// <summary>
    /// Colección de solo lectura de los detalles de la venta.
    /// </summary>
    public IReadOnlyCollection<SaleDetail> Details => new ReadOnlyCollection<SaleDetail>(_details);

    /// <summary>
    /// Calcula el número total de artículos en la venta.
    /// </summary>
    public int TotalItems => _details.Sum(d => d.Quantity);

    /// <summary>
    /// Calcula el monto total de la venta sumando los totales de cada detalle.
    /// </summary>
    public decimal TotalSale => _details.Sum(d => d.TotalDetail);

    /// <summary>
    /// Agrega un nuevo producto a la venta, creando una línea de detalle.
    /// </summary>
    /// <param name="product">El producto a agregar.</param>
    /// <param name="quantity">La cantidad de unidades.</param>
    public void AddDetail(Product product, int quantity)
    {
        if (product is null)
            throw new ArgumentNullException(nameof(product));

        // Opcional: Podríamos verificar si el producto ya está en la lista y agruparlo.
        // Por simplicidad, se agrega una nueva línea cada vez.
        var detail = new SaleDetail(product, quantity);
        _details.Add(detail);
    }
}
