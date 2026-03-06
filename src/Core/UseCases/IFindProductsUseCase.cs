using UTMsql.Core.Entities;

namespace UTMsql.Core.UseCases;

/// <summary>
/// Filtering criteria for product search.
/// </summary>
/// <param name="Name">Partial name to search for.</param>
/// <param name="Brand">Specific brand to filter by.</param>
public record ProductFilter(string? Name = null, string? Brand = null);

/// <summary>
/// Contract for searching products based on specific criteria.
/// </summary>
public interface IFindProductsUseCase
{
    /// <summary>
    /// Executes the search based on the provided filter.
    /// </summary>
    IAsyncEnumerable<Product> ExecuteAsync(ProductFilter filter, CancellationToken cancellationToken = default);
}
