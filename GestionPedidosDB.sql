-- Gestion de pedidos de restaurante | SQL Server
-- Instalacion inicial para SQL Server.
-- Actualiza el esquema si ya existe y conserva los datos registrados.

USE master;
GO

IF DB_ID(N'GestionPedidosTFDB') IS NULL
    EXEC(N'CREATE DATABASE GestionPedidosTFDB;');
GO

USE GestionPedidosTFDB;
GO

IF DB_NAME() <> N'GestionPedidosTFDB'
    THROW 50000, N'No se pudo seleccionar la base GestionPedidosTFDB.', 1;

IF EXISTS (
    SELECT 1
    FROM sys.tables
    WHERE schema_id = SCHEMA_ID(N'dbo')
        AND name IN (N'Cliente', N'Mesa', N'Producto', N'Plato', N'Bebida',
                     N'Pedido', N'DetallePedido', N'Cobro')
)
BEGIN
    IF OBJECT_ID(N'dbo.Pedido', N'U') IS NULL OR OBJECT_ID(N'dbo.Cobro', N'U') IS NULL
        THROW 50001, N'La base existente no contiene el esquema completo de pedidos y cobros.', 1;

    SET XACT_ABORT ON;
    BEGIN TRY
        BEGIN TRANSACTION;

        IF OBJECT_ID(N'dbo.CK_Pedido_EstadoPedido', N'C') IS NOT NULL
            ALTER TABLE dbo.Pedido DROP CONSTRAINT CK_Pedido_EstadoPedido;

        DECLARE @NombrePredeterminado sysname;
        SELECT @NombrePredeterminado = dc.name
        FROM sys.default_constraints dc
        JOIN sys.columns c ON c.object_id = dc.parent_object_id
            AND c.column_id = dc.parent_column_id
        WHERE dc.parent_object_id = OBJECT_ID(N'dbo.Pedido')
            AND c.name = N'EstadoPedido';

        IF @NombrePredeterminado IS NOT NULL
        BEGIN
            DECLARE @EliminarPredeterminado nvarchar(max) =
                N'ALTER TABLE dbo.Pedido DROP CONSTRAINT ' + QUOTENAME(@NombrePredeterminado);
            EXEC sys.sp_executesql @EliminarPredeterminado;
        END;

        UPDATE dbo.Pedido
        SET EstadoPedido = 'En preparacion'
        WHERE EstadoPedido COLLATE Latin1_General_100_BIN2 =
            N'En preparaci' + NCHAR(243) + N'n';

        ALTER TABLE dbo.Pedido ADD CONSTRAINT DF_Pedido_EstadoPedido
            DEFAULT 'En preparacion' FOR EstadoPedido;
        ALTER TABLE dbo.Pedido WITH CHECK ADD CONSTRAINT CK_Pedido_EstadoPedido
            CHECK (EstadoPedido IN ('En preparacion', 'Listo', 'Entregado', 'Cancelado'));

        IF OBJECT_ID(N'dbo.CK_Cobro_Metodo', N'C') IS NOT NULL
            ALTER TABLE dbo.Cobro DROP CONSTRAINT CK_Cobro_Metodo;

        -- Los cobros historicos conservan su metodo original.
        IF EXISTS (SELECT 1 FROM dbo.Cobro WHERE MetodoPago NOT IN ('Efectivo', 'Yape', 'Plin'))
        BEGIN
            ALTER TABLE dbo.Cobro WITH NOCHECK ADD CONSTRAINT CK_Cobro_Metodo
                CHECK (MetodoPago IN ('Efectivo', 'Yape', 'Plin'));
        END
        ELSE
        BEGIN
            ALTER TABLE dbo.Cobro WITH CHECK ADD CONSTRAINT CK_Cobro_Metodo
                CHECK (MetodoPago IN ('Efectivo', 'Yape', 'Plin'));
        END;

        COMMIT TRANSACTION;
        PRINT N'Base actualizada. Se conservaron los registros existentes.';
    END TRY
    BEGIN CATCH
        IF XACT_STATE() <> 0
            ROLLBACK TRANSACTION;
        THROW;
    END CATCH;
    RETURN;
END;

SET XACT_ABORT ON;
BEGIN TRY
    BEGIN TRANSACTION;

-- 1. Tablas
-- La aplicacion escribe pedidos, detalles, mesa y cobros mediante servicios transaccionales.
-- Las restricciones de cada tabla se complementan con las reglas que abarcan varias tablas.

CREATE TABLE dbo.Cliente (
    Dni CHAR(8) NOT NULL,
    Nombre NVARCHAR(100) NOT NULL,
    Telefono VARCHAR(20) NULL,
    Correo NVARCHAR(120) NULL,

    CreatedBy NVARCHAR(100) NOT NULL,
    CreatedAt DATETIME2(0) NOT NULL DEFAULT GETDATE(),
    ModifiedBy NVARCHAR(100) NULL,
    ModifiedAt DATETIME2(0) NULL,

    CONSTRAINT CK_Cliente_Auditoria
        CHECK (LEN(CreatedBy) > 0 AND
            ((ModifiedBy IS NULL AND ModifiedAt IS NULL)
            OR (ModifiedBy IS NOT NULL AND LEN(ModifiedBy) > 0 AND ModifiedAt IS NOT NULL))),
    CONSTRAINT PK_Cliente PRIMARY KEY (Dni),
    CONSTRAINT CK_Cliente_Dni
        CHECK (LEN(Dni) = 8 AND Dni COLLATE Latin1_General_100_BIN2 NOT LIKE '%[^0-9]%'),
    CONSTRAINT CK_Cliente_Nombre
        CHECK (LEN(Nombre) > 0)
);

CREATE TABLE dbo.Mesa (
    IdMesa INT IDENTITY(1,1) NOT NULL,
    Numero INT NOT NULL,
    Capacidad SMALLINT NOT NULL,
    Estado VARCHAR(12) NOT NULL,

    CreatedBy NVARCHAR(100) NOT NULL,
    CreatedAt DATETIME2(0) NOT NULL DEFAULT GETDATE(),
    ModifiedBy NVARCHAR(100) NULL,
    ModifiedAt DATETIME2(0) NULL,

    CONSTRAINT CK_Mesa_Auditoria
        CHECK (LEN(CreatedBy) > 0 AND
            ((ModifiedBy IS NULL AND ModifiedAt IS NULL)
            OR (ModifiedBy IS NOT NULL AND LEN(ModifiedBy) > 0 AND ModifiedAt IS NOT NULL))),
    CONSTRAINT PK_Mesa PRIMARY KEY (IdMesa),
    CONSTRAINT UQ_Mesa_Numero UNIQUE (Numero),
    CONSTRAINT CK_Mesa_Numero CHECK (Numero > 0),
    CONSTRAINT CK_Mesa_Capacidad CHECK (Capacidad > 0),
    CONSTRAINT CK_Mesa_Estado
        CHECK (Estado IN ('Disponible', 'Ocupada'))
);

CREATE TABLE dbo.Producto (
    IdProducto INT IDENTITY(1,1) NOT NULL,
    Nombre NVARCHAR(100) NOT NULL,
    Categoria NVARCHAR(50) NOT NULL,
    TipoProducto CHAR(1) NOT NULL,
    Precio DECIMAL(10,2) NOT NULL,
    Disponible BIT NOT NULL,
    Activo BIT NOT NULL,

    CreatedBy NVARCHAR(100) NOT NULL,
    CreatedAt DATETIME2(0) NOT NULL DEFAULT GETDATE(),
    ModifiedBy NVARCHAR(100) NULL,
    ModifiedAt DATETIME2(0) NULL,

    CONSTRAINT CK_Producto_Auditoria
        CHECK (LEN(CreatedBy) > 0 AND
            ((ModifiedBy IS NULL AND ModifiedAt IS NULL)
            OR (ModifiedBy IS NOT NULL AND LEN(ModifiedBy) > 0 AND ModifiedAt IS NOT NULL))),
    CONSTRAINT PK_Producto PRIMARY KEY (IdProducto),
    CONSTRAINT CK_Producto_Nombre
        CHECK (LEN(Nombre) > 0),
    CONSTRAINT CK_Producto_Categoria
        CHECK (LEN(Categoria) > 0),
    CONSTRAINT CK_Producto_Tipo
        CHECK (TipoProducto IN ('P', 'B')),
    CONSTRAINT CK_Producto_Precio CHECK (Precio >= 0)
);

CREATE TABLE dbo.Plato (
    IdProducto INT NOT NULL,
    TipoPlato NVARCHAR(50) NOT NULL,
    PreparacionMin SMALLINT NOT NULL,

    CreatedBy NVARCHAR(100) NOT NULL,
    CreatedAt DATETIME2(0) NOT NULL DEFAULT GETDATE(),
    ModifiedBy NVARCHAR(100) NULL,
    ModifiedAt DATETIME2(0) NULL,

    CONSTRAINT CK_Plato_Auditoria
        CHECK (LEN(CreatedBy) > 0 AND
            ((ModifiedBy IS NULL AND ModifiedAt IS NULL)
            OR (ModifiedBy IS NOT NULL AND LEN(ModifiedBy) > 0 AND ModifiedAt IS NOT NULL))),
    CONSTRAINT PK_Plato PRIMARY KEY (IdProducto),
    CONSTRAINT FK_Plato_Producto
        FOREIGN KEY (IdProducto) REFERENCES dbo.Producto(IdProducto),
    CONSTRAINT CK_Plato_Tipo
        CHECK (LEN(TipoPlato) > 0),
    CONSTRAINT CK_Plato_Preparacion CHECK (PreparacionMin > 0)
);

CREATE TABLE dbo.Bebida (
    IdProducto INT NOT NULL,
    TipoBebida NVARCHAR(50) NOT NULL,
    Presentacion NVARCHAR(40) NOT NULL,

    CreatedBy NVARCHAR(100) NOT NULL,
    CreatedAt DATETIME2(0) NOT NULL DEFAULT GETDATE(),
    ModifiedBy NVARCHAR(100) NULL,
    ModifiedAt DATETIME2(0) NULL,

    CONSTRAINT CK_Bebida_Auditoria
        CHECK (LEN(CreatedBy) > 0 AND
            ((ModifiedBy IS NULL AND ModifiedAt IS NULL)
            OR (ModifiedBy IS NOT NULL AND LEN(ModifiedBy) > 0 AND ModifiedAt IS NOT NULL))),
    CONSTRAINT PK_Bebida PRIMARY KEY (IdProducto),
    CONSTRAINT FK_Bebida_Producto
        FOREIGN KEY (IdProducto) REFERENCES dbo.Producto(IdProducto),
    CONSTRAINT CK_Bebida_Tipo
        CHECK (LEN(TipoBebida) > 0),
    CONSTRAINT CK_Bebida_Presentacion
        CHECK (LEN(Presentacion) > 0)
);

CREATE TABLE dbo.Pedido (
    IdPedido INT IDENTITY(1,1) NOT NULL,
    IdMesa INT NOT NULL,
    DniCliente CHAR(8) NULL,
    Fecha DATETIME2(0) NOT NULL DEFAULT GETDATE(),
    FechaEntrega DATETIME2(0) NULL,

    EstadoPedido VARCHAR(15) NOT NULL DEFAULT N'En preparacion',
    EstadoPago VARCHAR(12) NOT NULL DEFAULT 'Pendiente',

    Subtotal DECIMAL(12,2) NOT NULL DEFAULT 0,
    TasaImpuesto DECIMAL(5,4) NOT NULL,
    Impuesto DECIMAL(12,2) NOT NULL DEFAULT 0,
    Descuento DECIMAL(12,2) NOT NULL DEFAULT 0,
    Total DECIMAL(12,2) NOT NULL DEFAULT 0,


    CreatedBy NVARCHAR(100) NOT NULL,
    CreatedAt DATETIME2(0) NOT NULL DEFAULT GETDATE(),
    ModifiedBy NVARCHAR(100) NULL,
    ModifiedAt DATETIME2(0) NULL,

    CONSTRAINT CK_Pedido_Auditoria
        CHECK (LEN(CreatedBy) > 0 AND
            ((ModifiedBy IS NULL AND ModifiedAt IS NULL)
            OR (ModifiedBy IS NOT NULL AND LEN(ModifiedBy) > 0 AND ModifiedAt IS NOT NULL))),
    CONSTRAINT PK_Pedido PRIMARY KEY (IdPedido),
    CONSTRAINT FK_Pedido_Mesa
        FOREIGN KEY (IdMesa) REFERENCES dbo.Mesa(IdMesa),
    CONSTRAINT FK_Pedido_Cliente
        FOREIGN KEY (DniCliente) REFERENCES dbo.Cliente(Dni),
    CONSTRAINT CK_Pedido_EstadoPedido
        CHECK (EstadoPedido IN (N'En preparacion', 'Listo', 'Entregado', 'Cancelado')),
    CONSTRAINT CK_Pedido_EstadoPago
        CHECK (EstadoPago IN ('Pendiente', 'Pagado', 'No aplica')),
    CONSTRAINT CK_Pedido_TasaImpuesto
        CHECK (TasaImpuesto >= 0 AND TasaImpuesto <= 1),
    CONSTRAINT CK_Pedido_Subtotal CHECK (Subtotal >= 0),
    CONSTRAINT CK_Pedido_Impuesto CHECK (Impuesto >= 0),
    CONSTRAINT CK_Pedido_Descuento
        CHECK (Descuento >= 0 AND Descuento <= Subtotal),
    CONSTRAINT CK_Pedido_Total CHECK (Total >= 0),
    -- El descuento se aplica antes de calcular el impuesto.
    CONSTRAINT CK_Pedido_Importes
        CHECK (Impuesto = ROUND((Subtotal - Descuento) * TasaImpuesto, 2)
            AND Total = Subtotal - Descuento + Impuesto),
    CONSTRAINT CK_Pedido_Entrega
        CHECK ((EstadoPedido = 'Entregado'
                AND FechaEntrega IS NOT NULL AND FechaEntrega >= Fecha)
            OR (EstadoPedido <> 'Entregado' AND FechaEntrega IS NULL)),
    CONSTRAINT CK_Pedido_Pago
        CHECK ((EstadoPedido = 'Cancelado' AND EstadoPago = 'No aplica')
            OR (EstadoPedido <> 'Cancelado' AND EstadoPago = 'Pendiente')
            OR (EstadoPedido = 'Entregado' AND EstadoPago = 'Pagado'))
);

-- Cada mesa admite un solo pedido pendiente de cierre.
CREATE UNIQUE INDEX UX_Pedido_MesaPendiente
ON dbo.Pedido (IdMesa)
WHERE EstadoPago = 'Pendiente';

CREATE TABLE dbo.Cobro (
    IdCobro INT IDENTITY(1,1) NOT NULL,
    IdPedido INT NOT NULL,
    MetodoPago VARCHAR(20) NOT NULL,
    MontoRecibido DECIMAL(12,2) NOT NULL,
    Cambio DECIMAL(12,2) NOT NULL,
    FechaPago DATETIME2(0) NOT NULL,
    CreatedBy NVARCHAR(100) NOT NULL,
    CreatedAt DATETIME2(0) NOT NULL DEFAULT GETDATE(),
    ModifiedBy NVARCHAR(100) NULL,
    ModifiedAt DATETIME2(0) NULL,

    CONSTRAINT CK_Cobro_Auditoria
        CHECK (LEN(CreatedBy) > 0 AND
            ((ModifiedBy IS NULL AND ModifiedAt IS NULL)
            OR (ModifiedBy IS NOT NULL AND LEN(ModifiedBy) > 0 AND ModifiedAt IS NOT NULL))),
    CONSTRAINT PK_Cobro PRIMARY KEY (IdCobro),
    CONSTRAINT UQ_Cobro_Pedido UNIQUE (IdPedido),
    CONSTRAINT FK_Cobro_Pedido
        FOREIGN KEY (IdPedido) REFERENCES dbo.Pedido(IdPedido),
    CONSTRAINT CK_Cobro_Metodo CHECK (MetodoPago IN ('Efectivo', 'Yape', 'Plin')),
    CONSTRAINT CK_Cobro_Importes
        CHECK (MontoRecibido >= 0 AND Cambio >= 0 AND Cambio <= MontoRecibido
            AND (MetodoPago = 'Efectivo' OR Cambio = 0))
);

CREATE TABLE dbo.DetallePedido (
    IdDetalle INT IDENTITY(1,1) NOT NULL,
    IdPedido INT NOT NULL,
    IdProducto INT NOT NULL,
    Cantidad SMALLINT NOT NULL,
    PrecioUnitario DECIMAL(10,2) NOT NULL,
    Subtotal DECIMAL(12,2) NOT NULL,
    Activo BIT NOT NULL,

    CreatedBy NVARCHAR(100) NOT NULL,
    CreatedAt DATETIME2(0) NOT NULL DEFAULT GETDATE(),
    ModifiedBy NVARCHAR(100) NULL,
    ModifiedAt DATETIME2(0) NULL,

    CONSTRAINT CK_DetallePedido_Auditoria
        CHECK (LEN(CreatedBy) > 0 AND
            ((ModifiedBy IS NULL AND ModifiedAt IS NULL)
            OR (ModifiedBy IS NOT NULL AND LEN(ModifiedBy) > 0 AND ModifiedAt IS NOT NULL))),
    CONSTRAINT PK_DetallePedido PRIMARY KEY (IdDetalle),
    CONSTRAINT FK_DetallePedido_Pedido
        FOREIGN KEY (IdPedido) REFERENCES dbo.Pedido(IdPedido),
    CONSTRAINT FK_DetallePedido_Producto
        FOREIGN KEY (IdProducto) REFERENCES dbo.Producto(IdProducto),
    CONSTRAINT CK_DetallePedido_Cantidad CHECK (Cantidad > 0),
    CONSTRAINT CK_DetallePedido_Precio CHECK (PrecioUnitario >= 0),
    CONSTRAINT CK_DetallePedido_Subtotal
        CHECK (Subtotal >= 0 AND Subtotal = Cantidad * PrecioUnitario)
);

-- Indices de consulta para las claves vinculadas y el historial por fecha.
CREATE INDEX IX_DetallePedido_Pedido ON dbo.DetallePedido (IdPedido, IdDetalle);
CREATE INDEX IX_Cobro_FechaPago ON dbo.Cobro (FechaPago);
CREATE INDEX IX_Pedido_Fecha ON dbo.Pedido (Fecha);
CREATE INDEX IX_Pedido_FechaEntrega ON dbo.Pedido (FechaEntrega);

-- 2. Datos iniciales
-- Las mesas empiezan disponibles. Los precios del catalogo son antes del impuesto.

INSERT INTO dbo.Mesa (Numero, Capacidad, Estado, CreatedBy)
VALUES
(1, 2, 'Disponible', 'Administrador'),
(2, 2, 'Disponible', 'Administrador'),
(3, 4, 'Disponible', 'Administrador'),
(4, 4, 'Disponible', 'Administrador'),
(5, 6, 'Disponible', 'Administrador'),
(6, 8, 'Disponible', 'Administrador');

INSERT INTO dbo.Producto (Nombre, Categoria, TipoProducto, Precio, Disponible, Activo, CreatedBy)
VALUES
('Lomo saltado', 'Platos de fondo', 'P', 30.00, 1, 1, 'Administrador'),
('Arroz con pollo', 'Platos de fondo', 'P', 25.00, 1, 1, 'Administrador'),
('Inca Kola', 'Gaseosas', 'B', 5.00, 1, 1, 'Administrador'),
('Ceviche', 'Entradas', 'P', 32.00, 1, 1, 'Administrador');

INSERT INTO dbo.Plato (IdProducto, TipoPlato, PreparacionMin, CreatedBy)
VALUES
(1, 'Criollo', 20, 'Administrador'),
(2, 'Criollo', 20, 'Administrador'),
(4, 'Marino', 20, 'Administrador');

INSERT INTO dbo.Bebida (IdProducto, TipoBebida, Presentacion, CreatedBy)
VALUES
(3, 'Gaseosa', 'Botella personal', 'Administrador');

    COMMIT TRANSACTION;
END TRY
BEGIN CATCH
    IF @@TRANCOUNT > 0
        ROLLBACK TRANSACTION;
    THROW;
END CATCH;

-- 3. Comprobar la carga inicial (6 mesas y 4 productos)
SELECT Numero, Capacidad, Estado
FROM dbo.Mesa
ORDER BY Numero;

SELECT IdProducto, Nombre, Categoria, TipoProducto, Precio
FROM dbo.Producto
ORDER BY IdProducto;
GO
