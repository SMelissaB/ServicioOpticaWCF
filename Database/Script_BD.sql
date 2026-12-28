-- USE master;
-- GO
-- ALTER DATABASE DB_OpticaPrecisa SET SINGLE_USER WITH ROLLBACK IMMEDIATE;
-- DROP DATABASE DB_OpticaPrecisa;
-- GO

-- Crear la base de datos y las tablas
CREATE DATABASE DB_OpticaPrecisa;
GO
USE DB_OpticaPrecisa;
GO

CREATE TABLE Cliente (
    IdCliente INT IDENTITY(1,1) PRIMARY KEY,
    Nombre VARCHAR(100) NOT NULL,
    Dni VARCHAR(8) NOT NULL,
    Telefono VARCHAR(15),
    Correo VARCHAR(100),
    Direccion VARCHAR(150),
    FechaRegistro DATETIME DEFAULT GETDATE()
);
GO
CREATE TABLE Categoria (
    IdCategoria INT IDENTITY(1,1) PRIMARY KEY,
    Nombre VARCHAR(50) NOT NULL,
    Descripcion VARCHAR(150)
);
GO
CREATE TABLE Usuario (
    IdUsuario INT IDENTITY(1,1) PRIMARY KEY,
    NombreUsuario VARCHAR(50) NOT NULL,
    Contrasena VARCHAR(100) NOT NULL,
    Correo VARCHAR(100) NOT NULL,
    Rol VARCHAR(30) CHECK (Rol IN ('Administrador', 'Vendedor')) NOT NULL,
    Estado BIT DEFAULT 1 -- 1: Activo, 0: Inactivo
);
GO
CREATE TABLE Vendedor (
    IdVendedor INT IDENTITY(1,1) PRIMARY KEY,
    IdUsuario INT UNIQUE FOREIGN KEY REFERENCES Usuario(IdUsuario),
    Nombre VARCHAR(100) NOT NULL,
    Dni VARCHAR(8) NOT NULL,
    Telefono VARCHAR(15),
    Correo VARCHAR(100),
    FechaIngreso DATE DEFAULT GETDATE(),
    Estado BIT DEFAULT 1
);
GO
CREATE TABLE Producto (
    IdProducto INT IDENTITY(1,1) PRIMARY KEY,
    IdCategoria INT FOREIGN KEY REFERENCES Categoria(IdCategoria),
    Nombre VARCHAR(100) NOT NULL,
    Descripcion VARCHAR(200),
    Precio DECIMAL(10,2) NOT NULL,
    Stock INT NOT NULL,
    Estado BIT DEFAULT 1
);
GO
CREATE TABLE Venta (
    IdVenta INT IDENTITY(1,1) PRIMARY KEY,
    Fecha DATETIME DEFAULT GETDATE(),
    IdCliente INT FOREIGN KEY REFERENCES Cliente(IdCliente),
    IdVendedor INT FOREIGN KEY REFERENCES Vendedor(IdVendedor),
    Total DECIMAL(10,2) NOT NULL
);
GO
CREATE TABLE Detalle_Venta (
    IdDetalle INT IDENTITY(1,1) PRIMARY KEY,
    IdVenta INT FOREIGN KEY REFERENCES Venta(IdVenta),
    IdProducto INT FOREIGN KEY REFERENCES Producto(IdProducto),
    Cantidad INT NOT NULL,
    Subtotal DECIMAL(10,2) NOT NULL
);
GO

-- Datos de prueba
INSERT INTO Cliente (Nombre, Dni, Telefono, Correo, Direccion) VALUES
('Juan Perez', '87654321', '987654321', 'juan@gmail.com', 'Av. Larco 123, Miraflores'),
('Maria Lopez', '12345678', '912345678', 'maria@gmail.com', 'Jr. de la Union 456, Lima');

INSERT INTO Categoria (Nombre, Descripcion) VALUES
('Monturas', 'Monturas para lentes de medida y sol'),
('Lunas', 'Lunas oftálmicas con tratamientos'),
('Accesorios', 'Estuches, líquidos limpiadores y paños');

INSERT INTO Usuario (NombreUsuario, Contrasena, Correo, Rol) VALUES
('admin', 'admin123', 'admin@sistema.com', 'Administrador'),
('atorres', 'venta2026', 'atorres@sistema.com', 'Vendedor'),
('test_vendedor', 'prueba123', 'test_vendedor@gmail.com', 'Vendedor');

INSERT INTO Vendedor (IdUsuario, Nombre, Dni, Telefono, Correo) VALUES
(2, 'Ana Torres', '78912345', '955443322', 'atorres@opticaprecisa.com'),
(3, 'Test Vendedor', '12344321', '902432423', 'test_vendedor@gmail.com');

-- Stock 100 para todos; el producto 4 queda inactivo para las pruebas
INSERT INTO Producto (IdCategoria, Nombre, Descripcion, Precio, Stock, Estado) VALUES
(1, 'Montura RayBan', 'Montura de pasta color negro', 250.00, 100, 1),
(2, 'Lunas Antirreflekt', 'Lunas con tratamiento UV', 120.00, 100, 1),
(1, 'Montura GMO', 'Montura de prueba', 120.00, 100, 1),
(2, 'Resinas UV', 'Producto inactivo de prueba', 250.00, 100, 0);

INSERT INTO Venta (IdCliente, IdVendedor, Total) VALUES (1, 1, 370.00);

INSERT INTO Detalle_Venta (IdVenta, IdProducto, Cantidad, Subtotal) VALUES
(1, 1, 1, 250.00),
(1, 2, 1, 120.00);
GO

-- Tabla de auditoría
IF OBJECT_ID('dbo.AuditoriaTransacciones','U') IS NULL
CREATE TABLE dbo.AuditoriaTransacciones (
    IdLog           INT IDENTITY(1,1) PRIMARY KEY,
    Operacion       VARCHAR(50)   NOT NULL,
    IdVenta         INT           NULL,
    IdCliente       INT           NULL,  -- sin FK: también se auditan ids inexistentes
    IdVendedor      INT           NULL,
    Detalle         NVARCHAR(MAX) NULL,
    EstadoResultado VARCHAR(20)   NOT NULL
        CHECK (EstadoResultado IN ('INTENTO','CONFIRMADA','RECHAZADA','ERROR')),
    CodigoError     VARCHAR(30)   NULL,
    Mensaje         NVARCHAR(400) NULL,
    UsuarioBD       NVARCHAR(128) NOT NULL DEFAULT SUSER_SNAME(),
    FechaRegistro   DATETIME      NOT NULL DEFAULT GETDATE()
);
GO

-- UPDATE Vendedor SET Estado = 0 WHERE IdVendedor = 2;
-- Al terminar:
-- UPDATE Vendedor SET Estado = 1 WHERE IdVendedor = 2;

-- Consultas para las pruebas (antes y después de cada caso)
SELECT IdProducto, Nombre, Precio, Stock, Estado FROM Producto;
SELECT IdVendedor, Nombre, Estado FROM Vendedor;
SELECT IdCliente, Nombre FROM Cliente;
SELECT * FROM Venta ORDER BY IdVenta DESC;
SELECT * FROM Detalle_Venta ORDER BY IdDetalle DESC;
SELECT * FROM AuditoriaTransacciones ORDER BY IdLog DESC;