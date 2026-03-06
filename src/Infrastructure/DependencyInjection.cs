using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Configuration;
using UTMsql.Infrastructure.Data;
using UTMsql.Core.Repositories;
using UTMsql.Infrastructure.Repositories;
using UTMsql.Core.UseCases;
using UTMsql.Application;

namespace UTMsql.Infrastructure;

/// <summary>
/// Clase de extensión para la modularización de servicios.
/// </summary>
public static class InfrastructureExtensions
{
    /// <summary>
    /// Configura la infraestructura de persistencia con validación temprana.
    /// </summary>
    public static IServiceCollection AddPersistence(this IServiceCollection services, IConfiguration configuration)
    {
        // Registro de opciones con validación OnStart para Native AOT
        services.AddOptions<DatabaseOptions>()
                .Bind(configuration.GetSection(DatabaseOptions.SectionName))
                .ValidateOnStart();

        services.AddSingleton<IDbConnectionFactory, SqlConnectionFactory>();
        
        // Repositorios
        services.AddScoped<IProductRepository, ProductRepositoryImpl>();
        services.AddScoped<ISaleRepository, SaleRepositoryImpl>();
        services.AddScoped<ICustomerRepository>(sp => 
        {
            var options = sp.GetRequiredService<Microsoft.Extensions.Options.IOptions<DatabaseOptions>>();
            return new CustomerRepositoryImpl(options.Value.DefaultConnection);
        });

        return services;
    }

    /// <summary>
    /// Registra todos los casos de uso de la capa de aplicación.
    /// </summary>
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        // Product Use Cases
        services.AddScoped<IGetAllProductsUseCase, GetAllProductsUseCaseImpl>();
        services.AddScoped<IGetProductByIdUseCase, GetProductByIdUseCaseImpl>();
        services.AddScoped<IFindProductsUseCase, FindProductsUseCaseImpl>();
        services.AddScoped<ICreateProductUseCase, CreateProductUseCaseImpl>();
        services.AddScoped<IUpdateProductUseCase, UpdateProductUseCaseImpl>();
        services.AddScoped<IUpdateProductStockUseCase, UpdateProductStockUseCaseImpl>();
        services.AddScoped<ILowStockAlertUseCase, LowStockAlertUseCaseImpl>();

        // Sale Use Cases
        services.AddScoped<IFetchAllSalesUseCase, FetchAllSalesUseCaseImpl>();
        services.AddScoped<IFetchSaleByIdUseCase, FetchSaleByIdUseCaseImpl>();
        services.AddScoped<IFetchSalesByFilterUseCase, FetchSalesByFilterUseCaseImpl>();
        services.AddScoped<ICreateSaleUseCase, CreateSaleUseCaseImpl>();
        services.AddScoped<IUpdateSaleStatusUseCase, UpdateSaleStatusUseCaseImpl>();

        // Customer Use Cases
        services.AddScoped<IRegisterCustomerUseCase, RegisterCustomerUseCaseImpl>();
        services.AddScoped<IFindCustomerByEmailUseCase, FindCustomerByEmailUseCaseImpl>();

        return services;
    }
}
