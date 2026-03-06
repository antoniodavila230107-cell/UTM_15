-- =================================================================================
-- Arquitecto: Gemini @ Google
-- Fecha de Creación: 2024-05-23
-- Descripción: Script para la creación de la estructura inicial de tablas
--              para el sistema de mercado UTM.
-- DB Engine: Microsoft SQL Server 2022
-- =================================================================================

-- == Best Practices: Configuraciones Iniciales de la Sesión ==
SET NOCOUNT ON;
SET XACT_ABORT ON;
GO

-- == Contexto de Base de Datos ==
-- Asegura que todas las operaciones se ejecuten en la base de datos correcta.
USE [UTM_DeveloperDC];
GO

-- =================================================================================
-- Creación de Esquemas (si no existen)
-- Un esquema 'Market' para organizar los objetos de la base de datos.
-- =================================================================================
IF NOT EXISTS (SELECT * FROM sys.schemas WHERE name = 'Market')
BEGIN
    EXEC('CREATE SCHEMA Market');
END
GO

-- =================================================================================
-- Tabla: Market.Producto
-- Almacena la información de los productos disponibles para la venta.
-- =================================================================================
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[Market].[Producto]') AND type in (N'U'))
BEGIN
    CREATE TABLE [Market].[Producto] (
        [ProductoID] INT IDENTITY(1,1) NOT NULL,
        [Nombre] NVARCHAR(100) NOT NULL,
        [SKU] VARCHAR(20) NOT NULL,
        [Marca] NVARCHAR(50) NULL,
        [Precio] DECIMAL(19,4) NOT NULL,
        [Stock] INT NOT NULL,

        -- Clave Primaria
        CONSTRAINT PK_Producto PRIMARY KEY CLUSTERED ([ProductoID] ASC),

        -- Identificador Único de Negocio
        CONSTRAINT UQ_Producto_SKU UNIQUE NONCLUSTERED ([SKU] ASC),

        -- Reglas de Negocio (Precios y Stock no negativos)
        CONSTRAINT CK_Producto_Precio CHECK ([Precio] >= 0),
        CONSTRAINT CK_Producto_Stock CHECK ([Stock] >= 0)
    );
END
GO

-- =================================================================================
-- Tabla: Market.Venta
-- Registra las transacciones de venta realizadas.
-- =================================================================================
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[Market].[Venta]') AND type in (N'U'))
BEGIN
    CREATE TABLE [Market].[Venta] (
        [VentaID] INT IDENTITY(1,1) NOT NULL,
        [Folio] VARCHAR(20) NOT NULL,
        [FechaVenta] DATETIME NOT NULL DEFAULT GETDATE(),
        [TotalArticulos] INT NOT NULL,
        [TotalVenta] DECIMAL(19,4) NOT NULL,
        [Estatus] TINYINT NOT NULL,

        -- Clave Primaria
        CONSTRAINT PK_Venta PRIMARY KEY CLUSTERED ([VentaID] ASC),

        -- Identificador Único de Transacción
        CONSTRAINT UQ_Venta_Folio UNIQUE NONCLUSTERED ([Folio] ASC),

        -- Regla de Negocio para el Estatus de la Venta
        -- 1: Pendiente (La venta ha sido registrada pero no procesada)
        -- 2: Completada (La venta ha sido finalizada y pagada)
        -- 3: Cancelada (La venta ha sido anulada)
        CONSTRAINT CK_Venta_Estatus CHECK ([Estatus] IN (1, 2, 3))
    );
END
GO

-- =================================================================================
-- Tabla: Market.DetalleVenta
-- Almacena los productos específicos incluidos en cada venta (líneas de venta).
-- =================================================================================
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[Market].[DetalleVenta]') AND type in (N'U'))
BEGIN
    CREATE TABLE [Market].[DetalleVenta] (
        [DetalleID] INT IDENTITY(1,1) NOT NULL,
        [VentaID] INT NOT NULL,
        [ProductoID] INT NOT NULL,
        [PrecioUnitario] DECIMAL(19,4) NOT NULL,
        [Cantidad] INT NOT NULL,
        [TotalDetalle] DECIMAL(19,4) NOT NULL,

        -- Clave Primaria
        CONSTRAINT PK_DetalleVenta PRIMARY KEY CLUSTERED ([DetalleID] ASC),

        -- Relación con la tabla de Ventas (1 Venta -> N Detalles)
        CONSTRAINT FK_DetalleVenta_Venta FOREIGN KEY ([VentaID])
            REFERENCES [Market].[Venta] ([VentaID])
            ON DELETE NO ACTION
            ON UPDATE NO ACTION,

        -- Relación con la tabla de Productos (1 Producto -> N Detalles)
        CONSTRAINT FK_DetalleVenta_Producto FOREIGN KEY ([ProductoID])
            REFERENCES [Market].[Producto] ([ProductoID])
            ON DELETE NO ACTION
            ON UPDATE NO ACTION,

        -- Reglas de Negocio (Cantidades y Precios no negativos)
        CONSTRAINT CK_DetalleVenta_PrecioUnitario CHECK ([PrecioUnitario] >= 0),
        CONSTRAINT CK_DetalleVenta_Cantidad CHECK ([Cantidad] > 0)
    );
END
GO

PRINT 'Script de creación de estructura finalizado correctamente.';
PRINT 'Se han implementado las tablas: Producto, Venta y DetalleVenta.';
PRINT 'Se aplicaron restricciones de integridad, unicidad y reglas de negocio.';
GO
