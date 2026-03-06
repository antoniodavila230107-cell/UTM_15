using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using UTMsql.Core.Entities;

namespace UTMsql.Core.Repositories;

/// <summary>
/// Define el contrato para el repositorio de productos, abstrayendo las operaciones de persistencia.
/// Esta interfaz trabaja exclusivamente con la entidad de dominio <see cref="Product"/>.
/// </summary>
public interface IProductRepository
{
    /// <summary>
    /// Recupera todos los productos de forma asíncrona.
    /// Utiliza <see cref="IAsyncEnumerable{T}"/> para permitir el procesamiento de datos en streaming,
    /// optimizando el uso de memoria para grandes conjuntos de resultados en .NET 10.
    /// </summary>
    /// <param name="cancellationToken">Token para cancelar la operación asíncrona.</param>
    /// <returns>Un <see cref="IAsyncEnumerable{Product}"/> de todos los productos.</returns>
    IAsyncEnumerable<Product> GetAllAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// Recupera un producto específico por su identificador único.
    /// </summary>
    /// <param name="productId">El ID del producto a recuperar.</param>
    /// <param name="cancellationToken">Token para cancelar la operación asíncrona.</param>
    /// <returns>Una <see cref="Task{Product}"/> que contiene el producto encontrado, o null si no existe.</returns>
    Task<Product?> GetByIdAsync(int productId, CancellationToken cancellationToken = default);

    /// <summary>
    /// Busca productos que coincidan con los criterios especificados.
    /// </summary>
    /// <param name="name">Parte del nombre del producto a buscar (opcional).</param>
    /// <param name="brand">Marca del producto a buscar (opcional).</param>
    /// <param name="cancellationToken">Token para cancelar la operación asíncrona.</param>
    /// <returns>Un <see cref="IAsyncEnumerable{Product}"/> de productos que cumplen con los criterios.</returns>
    IAsyncEnumerable<Product> FindAsync(
        string? name = null,
        string? brand = null,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Agrega un nuevo producto al repositorio.
    /// </summary>
    /// <param name="product">El objeto de dominio <see cref="Product"/> a agregar.</param>
    /// <param name="cancellationToken">Token para cancelar la operación asíncrona.</param>
    /// <returns>Una <see cref="Task"/> que representa la operación asíncrona.</returns>
    Task AddAsync(Product product, CancellationToken cancellationToken = default);

    /// <summary>
    /// Actualiza un producto existente en el repositorio.
    /// </summary>
    /// <param name="product">El objeto de dominio <see cref="Product"/> con los datos actualizados.</param>
    /// <param name="cancellationToken">Token para cancelar la operación asíncrona.</param>
    /// <returns>Una <see cref="Task"/> que representa la operación asíncrona.</returns>
    Task UpdateAsync(Product product, CancellationToken cancellationToken = default);

    /// <summary>
    /// Actualiza atómicamente el stock de un producto específico.
    /// </summary>
    /// <param name="productId">El ID del producto cuyo stock se va a actualizar.</param>
    /// <param name="newStock">La nueva cantidad de stock del producto.</param>
    /// <param name="cancellationToken">Token para cancelar la operación asíncrona.</param>
    /// <returns>Una <see cref="Task"/> que representa la operación asíncrona.</returns>
    Task UpdateStockAsync(int productId, int newStock, CancellationToken cancellationToken = default);
}
