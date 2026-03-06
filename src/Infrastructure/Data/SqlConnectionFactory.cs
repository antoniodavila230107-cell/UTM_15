using System.Data;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Options;

namespace UTMsql.Infrastructure.Data;

/// <summary>
/// Opciones de configuración validadas mediante C# 14 'field'.
/// </summary>
public class DatabaseOptions
{
    public const string SectionName = "ConnectionStrings";

    /// <summary>
    /// Cadena de conexión con validación de seguridad en tiempo de asignación.
    /// </summary>
    public string DefaultConnection
    {
        get => field;
        init
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new ArgumentException("La cadena de conexión es obligatoria.");
            
            if (!value.Contains("pwd=") && !value.Contains("Password="))
                throw new InvalidOperationException("Seguridad crítica: La cadena de conexión debe contener credenciales (gestionadas vía Secrets).");
            
            field = value;
        }
    } = string.Empty;
}

/// <summary>
/// Factoría para la creación de conexiones SQL Server con ciclo de vida controlado.
/// </summary>
public class SqlConnectionFactory(IOptions<DatabaseOptions> options) : IDbConnectionFactory
{
    private readonly string _connectionString = options.Value.DefaultConnection;

    /// <summary>
    /// Crea una nueva conexión. El llamador es responsable de su disposición (using).
    /// </summary>
    public IDbConnection CreateConnection() => new SqlConnection(_connectionString);
}
