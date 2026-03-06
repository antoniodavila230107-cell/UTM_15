using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Configuration;
using UTMsql.Infrastructure;
using UTMsql.Core.Entities;
using UTMsql.Core.UseCases;
using UTMsql.Core.Repositories;

// 1. Configuración de HostApplicationBuilder para .NET 10 y C# 14
var builder = Host.CreateApplicationBuilder(args);

// Carga explícita de User Secrets en Desarrollo
if (builder.Environment.IsDevelopment())
{
    builder.Configuration.AddUserSecrets<Program>();
}

// Registro de servicios de persistencia y aplicación mediante bloques de extensión
builder.Services.AddPersistence(builder.Configuration);
builder.Services.AddApplication();

using IHost host = builder.Build();

// 2. Arte ASCII y UI de Consola con Raw String Literals (C# 14)
const string Header = """
    ================================================
       UTMsql CLI: PRODUCT MANAGEMENT SYSTEM 2026
    ================================================
       Architecture: Clean Architecture | AOT Ready
    ================================================
    """;

bool running = true;
while (running)
{
    Console.Clear();
    Console.ForegroundColor = ConsoleColor.Cyan;
    Console.WriteLine(Header);
    Console.ResetColor();
    Console.WriteLine("""
    [1] List all products
    [2] Find product by ID
    [3] Register new product
    [4] Low stock alerts
    [5] Fetch sales by date filter
    [6] Register new customer
    [7] Verify customer registration
    [8] Register new sale (Affects Stock)
    [9] Full sales history
    [10] Exit
    """);
    Console.Write("\nChoose an option: ");

    string? choice = Console.ReadLine();
    
    // Resolución de servicios Scoped mediante un IServiceScope manual
    using var scope = host.Services.CreateScope();
    var provider = scope.ServiceProvider;

    try
    {
        switch (choice)
        {
            case "1":
                await ListAllProducts(provider.GetRequiredService<IGetAllProductsUseCase>());
                break;
            case "2":
                await FindProductById(provider.GetRequiredService<IGetProductByIdUseCase>());
                break;
            case "3":
                await RegisterProduct(provider.GetRequiredService<ICreateProductUseCase>());
                break;
            case "4":
                await ShowLowStockAlerts(provider.GetRequiredService<ILowStockAlertUseCase>());
                break;
            case "5":
                await FetchSalesByFilter(provider.GetRequiredService<IFetchSalesByFilterUseCase>());
                break;
            case "6":
                await RegisterCustomer(provider.GetRequiredService<IRegisterCustomerUseCase>());
                break;
            case "7":
                await VerifyCustomer(provider.GetRequiredService<IFindCustomerByEmailUseCase>());
                break;
            case "8":
                await RegisterSale(
                    provider.GetRequiredService<ICreateSaleUseCase>(),
                    provider.GetRequiredService<IFindProductsUseCase>());
                break;
            case "9":
                await ShowFullSalesHistory(provider.GetRequiredService<IFetchAllSalesUseCase>());
                break;
            case "10":
                running = false;
                break;
            default:
                Console.WriteLine("Invalid option. Press any key to try again.");
                Console.ReadKey();
                break;
        }
    }
    catch (Exception ex)
    {
        Console.ForegroundColor = ConsoleColor.Red;
        Console.WriteLine($"\n[ERROR]: {ex.Message}");
        Console.ResetColor();
        Console.WriteLine("\nPress any key to return to the menu.");
        Console.ReadKey();
    }
}

Console.WriteLine("Exiting... Goodbye.");

// --- Métodos de Soporte UX (Desacoplados de la Lógica de Negocio) ---

static async Task VerifyCustomer(IFindCustomerByEmailUseCase useCase)
{
    Console.WriteLine("\n--- VERIFY CUSTOMER REGISTRATION ---");
    Console.Write("Enter Customer Email: ");
    string email = Console.ReadLine() ?? string.Empty;

    if (string.IsNullOrWhiteSpace(email))
    {
        Console.WriteLine("Email cannot be empty.");
        Console.ReadKey();
        return;
    }

    var customer = await useCase.ExecuteAsync(email);

    if (customer is null)
    {
        Console.ForegroundColor = ConsoleColor.Yellow;
        Console.WriteLine($"\nNo customer found with email: {email}");
        Console.ResetColor();
    }
    else
    {
        Console.ForegroundColor = ConsoleColor.Green;
        Console.WriteLine("\n--- CUSTOMER FOUND ---");
        Console.ResetColor();
        Console.WriteLine($"ID:        {customer.CustomerId}");
        Console.WriteLine($"Full Name: {customer.FullName}");
        Console.WriteLine($"Email:     {customer.Email}");
        Console.WriteLine($"Status:    {(customer.IsActive ? "Active" : "Inactive")}");
    }

    Console.WriteLine("\nPress any key to return.");
    Console.ReadKey();
}

static async Task RegisterCustomer(IRegisterCustomerUseCase useCase)
{
    Console.WriteLine("\n--- REGISTER NEW CUSTOMER ---");
    
    // De acuerdo con Customer.cs: customerId, fullName, email, isActive
    Console.Write("Full Name: ");
    string fullName = Console.ReadLine() ?? string.Empty;

    Console.Write("Email: ");
    string email = Console.ReadLine() ?? string.Empty;

    Console.Write("Is Active? (y/n, default y): ");
    string? activeInput = Console.ReadLine()?.ToLower();
    bool isActive = string.IsNullOrWhiteSpace(activeInput) || activeInput == "y";

    // Nota: Aunque el constructor pide customerId, para registro nuevo el DB genera el ID (Identity)
    // Usamos 0 como placeholder para el ID inicial.
    var customer = new Customer(0, fullName, email, isActive);

    int newId = await useCase.ExecuteAsync(customer);
    
    Console.ForegroundColor = ConsoleColor.Green;
    Console.WriteLine($"\nCustomer registered successfully with ID: {newId}!");
    Console.ResetColor();
    Console.WriteLine("\nPress any key to return.");
    Console.ReadKey();
}

static async Task FetchSalesByFilter(IFetchSalesByFilterUseCase useCase)
{
    Console.WriteLine("\n--- FETCH SALES BY DATE RANGE ---");
    
    Console.Write("Start Date (yyyy-MM-dd, optional): ");
    DateTime? startDate = DateTime.TryParse(Console.ReadLine(), out var start) ? start : null;

    Console.Write("End Date (yyyy-MM-dd, optional): ");
    DateTime? endDate = DateTime.TryParse(Console.ReadLine(), out var end) ? end : null;

    var filter = new SaleFilter(startDate, endDate);

    Console.WriteLine("\n--- SALES RESULTS ---");
    // Table header with C# 14 interpolation
    string headerLine = $"{"Folio",-15} | {"Fecha Venta",-20} | {"Total Venta",15}";
    Console.WriteLine(headerLine);
    Console.WriteLine(new string('-', headerLine.Length));

    await foreach (var sale in useCase.ExecuteAsync(filter))
    {
        // Result formatting with C# 14 interpolation
        Console.WriteLine($"{sale.Folio,-15} | {sale.SaleDate,-20:yyyy-MM-dd HH:mm} | {sale.TotalSale,15:C}");
    }
    
    Console.WriteLine("\nPress any key to return.");
    Console.ReadKey();
}

static async Task ShowLowStockAlerts(ILowStockAlertUseCase useCase)
{
    Console.Write("\nEnter stock threshold: ");
    if (!int.TryParse(Console.ReadLine(), out int threshold))
    {
        Console.WriteLine("Invalid threshold. Must be a number.");
        Console.ReadKey();
        return;
    }

    Console.WriteLine($"\n--- LOW STOCK ALERTS (Threshold: {threshold}) ---");
    string headerLine = $"{"ID",-5} | {"Name",-25} | {"Stock",-10}";
    Console.WriteLine(headerLine);
    Console.WriteLine(new string('-', headerLine.Length));

    await foreach (var product in useCase.ExecuteAsync(threshold))
    {
        Console.WriteLine($"{product.ProductId,-5} | {product.Name,-25} | {product.Stock,-10}");
    }

    Console.WriteLine("\nPress any key to return.");
    Console.ReadKey();
}

static async Task ListAllProducts(IGetAllProductsUseCase useCase)
{
    Console.WriteLine("\n--- PRODUCT CATALOG ---");
    Console.WriteLine("{0,-5} | {1,-20} | {2,-10} | {3,-10}", "ID", "Name", "SKU", "Price");
    Console.WriteLine(new string('-', 55));

    await foreach (var product in useCase.ExecuteAsync())
    {
        Console.WriteLine("{0,-5} | {1,-20} | {2,-10} | {3,10:C}", 
            product.ProductId, 
            product.Name.Length > 20 ? product.Name[..17] + "..." : product.Name, 
            product.Sku, 
            product.Price);
    }
    Console.WriteLine("\nPress any key to return.");
    Console.ReadKey();
}

static async Task FindProductById(IGetProductByIdUseCase useCase)
{
    Console.Write("\nEnter Product ID: ");
    if (!int.TryParse(Console.ReadLine(), out int id))
    {
        Console.WriteLine("Invalid ID format. Must be a number.");
        Console.ReadKey();
        return;
    }

    var product = await useCase.ExecuteAsync(id);
    if (product is null)
    {
        Console.WriteLine($"Product with ID {id} not found.");
    }
    else
    {
        Console.WriteLine("\n--- PRODUCT DETAILS ---");
        Console.WriteLine($"ID:    {product.ProductId}");
        Console.WriteLine($"Name:  {product.Name}");
        Console.WriteLine($"SKU:   {product.Sku}");
        Console.WriteLine($"Brand: {product.Brand ?? "N/A"}");
        Console.WriteLine($"Price: {product.Price:C}");
        Console.WriteLine($"Stock: {product.Stock}");
    }
    Console.WriteLine("\nPress any key to return.");
    Console.ReadKey();
}

static async Task RegisterProduct(ICreateProductUseCase useCase)
{
    Console.WriteLine("\n--- REGISTER NEW PRODUCT ---");
    
    Console.Write("Name: ");
    string name = Console.ReadLine() ?? string.Empty;

    Console.Write("SKU: ");
    string sku = Console.ReadLine() ?? string.Empty;

    Console.Write("Brand (Optional): ");
    string? brand = Console.ReadLine();

    Console.Write("Price: ");
    if (!decimal.TryParse(Console.ReadLine(), out decimal price))
        throw new ArgumentException("Invalid price format.");

    Console.Write("Initial Stock: ");
    if (!int.TryParse(Console.ReadLine(), out int stock))
        throw new ArgumentException("Invalid stock format.");

    // Mapeo manual de entrada a objeto de dominio (Domain-Driven)
    var product = new Product(0, sku) // ID 0 para creación
    {
        Name = name,
        Brand = string.IsNullOrWhiteSpace(brand) ? null : brand,
        Price = price,
        Stock = stock
    };

    await useCase.ExecuteAsync(product);
    Console.ForegroundColor = ConsoleColor.Green;
    Console.WriteLine("\nProduct registered successfully!");
    Console.ResetColor();
    Console.WriteLine("\nPress any key to return.");
    Console.ReadKey();
}

static async Task RegisterSale(ICreateSaleUseCase createSaleUseCase, IFindProductsUseCase findProductsUseCase)
{
    Console.WriteLine("\n--- REGISTER NEW SALE ---");
    
    // Prompt for Sale Date
    Console.Write("Enter Sale Date (default is now, format YYYY-MM-DD): ");
    string? dateInput = Console.ReadLine();
    DateTime saleDate = DateTime.Now;
    if (!string.IsNullOrWhiteSpace(dateInput) && DateTime.TryParse(dateInput, out DateTime parsedDate))
    {
        saleDate = parsedDate;
    }

    // Generate a simple folio for the sale
    string folio = $"SALE-{saleDate:yyyyMMdd}-{Guid.NewGuid().ToString()[..4].ToUpper()}";
    var sale = new Sale(0, folio) { SaleDate = saleDate };
    bool addingProducts = true;

    while (addingProducts)
    {
        Console.Write("\nEnter Product Name (partial or full): ");
        string? searchTerm = Console.ReadLine();
        if (string.IsNullOrWhiteSpace(searchTerm)) break;
        
        if (searchTerm.Length < 3)
        {
            Console.WriteLine("Search term must be at least 3 characters.");
            continue;
        }

        var products = new List<Product>();
        await foreach (var p in findProductsUseCase.ExecuteAsync(new ProductFilter(searchTerm)))
        {
            products.Add(p);
        }

        if (products.Count == 0)
        {
            Console.WriteLine($"No products found matching '{searchTerm}'.");
            continue;
        }

        Product selectedProduct;
        if (products.Count == 1)
        {
            selectedProduct = products[0];
            Console.WriteLine($"Selected: {selectedProduct.Name} | Price: {selectedProduct.Price:C} | Stock: {selectedProduct.Stock}");
        }
        else
        {
            Console.WriteLine("\nMultiple products found. Please select one:");
            for (int i = 0; i < products.Count; i++)
            {
                Console.WriteLine($"[{i + 1}] {products[i].Name} (SKU: {products[i].Sku}) - {products[i].Price:C} [Stock: {products[i].Stock}]");
            }
            Console.Write("Choice (1-{0}): ", products.Count);
            if (!int.TryParse(Console.ReadLine(), out int choice) || choice < 1 || choice > products.Count)
            {
                Console.WriteLine("Invalid choice. Skipping item.");
                continue;
            }
            selectedProduct = products[choice - 1];
        }

        Console.Write($"Enter Quantity for {selectedProduct.Name}: ");
        if (!int.TryParse(Console.ReadLine(), out int quantity) || quantity <= 0)
        {
            Console.WriteLine("Invalid quantity. Skipping item.");
            continue;
        }

        if (quantity > selectedProduct.Stock)
        {
            Console.WriteLine($"Insufficient stock. Only {selectedProduct.Stock} available. Skipping item.");
            continue;
        }

        sale.AddDetail(selectedProduct, quantity);
        Console.WriteLine($"Added {quantity} x {selectedProduct.Name} to sale.");

        Console.Write("\nAdd another product? (y/n, default n): ");
        string? moreInput = Console.ReadLine()?.ToLower();
        addingProducts = moreInput == "y";
    }

    if (sale.TotalItems == 0)
    {
        Console.WriteLine("\nSale cancelled (no items added).");
        Console.WriteLine("\nPress any key to return.");
        Console.ReadKey();
        return;
    }

    // Show Sale Summary with Stock Impact
    Console.WriteLine("\n--- SALE SUMMARY ---");
    Console.WriteLine($"Folio: {sale.Folio}");
    Console.WriteLine($"Date:  {sale.SaleDate:yyyy-MM-dd HH:mm}");
    Console.WriteLine(new string('-', 85));
    Console.WriteLine($"{"Product",-30} | {"Price",10} | {"Qty",5} | {"Subtotal",12} | {"Stock Impact",15}");
    Console.WriteLine(new string('-', 85));

    foreach (var detail in sale.Details)
    {
        string stockImpact = $"{detail.Product.Stock} -> {detail.Product.Stock - detail.Quantity}";
        Console.WriteLine($"{detail.Product.Name,-30} | {detail.UnitPrice,10:C} | {detail.Quantity,5} | {detail.TotalDetail,12:C} | {stockImpact,15}");
    }
    Console.WriteLine(new string('-', 85));
    Console.WriteLine($"{"TOTAL:",-30} | {"",10} | {sale.TotalItems,5} | {sale.TotalSale,12:C} |");
    Console.WriteLine(new string('-', 85));

    Console.Write("\nConfirm registration? (y/n, default y): ");
    string? confirm = Console.ReadLine()?.ToLower();
    if (confirm == "n")
    {
        Console.WriteLine("\nSale registration aborted.");
        Console.WriteLine("\nPress any key to return.");
        Console.ReadKey();
        return;
    }

    sale.Status = SaleStatus.Completed;

    try
    {
        var result = await createSaleUseCase.ExecuteAsync(sale);
        Console.ForegroundColor = ConsoleColor.Green;
        Console.WriteLine($"\nSale registered successfully!");
        Console.ResetColor();
    }
    catch (Exception ex)
    {
        Console.ForegroundColor = ConsoleColor.Red;
        Console.WriteLine($"\nError registering sale: {ex.Message}");
        Console.ResetColor();
    }

    Console.WriteLine("\nPress any key to return.");
    Console.ReadKey();
}

static async Task ShowFullSalesHistory(IFetchAllSalesUseCase useCase)
{
    Console.WriteLine("\n--- FULL SALES HISTORY ---");
    
    string headerLine = $"{"Folio",-20} | {"Date",-20} | {"Items",-7} | {"Total",15} | {"Status",-10}";
    Console.WriteLine(headerLine);
    Console.WriteLine(new string('-', headerLine.Length));

    bool found = false;
    await foreach (var sale in useCase.ExecuteAsync())
    {
        found = true;
        Console.WriteLine($"{sale.Folio,-20} | {sale.SaleDate,-20:yyyy-MM-dd HH:mm} | {sale.TotalItems,-7} | {sale.TotalSale,15:C} | {sale.Status,-10}");
    }
    
    if (!found)
    {
        Console.WriteLine("No sales found in history.");
    }

    Console.WriteLine("\nPress any key to return.");
    Console.ReadKey();
}

