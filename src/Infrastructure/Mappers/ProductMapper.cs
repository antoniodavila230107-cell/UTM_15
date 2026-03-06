using UTMsql.Core.Entities;
using UTMsql.Infrastructure.Models.Data;

namespace UTMsql.Infrastructure.Mappers;

/// <summary>
/// Contiene métodos de extensión estáticos para mapear entre las entidades de dominio y de datos de Producto.
/// Esta clase utiliza un enfoque 100% estático, sin reflexión, para garantizar la máxima eficiencia
/// y compatibilidad con la compilación Native AOT.
/// </summary>
public static class ProductMapper
{
    /// <summary>
    /// Transforma una entidad de datos <see cref="ProductoEntity"/> a un objeto de dominio <see cref="Product"/>.
    /// </summary>
    /// <param name="entity">La entidad de datos a convertir.</param>
    /// <returns>Un nuevo objeto de dominio <see cref="Product"/>, o null si la entidad de entrada es null.</returns>
    public static Product? ToDomain(this ProductoEntity? entity)
    {
        if (entity is null)
        {
            return null;
        }

        // Se utiliza el constructor primario del objeto de dominio para los campos inmutables.
        var domainObject = new Product(entity.ProductoId, entity.Sku)
        {
            // Se mapean las propiedades restantes, resolviendo las diferencias de nomenclatura.
            Name = entity.Nombre,
            Brand = entity.Marca,
            Price = entity.Precio,
            Stock = entity.Stock
        };

        return domainObject;
    }

    /// <summary>
    /// Transforma un objeto de dominio <see cref="Product"/> a una entidad de datos <see cref="ProductoEntity"/>.
    /// </summary>
    /// <param name="domainObject">El objeto de dominio a convertir.</param>
    /// <returns>Una nueva entidad de datos <see cref="ProductoEntity"/>, o null si el objeto de entrada es null.</returns>
    public static ProductoEntity? ToEntity(this Product? domainObject)
    {
        if (domainObject is null)
        {
            return null;
        }

        // Se utiliza el constructor primario de la entidad de datos.
        var entity = new ProductoEntity(domainObject.ProductId, domainObject.Sku)
        {
            // Se mapean las propiedades restantes. Los setters 'init' son compatibles con esta inicialización.
            Nombre = domainObject.Name,
            Marca = domainObject.Brand,
            Precio = domainObject.Price,
            Stock = domainObject.Stock
        };

        return entity;
    }
}
