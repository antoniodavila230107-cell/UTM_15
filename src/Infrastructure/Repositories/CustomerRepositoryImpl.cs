using Microsoft.Data.SqlClient;
using UTMsql.Core.Entities;
using UTMsql.Core.Repositories;

namespace UTMsql.Infrastructure.Repositories;

/// <summary>
/// Implementación de ICustomerRepository usando Microsoft.Data.SqlClient.
/// </summary>
/// <param name="connectionString">Cadena de conexión a la base de datos.</param>
public class CustomerRepositoryImpl(string connectionString) : ICustomerRepository
{
    private const string SelectByEmailQuery = """
        SELECT CustomerId, FullName, Email, IsActive 
        FROM Customer 
        WHERE Email = @Email
        """;

    private const string InsertCustomerQuery = """
        INSERT INTO Customer (FullName, Email, IsActive)
        VALUES (@FullName, @Email, @IsActive);
        SELECT SCOPE_IDENTITY();
        """;

    /// <inheritdoc />
    public async Task<int> RegisterAsync(Customer customer, CancellationToken cancellationToken = default)
    {
        using var connection = new SqlConnection(connectionString);
        using var command = new SqlCommand(InsertCustomerQuery, connection);
        command.Parameters.AddWithValue("@FullName", customer.FullName);
        command.Parameters.AddWithValue("@Email", customer.Email);
        command.Parameters.AddWithValue("@IsActive", customer.IsActive);

        await connection.OpenAsync(cancellationToken);
        var result = await command.ExecuteScalarAsync(cancellationToken);
        return Convert.ToInt32(result);
    }

    /// <inheritdoc />
    public async Task<Customer?> GetByEmailAsync(string email, CancellationToken cancellationToken = default)
    {
        using var connection = new SqlConnection(connectionString);
        using var command = new SqlCommand(SelectByEmailQuery, connection);
        command.Parameters.AddWithValue("@Email", email);

        await connection.OpenAsync(cancellationToken);
        using var reader = await command.ExecuteReaderAsync(cancellationToken);

        if (await reader.ReadAsync(cancellationToken))
        {
            // Mapeo manual columna por columna como se solicita
            int id = reader.GetInt32(reader.GetOrdinal("CustomerId"));
            string fullName = reader.GetString(reader.GetOrdinal("FullName"));
            string customerEmail = reader.GetString(reader.GetOrdinal("Email"));
            bool isActive = reader.GetBoolean(reader.GetOrdinal("IsActive"));

            return new Customer(id, fullName, customerEmail, isActive);
        }

        return null;
    }
}
