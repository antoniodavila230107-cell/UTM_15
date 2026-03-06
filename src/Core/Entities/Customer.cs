namespace UTMsql.Core.Entities;

/// <summary>
/// Representa un cliente en el dominio de negocio.
/// </summary>
public class Customer(int customerId, string fullName, string email, bool isActive = true)
{
    /// <summary>
    /// Identificador único del cliente.
    /// </summary>
    public int CustomerId { get; } = customerId;

    /// <summary>
    /// Nombre completo del cliente.
    /// </summary>
    public string FullName 
    { 
        get => field; 
        set
        {
            if (string.IsNullOrWhiteSpace(value) || value.Length < 3)
                throw new ArgumentException("El nombre completo debe tener al menos 3 caracteres.");
            field = value;
        } 
    } = fullName;

    /// <summary>
    /// Correo electrónico único del cliente.
    /// Validación mediante el keyword 'field' de C# 14.
    /// </summary>
    public string Email 
    { 
        get => field; 
        set
        {
            if (string.IsNullOrWhiteSpace(value) || !value.Contains('@') || !value.Contains('.'))
                throw new ArgumentException("El formato del correo electrónico es inválido.");
            field = value;
        } 
    } = email;

    /// <summary>
    /// Indica si el cliente está activo.
    /// </summary>
    public bool IsActive { get; set; } = isActive;
}
