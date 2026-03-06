using UTMsql.Core.Entities;
using UTMsql.Infrastructure.Models.Data;
using System.Collections.Generic;
using System.Linq;

namespace UTMsql.Infrastructure.Mappers;

/// <summary>
/// Contiene métodos de extensión estáticos para el mapeo profundo del agregado Sale.
/// Orquesta la transformación entre Sale/SaleDetail (Dominio) y VentaEntity/DetalleVentaEntity (Datos).
/// </summary>
public static class SaleMapper
{
    #region To Domain

    /// <summary>
    /// Transforma una VentaEntity y su colección de detalles en un agregado de dominio Sale.
    /// Este método requiere que los productos correspondientes a los detalles ya hayan sido cargados.
    /// </summary>
    /// <param name="ventaEntity">La entidad de datos de la venta principal.</param>
    /// <param name="detallesEntity">La colección de entidades de datos de los detalles.</param>
    /// <param name="productos">La colección de productos de dominio correspondientes a los detalles.</param>
    /// <returns>Un objeto de dominio Sale completamente reconstruido, o null si la entidad principal es null.</returns>
    public static Sale? ToDomain(
        this VentaEntity? ventaEntity,
        IEnumerable<DetalleVentaEntity> detallesEntity,
        IEnumerable<Product> productos)
    {
        if (ventaEntity is null)
        {
            return null;
        }

        var sale = new Sale(ventaEntity.VentaId, ventaEntity.Folio)
        {
            Status = (SaleStatus)ventaEntity.Estatus,
            SaleDate = ventaEntity.FechaVenta
        };

        // Creamos un diccionario para una búsqueda eficiente de productos por ID.
        var productMap = productos.ToDictionary(p => p.ProductId);

        foreach (var detalleEntity in detallesEntity)
        {
            // Si el producto no se encuentra, se lanza una excepción para mantener la integridad del agregado.
            if (!productMap.TryGetValue(detalleEntity.ProductoId, out var product))
            {
                throw new InvalidOperationException($"No se pudo encontrar el producto con ID {detalleEntity.ProductoId} para reconstruir la venta.");
            }
            
            // Usamos el método AddDetail del agregado para construir el estado interno correctamente.
            sale.AddDetail(product, detalleEntity.Cantidad);
        }

        return sale;
    }

    #endregion

    #region To Entity

    /// <summary>
    /// Transforma un agregado de dominio Sale en su representación para la persistencia (VentaEntity y su lista de DetalleVentaEntity).
    /// </summary>
    /// <param name="sale">El agregado de dominio a convertir.</param>
    /// <returns>Una tupla conteniendo la VentaEntity y una colección de DetalleVentaEntity.</returns>
    public static (VentaEntity, IEnumerable<DetalleVentaEntity>)? ToEntity(this Sale? sale)
    {
        if (sale is null)
        {
            return null;
        }

        var ventaEntity = new VentaEntity(sale.SaleId, sale.Folio)
        {
            FechaVenta = sale.SaleDate,
            Estatus = (byte)sale.Status,
            // Los totales se toman del agregado de dominio, que es la fuente de verdad.
            TotalArticulos = sale.TotalItems,
            TotalVenta = sale.TotalSale
        };

        var detallesEntity = sale.Details.Select(d => d.ToEntity(sale.SaleId)).ToList();

        return (ventaEntity, detallesEntity);
    }

    /// <summary>
    /// Método de extensión privado para convertir un SaleDetail de dominio a su entidad de datos.
    /// </summary>
    private static DetalleVentaEntity ToEntity(this SaleDetail saleDetail, int ventaId)
    {
        // El DetalleID se asume que será generado por la base de datos en una inserción (IDENTITY).
        // Si se necesitara para una actualización, el modelo de dominio debería contemplarlo.
        return new DetalleVentaEntity(0, ventaId, saleDetail.Product.ProductId)
        {
            PrecioUnitario = saleDetail.UnitPrice,
            Cantidad = saleDetail.Quantity,
            TotalDetalle = saleDetail.TotalDetail
        };
    }

    #endregion
}
