using UTMsql.Core.Entities;

namespace UTMsql.Core.Repositories;

/// <summary>
/// Criterios de filtrado para la búsqueda de ventas.
/// Utiliza Primary Constructors y C# 14 'field' para validaciones de rango.
/// </summary>
/// <param name="StartDate">Fecha inicial del rango de búsqueda.</param>
/// <param name="EndDate">Fecha final del rango de búsqueda.</param>
/// <param name="Status">Estado de la venta a filtrar.</param>
public record SaleFilter(DateTime? StartDate = null, DateTime? EndDate = null, SaleStatus? Status = null)
{
    /// <summary>
    /// Fecha final con validación de integridad de rango mediante el keyword 'field' de C# 14.
    /// </summary>
    public DateTime? EndDate 
    { 
        get => field; 
        init 
        {
            if (value.HasValue && StartDate.HasValue && value < StartDate)
                throw new ArgumentException("La fecha final no puede ser anterior a la fecha inicial.");
            field = value;
        } 
    } = EndDate;
}

/// <summary>
/// Contrato de repositorio para el Agregado Raíz 'Sale'.
/// Optimizado para .NET 10 Native AOT y procesamiento eficiente de flujos de datos.
/// </summary>
public interface ISaleRepository
{
    /// <summary>
    /// Obtiene todas las ventas registradas mediante un flujo asíncrono.
    /// Ideal para procesamiento de grandes volúmenes sin sobrecargar la memoria.
    /// </summary>
    /// <param name="cancellationToken">Token para cancelación cooperativa.</param>
    /// <returns>Un enumerador asíncrono de objetos de dominio Sale.</returns>
    IAsyncEnumerable<Sale> GetAllAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// Recupera una venta específica por su identificador único, incluyendo sus detalles.
    /// </summary>
    /// <param name="id">Identificador único de la venta.</param>
    /// <param name="cancellationToken">Token para cancelación cooperativa.</param>
    /// <returns>La instancia de Sale si existe; de lo contrario, null.</returns>
    Task<Sale?> GetByIdAsync(int id, CancellationToken cancellationToken = default);

    /// <summary>
    /// Busca ventas que coincidan con los criterios especificados en el filtro.
    /// Evita el uso de expresiones dinámicas para mantener compatibilidad con Native AOT.
    /// </summary>
    /// <param name="filter">Objeto con los criterios de búsqueda.</param>
    /// <param name="cancellationToken">Token para cancelación cooperativa.</param>
    /// <returns>Un flujo asíncrono de ventas filtradas.</returns>
    IAsyncEnumerable<Sale> FindAsync(SaleFilter filter, CancellationToken cancellationToken = default);

    /// <summary>
    /// Registra una nueva venta y sus detalles en el sistema.
    /// </summary>
    /// <param name="sale">El objeto de dominio Sale a persistir.</param>
    /// <param name="cancellationToken">Token para cancelación cooperativa.</param>
    /// <returns>La venta persistida con su ID generado por la base de datos.</returns>
    Task<Sale> AddAsync(Sale sale, CancellationToken cancellationToken = default);

    /// <summary>
    /// Actualiza una venta existente y sincroniza sus detalles.
    /// </summary>
    /// <param name="sale">El objeto de dominio Sale con los cambios.</param>
    /// <param name="cancellationToken">Token para cancelación cooperativa.</param>
    /// <returns>Una tarea que representa la operación asíncrona.</returns>
    Task UpdateAsync(Sale sale, CancellationToken cancellationToken = default);
}
