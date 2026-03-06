namespace UTMsql.Core.Entities;

/// <summary>
/// Representa la línea de detalle de una venta, capturando un producto y su precio en un momento específico.
/// </summary>
public class SaleDetail
{
    /// <summary>
    /// El producto que se está vendiendo en esta línea de detalle.
    /// </summary>
    public Product Product { get; }

    /// <summary>
    /// El precio unitario del producto al momento de la venta.
    /// Se congela para preservar el historial de precios.
    /// </summary>
    public decimal UnitPrice { get; }

    /// <summary>
    /// Cantidad de unidades vendidas del producto.
    /// La validación asegura que la cantidad sea positiva.
    /// </summary>
    public int Quantity
    {
        get => field;
        private set
        {
            if (value <= 0)
                throw new ArgumentOutOfRangeException(nameof(Quantity), "La cantidad debe ser mayor a cero.");
            field = value;
        }
    }

    /// <summary>
    /// Calcula el total para esta línea de detalle.
    /// </summary>
    public decimal TotalDetail => UnitPrice * Quantity;

    /// <summary>
    /// Crea una nueva línea de detalle de venta.
    /// </summary>
    /// <param name="product">El producto a vender.</param>
    /// <param name="quantity">La cantidad de unidades vendidas.</param>
    public SaleDetail(Product product, int quantity)
    {
        Product = product ?? throw new ArgumentNullException(nameof(product));
        UnitPrice = product.Price; // Captura el precio actual del producto.
        Quantity = quantity;
    }
}
