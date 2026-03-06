namespace UTMsql.Core.Entities;

/// <summary>
/// Representa un producto en el dominio de negocio.
/// Esta entidad encapsula la información y las reglas de negocio de un producto.
/// </summary>
public class Product(int productId, string sku)
{
    /// <summary>
    /// Identificador único del producto.
    /// </summary>
    public int ProductId { get; } = productId;

    /// <summary>
    /// Nombre del producto.
    /// </summary>
    public required string Name
    {
        get => field;
        set
        {
            if (string.IsNullOrWhiteSpace(value) || value.Length < 3)
                throw new ArgumentException("El nombre del producto debe tener al menos 3 caracteres.");
            field = value;
        }
    }

    /// <summary>
    /// Código único de almacenamiento (SKU).
    /// </summary>
    public string Sku { get; } = sku;

    /// <summary>
    /// Marca del producto (opcional).
    /// </summary>
    public string? Brand { get; set; }

    /// <summary>
    /// Precio de venta del producto.
    /// La validación previene precios negativos a nivel de dominio.
    /// </summary>
    public decimal Price
    {
        get => field;
        set
        {
            if (value < 0)
                throw new ArgumentOutOfRangeException(nameof(Price), "El precio del producto no puede ser negativo.");
            field = value;
        }
    }

    /// <summary>
    /// Cantidad de unidades en stock.
    /// La validación previene stock negativo.
    /// </summary>
    public int Stock
    {
        get => field;
        set
        {
            if (value < 0)
                throw new ArgumentOutOfRangeException(nameof(Stock), "El stock no puede ser negativo.");
            field = value;
        }
    }
}
