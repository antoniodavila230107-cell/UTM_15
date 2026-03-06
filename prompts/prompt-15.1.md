Actúa como Arquitecto .NET Senior experto en Clean Architecture y Native AOT.
Contexto: Trabajaremos sobre la DB UTM_DeveloperDC que ya contiene: Producto, Venta y DetalleVenta.

Reglas Técnicas Estrictas:

C# 14: Uso de Primary Constructors, la palabra clave field para backing fields, y Raw String Literals para consultas SQL.

Persistencia: Uso exclusivo de Microsoft.Data.SqlClient con mapeo manual. Prohibido usar EF Core o Dapper para garantizar compatibilidad con Native AOT.
Tipos: DECIMAL(19,4) de SQL mapea a decimal en C#.

Tarea 1: Script de Base de Datos
Genera un script SQL idempotente (usando IF NOT EXISTS) para:

Usar la DB UTM_DeveloperDC.

Crear la tabla Customer: CustomerId (INT IDENTITY PK), FullName (NVARCHAR(100)), Email (NVARCHAR(150) UNIQUE), IsActive (BIT).

Insertar 5 registros de prueba.

Tarea 2: Gestión de Clientes (Core e Infraestructura)

Crea la entidad Customer.cs. Usa la sintaxis field de C# 14 en la propiedad Email para validar que contenga un '@' y un '.' antes de asignar.

Define ICustomerRepository e impleméntalo en CustomerRepository usando un Primary Constructor para recibir la connectionString.

Implementa GetByEmailAsync usando SqlDataReader con mapeo manual columna por columna.

Tarea 3: Alertas de Inventario (Casos de Uso)

Crea el caso de uso LowStockAlertUseCase.

El método debe recibir un int threshold y retornar un IAsyncEnumerable<Producto>.

La consulta SQL debe ser: SELECT ProductoID, Nombre, SKU, Marca, Precio, Stock FROM Producto WHERE Stock <= @threshold.

El mapeo debe hacerse mientras se recorre el Reader para optimizar memoria (yield return).

Tarea 4: Consulta de Ventas (UI y Orquestación)

Crea el caso de uso IFetchSalesByFilterUseCase que reciba un registro SaleFilter (FechaInicio, FechaFin).

En el Program.cs de la consola:

Configura el Host y el contenedor de dependencias.

Implementa la lógica de captura con DateTime.TryParse.

Crucial: Resuelve el caso de uso creando manualmente un IServiceScope con using var scope = serviceProvider.CreateScope().

Muestra los resultados (Folio, FechaVenta, TotalVenta) en una tabla de consola formateada usando interpolación de cadenas de C# 14.

¿Entendido? Por favor, genera la solución completa estructurada por capas.