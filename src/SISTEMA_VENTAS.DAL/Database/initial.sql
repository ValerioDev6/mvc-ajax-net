-- =============================================
-- BASE DE DATOS: Sistema de Ventas DBVENTA
-- SQL Server - Versión Mejorada
-- =============================================

CREATE DATABASE DBVENTA
GO

USE DBVENTA
GO

-- =============================================
-- TABLA: Rol
-- =============================================
CREATE TABLE Rol(
    idRol INT PRIMARY KEY IDENTITY(1,1),
    descripcion VARCHAR(50) NOT NULL,
    esActivo BIT NOT NULL DEFAULT 1,
    fechaRegistro DATETIME NOT NULL DEFAULT GETDATE()
)
GO

-- =============================================
-- TABLA: Menu (Jerárquico)
-- =============================================
CREATE TABLE Menu(
    idMenu INT PRIMARY KEY IDENTITY(1,1),
    descripcion VARCHAR(50) NOT NULL,
    idMenuPadre INT NULL,
    icono VARCHAR(50) NULL,
    controlador VARCHAR(50) NULL,
    paginaAccion VARCHAR(50) NULL,
    esActivo BIT NOT NULL DEFAULT 1,
    fechaRegistro DATETIME NOT NULL DEFAULT GETDATE(),

    CONSTRAINT FK_Menu_MenuPadre FOREIGN KEY (idMenuPadre)
        REFERENCES Menu(idMenu)
)
GO

-- =============================================
-- TABLA: RolMenu (Permisos)
-- =============================================
CREATE TABLE RolMenu(
    idRolMenu INT PRIMARY KEY IDENTITY(1,1),
    idRol INT NOT NULL,
    idMenu INT NOT NULL,
    esActivo BIT NOT NULL DEFAULT 1,
    fechaRegistro DATETIME NOT NULL DEFAULT GETDATE(),

    CONSTRAINT FK_RolMenu_Rol FOREIGN KEY (idRol)
        REFERENCES Rol(idRol) ON DELETE CASCADE,
    CONSTRAINT FK_RolMenu_Menu FOREIGN KEY (idMenu)
        REFERENCES Menu(idMenu) ON DELETE CASCADE
)
GO

-- =============================================
-- TABLA: Usuario
-- =============================================
CREATE TABLE Usuario(
    idUsuario INT PRIMARY KEY IDENTITY(1,1),
    nombre VARCHAR(100) NOT NULL,
    correo VARCHAR(100) NOT NULL UNIQUE,
    telefono VARCHAR(20) NULL,
    idRol INT NOT NULL,
    urlFoto VARCHAR(500) NULL,
    nombreFoto VARCHAR(100) NULL,
    clave VARCHAR(255) NOT NULL,
    esActivo BIT NOT NULL DEFAULT 1,
    fechaRegistro DATETIME NOT NULL DEFAULT GETDATE(),

    CONSTRAINT FK_Usuario_Rol FOREIGN KEY (idRol)
        REFERENCES Rol(idRol) ON DELETE CASCADE
)
GO

-- =============================================
-- TABLA: Categoria
-- =============================================
CREATE TABLE Categoria(
    idCategoria INT PRIMARY KEY IDENTITY(1,1),
    descripcion VARCHAR(100) NOT NULL,
    esActivo BIT NOT NULL DEFAULT 1,
    fechaRegistro DATETIME NOT NULL DEFAULT GETDATE()
)
GO

-- =============================================
-- TABLA: Producto
-- =============================================
CREATE TABLE Producto(
    idProducto INT PRIMARY KEY IDENTITY(1,1),
    codigoBarra VARCHAR(50) NULL,
    marca VARCHAR(50) NULL,
    descripcion VARCHAR(200) NOT NULL,
    idCategoria INT NOT NULL,
    stock INT NOT NULL DEFAULT 0,
    urlImagen VARCHAR(500) NULL,
    nombreImagen VARCHAR(100) NULL,
    precio DECIMAL(10,2) NOT NULL DEFAULT 0,
    esActivo BIT NOT NULL DEFAULT 1,
    fechaRegistro DATETIME NOT NULL DEFAULT GETDATE(),

    CONSTRAINT FK_Producto_Categoria FOREIGN KEY (idCategoria)
        REFERENCES Categoria(idCategoria) ON DELETE CASCADE
)
GO

-- =============================================
-- TABLA: TipoDocumentoVenta
-- =============================================
CREATE TABLE TipoDocumentoVenta(
    idTipoDocumentoVenta INT PRIMARY KEY IDENTITY(1,1),
    descripcion VARCHAR(50) NOT NULL,
    esActivo BIT NOT NULL DEFAULT 1,
    fechaRegistro DATETIME NOT NULL DEFAULT GETDATE()
)
GO

-- =============================================
-- TABLA: NumeroCorrelativo (Numeración)
-- =============================================
CREATE TABLE NumeroCorrelativo(
    idNumeroCorrelativo INT PRIMARY KEY IDENTITY(1,1),
    ultimoNumero INT NOT NULL DEFAULT 0,
    cantidadDigitos INT NOT NULL DEFAULT 6,
    gestion VARCHAR(100) NOT NULL,
    fechaActualizacion DATETIME NOT NULL DEFAULT GETDATE()
)
GO

-- =============================================
-- TABLA: Negocio (Configuración empresa)
-- =============================================
CREATE TABLE Negocio(
    idNegocio INT PRIMARY KEY DEFAULT 1,
    urlLogo VARCHAR(500) NULL,
    nombreLogo VARCHAR(100) NULL,
    numeroDocumento VARCHAR(50) NOT NULL,
    nombre VARCHAR(100) NOT NULL,
    correo VARCHAR(100) NULL,
    direccion VARCHAR(200) NULL,
    telefono VARCHAR(20) NULL,
    porcentajeImpuesto DECIMAL(5,2) NOT NULL DEFAULT 18.00,
    simboloMoneda VARCHAR(5) NOT NULL DEFAULT 'S/',
    fechaRegistro DATETIME NOT NULL DEFAULT GETDATE()
)
GO

-- =============================================
-- TABLA: Venta
-- =============================================
CREATE TABLE Venta(
    idVenta INT PRIMARY KEY IDENTITY(1,1),
    numeroVenta VARCHAR(10) NOT NULL UNIQUE,
    idTipoDocumentoVenta INT NOT NULL,
    idUsuario INT NOT NULL,
    documentoCliente VARCHAR(20) NOT NULL,
    nombreCliente VARCHAR(100) NOT NULL,
    subTotal DECIMAL(10,2) NOT NULL DEFAULT 0,
    impuestoTotal DECIMAL(10,2) NOT NULL DEFAULT 0,
    total DECIMAL(10,2) NOT NULL DEFAULT 0,
    fechaRegistro DATETIME NOT NULL DEFAULT GETDATE(),

    CONSTRAINT FK_Venta_TipoDocumento FOREIGN KEY (idTipoDocumentoVenta)
        REFERENCES TipoDocumentoVenta(idTipoDocumentoVenta),
    CONSTRAINT FK_Venta_Usuario FOREIGN KEY (idUsuario)
        REFERENCES Usuario(idUsuario)
)
GO

-- =============================================
-- TABLA: DetalleVenta
-- =============================================
CREATE TABLE DetalleVenta(
    idDetalleVenta INT PRIMARY KEY IDENTITY(1,1),
    idVenta INT NOT NULL,
    idProducto INT NOT NULL,
    marcaProducto VARCHAR(100) NULL,
    descripcionProducto VARCHAR(200) NOT NULL,
    categoriaProducto VARCHAR(100) NULL,
    cantidad INT NOT NULL DEFAULT 1,
    precio DECIMAL(10,2) NOT NULL DEFAULT 0,
    total DECIMAL(10,2) NOT NULL DEFAULT 0,

    CONSTRAINT FK_DetalleVenta_Venta FOREIGN KEY (idVenta)
        REFERENCES Venta(idVenta) ON DELETE CASCADE,
    CONSTRAINT FK_DetalleVenta_Producto FOREIGN KEY (idProducto)
        REFERENCES Producto(idProducto)
)
GO

-- =============================================
-- TABLA: Configuracion (Parámetros sistema)
-- =============================================
CREATE TABLE Configuracion(
    idConfiguracion INT PRIMARY KEY IDENTITY(1,1),
    recurso VARCHAR(50) NOT NULL,
    propiedad VARCHAR(50) NOT NULL,
    valor VARCHAR(200) NULL,
    fechaRegistro DATETIME NOT NULL DEFAULT GETDATE()
)
GO

-- =============================================
-- ÍNDICES PARA MEJOR RENDIMIENTO
-- =============================================
CREATE INDEX IX_Usuario_Correo ON Usuario(correo)
CREATE INDEX IX_Producto_CodigoBarra ON Producto(codigoBarra)
CREATE INDEX IX_Venta_NumeroVenta ON Venta(numeroVenta)
CREATE INDEX IX_Venta_Fecha ON Venta(fechaRegistro)
GO

