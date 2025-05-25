/*
Programador:
	Brandon Alexander Chajón España
    Carné: 5190-24-13944
Fecha de Creacion: 04-05-2025
Modificaciones: 
	10-05-2025 Finalizacion de Procedimientos almacenados
    15-05-2025 Creacion de Triggers
*/
CREATE DATABASE BDGestionFJ;
GO

USE BDGestionFJ;
GO

ALTER DATABASE BDGestionFJ SET MULTI_USER;
GO

-- Tabla Rol
CREATE TABLE Rol (
    Id INT PRIMARY KEY IDENTITY(1,1),
    Nombre VARCHAR(50) NOT NULL
);
GO

-- Tabla Usuario
CREATE TABLE Usuario (
    Id INT PRIMARY KEY IDENTITY(1,1),
	Correo VARCHAR (30) NOT NULL,
    Nombre VARCHAR(150) NOT NULL,
    Apellido VARCHAR(150) NOT NULL,
    Clave VARCHAR(8) NOT NULL,
    IdRol INT,
    FOREIGN KEY (IdRol) REFERENCES Rol(Id)
);
GO

-- Tabla Producto
CREATE TABLE Producto (
    Id INT PRIMARY KEY IDENTITY(1,1),
    Nombre VARCHAR(100) NOT NULL,
    Descripcion VARCHAR(250) NOT NULL,
    Precio DECIMAL(10,2) NOT NULL,
    Stock INT NOT NULL
);
GO

-- Tabla Compra
CREATE TABLE Compra (
    Id INT PRIMARY KEY IDENTITY(1,1),
    NumProductos INT NOT NULL,
    TipoPago VARCHAR(100) NOT NULL,
    Total DECIMAL(10,2) NOT NULL,
    IdUsuario INT NOT NULL,
    CONSTRAINT FK_Compra_Usuario FOREIGN KEY (IdUsuario) REFERENCES Usuario(Id) ON DELETE CASCADE
);
GO 

-- Tabla CompraDetalle
CREATE TABLE CompraDetalle (
    Id INT PRIMARY KEY IDENTITY(1,1),
    IdCompra INT,
    IdProducto INT,
    Cantidad INT NOT NULL,
    SubTotal DECIMAL(10,2) NOT NULL,
    CONSTRAINT FK_CompraDetalle_Compra FOREIGN KEY (IdCompra) REFERENCES Compra(Id) ON DELETE CASCADE,
    CONSTRAINT FK_CompraDetalle_Producto FOREIGN KEY (IdProducto) REFERENCES Producto(Id)
);
GO

-- Insertar rol Administrador si no existe
IF NOT EXISTS (SELECT 1 FROM Rol WHERE Nombre = 'Administrador')
BEGIN
    INSERT INTO Rol (Nombre) VALUES ('Administrador');
END;

IF NOT EXISTS (SELECT 1 FROM Rol WHERE Nombre = 'Cliente')
BEGIN
    INSERT INTO Rol (Nombre) VALUES ('Cliente');
END;
GO


-- Insertar usuario administrador si no existe
DECLARE @IdRolAdmin INT;
SELECT @IdRolAdmin = Id FROM Rol WHERE Nombre = 'Administrador';

IF NOT EXISTS (SELECT 1 FROM Usuario WHERE IdRol = @IdRolAdmin)
BEGIN
    INSERT INTO Usuario (Correo,nombre,apellido,clave, IdRol)
    VALUES ('admin@gt', 'Admin', 'Sistema', '1234', @IdRolAdmin);
END;
GO


select * from Compra where IdUsuario= 2;
select * from producto;
select * from Usuario;
drop table rol;
	USE prueba
	ALTER DATABASE BDGestionFJ SET SINGLE_USER WITH ROLLBACK IMMEDIATE;
	drop database BDGestionFJ;