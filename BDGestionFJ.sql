/*
    Base de datos de Ferretería Juanito (SQL Server)
    Brandon Chajón, 4 de mayo de 2025
    Diciembre de 2026: claves con hash, correo único, reglas CHECK y productos de ejemplo.
*/
CREATE DATABASE BDGestionFJ;
GO

USE BDGestionFJ;
GO

CREATE TABLE Rol (
    Id INT IDENTITY(1,1) CONSTRAINT PK_Rol PRIMARY KEY,
    Nombre VARCHAR(50) NOT NULL CONSTRAINT UQ_Rol_Nombre UNIQUE
);
GO

CREATE TABLE Usuario (
    Id INT IDENTITY(1,1) CONSTRAINT PK_Usuario PRIMARY KEY,
    Correo VARCHAR(150) NOT NULL CONSTRAINT UQ_Usuario_Correo UNIQUE,
    Nombre VARCHAR(150) NOT NULL,
    Apellido VARCHAR(150) NOT NULL,
    Clave VARCHAR(100) NOT NULL, -- hash de la clave, nunca la clave
    IdRol INT NOT NULL CONSTRAINT FK_Usuario_Rol REFERENCES Rol (Id)
);
GO

CREATE TABLE Producto (
    Id INT IDENTITY(1,1) CONSTRAINT PK_Producto PRIMARY KEY,
    Nombre VARCHAR(100) NOT NULL,
    Descripcion VARCHAR(250) NOT NULL,
    Precio DECIMAL(10,2) NOT NULL CONSTRAINT CK_Producto_Precio CHECK (Precio > 0),
    Stock INT NOT NULL CONSTRAINT CK_Producto_Stock CHECK (Stock >= 0)
);
GO

-- Las compras se conservan: no se puede borrar un usuario ni un producto que ya tenga alguna.
CREATE TABLE Compra (
    Id INT IDENTITY(1,1) CONSTRAINT PK_Compra PRIMARY KEY,
    NumProductos INT NOT NULL,
    TipoPago VARCHAR(100) NOT NULL,
    Total DECIMAL(10,2) NOT NULL,
    IdUsuario INT NOT NULL CONSTRAINT FK_Compra_Usuario REFERENCES Usuario (Id)
);
GO

CREATE TABLE CompraDetalle (
    Id INT IDENTITY(1,1) CONSTRAINT PK_CompraDetalle PRIMARY KEY,
    IdCompra INT NOT NULL CONSTRAINT FK_CompraDetalle_Compra REFERENCES Compra (Id) ON DELETE CASCADE,
    IdProducto INT NOT NULL CONSTRAINT FK_CompraDetalle_Producto REFERENCES Producto (Id),
    Cantidad INT NOT NULL CONSTRAINT CK_CompraDetalle_Cantidad CHECK (Cantidad > 0),
    SubTotal DECIMAL(10,2) NOT NULL
);
GO

CREATE INDEX IX_Compra_IdUsuario ON Compra (IdUsuario);
CREATE INDEX IX_CompraDetalle_IdCompra ON CompraDetalle (IdCompra);
CREATE INDEX IX_CompraDetalle_IdProducto ON CompraDetalle (IdProducto);
GO

-- La aplicación usa estos números: 1 = Administrador, 2 = Cliente.
INSERT INTO Rol (Nombre) VALUES ('Administrador');
INSERT INTO Rol (Nombre) VALUES ('Cliente');
GO

-- Primer usuario: admin@gt con la clave Ferreteria2026. Cámbiala al entrar, en Usuarios > Editar.
INSERT INTO Usuario (Correo, Nombre, Apellido, Clave, IdRol)
VALUES ('admin@gt', 'Admin', 'Sistema', 'ABps3ztkNdjQB2yMZkrOhrPvrmU/zW4KZCujRcrYIZSy+1oeekTuzykf/LfWE4QZbg==', 1);
GO

-- Productos de ejemplo
INSERT INTO Producto (Nombre, Descripcion, Precio, Stock)
VALUES
    ('Martillo de uña 16 oz', 'Mango de fibra de vidrio', 85.00, 24),
    ('Taladro percutor 1/2"', '750 W, con maletín y 13 brocas', 649.90, 6),
    ('Cinta métrica 5 m', 'Con freno y gancho magnético', 42.50, 60),
    ('Juego de destornilladores', '8 piezas, punta plana y Phillips', 119.00, 15),
    ('Cemento gris 42.5 kg', 'Uso general', 87.75, 0),
    ('Clavo de 2 pulgadas', 'Por libra', 7.50, 300);
GO
