USE UTM_DeveloperDC;
GO

IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'Customer' AND schema_id = SCHEMA_ID('dbo'))
BEGIN
    CREATE TABLE dbo.Customer (
        CustomerId INT IDENTITY(1,1) PRIMARY KEY,
        FullName NVARCHAR(100) NOT NULL,
        Email NVARCHAR(150) NOT NULL UNIQUE,
        IsActive BIT NOT NULL DEFAULT 1
    );

    INSERT INTO dbo.Customer (FullName, Email, IsActive)
    VALUES 
    ('Juan Perez', 'juan.perez@example.com', 1),
    ('Maria Garcia', 'maria.garcia@example.com', 1),
    ('Carlos Lopez', 'carlos.lopez@example.com', 1),
    ('Ana Martinez', 'ana.martinez@example.com', 1),
    ('Luis Rodriguez', 'luis.rodriguez@example.com', 0);
END
GO
