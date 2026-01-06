-- =============================================
-- DATOS DE PRUEBA - DBVENTA
-- =============================================

USE DBVENTA
GO

-- =============================================
-- ROLES
-- =============================================
INSERT INTO Rol(descripcion, esActivo) VALUES
('Administrador', 1),
('Vendedor', 1),
('Supervisor', 1),
('Almacenero', 1)
GO

-- =============================================
-- MENÚ (Jerárquico)
-- =============================================
-- Menús Padre (idMenuPadre = NULL)
INSERT INTO Menu(descripcion, idMenuPadre, icono, controlador, paginaAccion, esActivo) VALUES
('Dashboard', NULL, 'ri-dashboard-2-line', 'Dashboard', 'Index', 1),
('Administración', NULL, 'ri-settings-3-line', NULL, NULL, 1),
('Inventario', NULL, 'ri-store-2-line', NULL, NULL, 1),
('Ventas', NULL, 'ri-shopping-cart-line', NULL, NULL, 1),
('Reportes', NULL, 'ri-file-chart-line', 'Reportes', 'ReporteVentas', 1)
GO

-- Submenús (tienen idMenuPadre)
INSERT INTO Menu(descripcion, idMenuPadre, icono, controlador, paginaAccion, esActivo) VALUES
('Usuarios', 2, 'ri-user-line', 'Usuarios', 'Index', 1),
('Negocios', 2, 'ri-building-line', 'Negocios', 'Index', 1),
('Categorías', 3, 'ri-list-check', 'Categorias', 'Index', 1),
('Productos', 3, 'ri-product-hunt-line', 'Productos', 'Index', 1),
('Nueva Venta', 4, 'ri-add-circle-line', 'Ventas', 'NuevaVenta', 1),
('Historial', 4, 'ri-history-line', 'Ventas', 'Historial', 1)
GO

-- =============================================
-- ROL-MENU (Permisos)
-- =============================================
-- Administrador tiene acceso a TODO
INSERT INTO RolMenu(idRol, idMenu, esActivo) VALUES
(1, 1, 1), (1, 2, 1), (1, 3, 1), (1, 4, 1), (1, 5, 1),
(1, 6, 1), (1, 7, 1), (1, 8, 1), (1, 9, 1), (1, 10, 1), (1, 11, 1)
GO

-- Vendedor solo acceso a Ventas y Dashboard
INSERT INTO RolMenu(idRol, idMenu, esActivo) VALUES
(2, 1, 1), (2, 4, 1), (2, 10, 1), (2, 11, 1)
GO

-- Supervisor acceso a Ventas, Inventario y Reportes
INSERT INTO RolMenu(idRol, idMenu, esActivo) VALUES
(3, 1, 1), (3, 3, 1), (3, 4, 1), (3, 5, 1),
(3, 8, 1), (3, 9, 1), (3, 10, 1), (3, 11, 1)
GO

-- =============================================
-- USUARIOS (Clave: 123456 para todos)
-- =============================================
INSERT INTO Usuario(nombre, correo, telefono, idRol, clave, esActivo) VALUES
('Juan Pérez', 'admin@sistema.com', '999888777', 1, '123456', 1),
('María García', 'vendedor1@sistema.com', '987654321', 2, '123456', 1),
('Carlos López', 'vendedor2@sistema.com', '976543210', 2, '123456', 1),
('Ana Torres', 'supervisor@sistema.com', '965432109', 3, '123456', 1),
('Pedro Ramírez', 'almacen@sistema.com', '954321098', 4, '123456', 1)
GO

-- =============================================
-- CATEGORÍAS
-- =============================================
INSERT INTO Categoria(descripcion, esActivo) VALUES
('Electrónica', 1),
('Ropa y Accesorios', 1),
('Alimentos y Bebidas', 1),
('Hogar y Jardín', 1),
('Deportes', 1),
('Juguetes', 1),
('Libros', 1),
('Salud y Belleza', 1)
GO

-- =============================================
-- PRODUCTOS
-- =============================================
INSERT INTO Producto(codigoBarra, marca, descripcion, idCategoria, stock, precio, esActivo) VALUES
-- Electrónica
('7501234567890', 'Samsung', 'Smartphone Galaxy A54 128GB', 1, 25, 1299.00, 1),
('7501234567891', 'LG', 'Smart TV 55 pulgadas 4K', 1, 15, 2499.00, 1),
('7501234567892', 'HP', 'Laptop Core i5 8GB RAM 512GB SSD', 1, 10, 2899.00, 1),
('7501234567893', 'Sony', 'Audífonos Bluetooth WH-1000XM4', 1, 30, 599.00, 1),
('7501234567894', 'Apple', 'iPad 10.2 64GB WiFi', 1, 12, 2199.00, 1),

-- Ropa
('7502234567890', 'Nike', 'Zapatillas Air Max 90', 2, 40, 399.00, 1),
('7502234567891', 'Adidas', 'Polo deportivo Climacool', 2, 50, 89.00, 1),
('7502234567892', 'Levis', 'Jean 501 Original Fit', 2, 35, 249.00, 1),
('7502234567893', 'Puma', 'Casaca deportiva con capucha', 2, 25, 179.00, 1),

-- Alimentos
('7503234567890', 'Coca Cola', 'Gaseosa 2L', 3, 100, 8.50, 1),
('7503234567891', 'Nestlé', 'Leche evaporada lata 400g', 3, 80, 4.20, 1),
('7503234567892', 'Gloria', 'Yogurt fresa 1L', 3, 60, 9.90, 1),
('7503234567893', 'Sabritas', 'Papas fritas 150g', 3, 120, 5.50, 1),

-- Hogar
('7504234567890', 'Oster', 'Licuadora 3 velocidades', 4, 20, 149.00, 1),
('7504234567891', 'Black+Decker', 'Plancha a vapor', 4, 18, 89.00, 1),
('7504234567892', 'Tramontina', 'Juego de ollas 5 piezas', 4, 15, 299.00, 1),

-- Deportes
('7505234567890', 'Wilson', 'Pelota de fútbol profesional', 5, 30, 79.00, 1),
('7505234567891', 'Spalding', 'Pelota de básquet NBA', 5, 25, 99.00, 1),
('7505234567892', 'Coleman', 'Carpa camping 4 personas', 5, 10, 349.00, 1),

-- Juguetes
('7506234567890', 'Lego', 'Set City Estación de Policía', 6, 20, 159.00, 1),
('7506234567891', 'Mattel', 'Barbie Dreamhouse', 6, 15, 299.00, 1),

-- Salud
('7508234567890', 'Nivea', 'Crema hidratante 200ml', 8, 50, 24.90, 1),
('7508234567891', 'Colgate', 'Pasta dental 150g', 8, 80, 12.50, 1)
GO

-- =============================================
-- TIPO DOCUMENTO VENTA
-- =============================================
INSERT INTO TipoDocumentoVenta(descripcion, esActivo) VALUES
('Boleta', 1),
('Factura', 1),
('Ticket', 1)
GO

-- =============================================
-- NÚMERO CORRELATIVO
-- =============================================
INSERT INTO NumeroCorrelativo(ultimoNumero, cantidadDigitos, gestion, fechaActualizacion) VALUES
(15, 6, 'Ventas', GETDATE()),
(5, 6, 'Facturas', GETDATE())
GO

-- =============================================
-- NEGOCIO
-- =============================================
INSERT INTO Negocio(idNegocio, numeroDocumento, nombre, correo, direccion, telefono, porcentajeImpuesto, simboloMoneda) VALUES
(1, '20601234567', 'TechStore Perú', 'ventas@techstore.pe', 'Av. Larco 1234, Miraflores', '01-4567890', 18.00, 'S/')
GO

-- =============================================
-- VENTAS (Historial)
-- =============================================
INSERT INTO Venta(numeroVenta, idTipoDocumentoVenta, idUsuario, documentoCliente, nombreCliente, subTotal, impuestoTotal, total, fechaRegistro) VALUES
('000001', 1, 2, '12345678', 'Roberto Sánchez', 1299.00, 233.82, 1532.82, '2025-01-15 10:30:00'),
('000002', 1, 2, '87654321', 'Laura Mendoza', 399.00, 71.82, 470.82, '2025-01-15 11:45:00'),
('000003', 2, 3, '20123456789', 'Empresa ABC SAC', 5397.00, 971.46, 6368.46, '2025-01-15 14:20:00'),
('000004', 1, 2, '45678912', 'Miguel Ángel Castro', 89.00, 16.02, 105.02, '2025-01-16 09:15:00'),
('000005', 1, 3, '78945612', 'Patricia Vega', 548.00, 98.64, 646.64, '2025-01-16 10:30:00'),
('000006', 1, 2, '32165498', 'Jorge Flores', 1798.00, 323.64, 2121.64, '2025-01-16 15:00:00'),
('000007', 2, 3, '20987654321', 'Distribuidora XYZ EIRL', 3996.00, 719.28, 4715.28, '2025-01-17 11:00:00'),
('000008', 1, 2, '65498732', 'Sofía Ramírez', 149.00, 26.82, 175.82, '2025-01-17 16:30:00'),
('000009', 1, 3, '78912345', 'Daniel Rojas', 299.00, 53.82, 352.82, '2025-01-18 10:00:00'),
('000010', 1, 2, '98765432', 'Carmen López', 2199.00, 395.82, 2594.82, '2025-01-18 12:30:00'),
('000011', 1, 2, '12398745', 'Fernando Torres', 8.50, 1.53, 10.03, '2025-01-19 09:00:00'),
('000012', 1, 3, '45612378', 'Valeria Gutiérrez', 178.00, 32.04, 210.04, '2025-01-19 14:45:00'),
('000013', 2, 2, '20456789123', 'Comercial LMN SA', 7497.00, 1349.46, 8846.46, '2025-01-20 11:30:00'),
('000014', 1, 3, '78945612', 'Ricardo Paredes', 599.00, 107.82, 706.82, '2025-01-20 16:00:00'),
('000015', 1, 2, '32178945', 'Isabel Morales', 248.00, 44.64, 292.64, '2025-01-21 10:15:00')
GO

-- =============================================
-- DETALLE VENTA
-- =============================================
-- Venta 000001
INSERT INTO DetalleVenta(idVenta, idProducto, marcaProducto, descripcionProducto, categoriaProducto, cantidad, precio, total) VALUES
(1, 1, 'Samsung', 'Smartphone Galaxy A54 128GB', 'Electrónica', 1, 1299.00, 1299.00)
GO

-- Venta 000002
INSERT INTO DetalleVenta(idVenta, idProducto, marcaProducto, descripcionProducto, categoriaProducto, cantidad, precio, total) VALUES
(2, 6, 'Nike', 'Zapatillas Air Max 90', 'Ropa y Accesorios', 1, 399.00, 399.00)
GO

-- Venta 000003 (múltiples productos)
INSERT INTO DetalleVenta(idVenta, idProducto, marcaProducto, descripcionProducto, categoriaProducto, cantidad, precio, total) VALUES
(3, 2, 'LG', 'Smart TV 55 pulgadas 4K', 'Electrónica', 2, 2499.00, 4998.00),
(3, 6, 'Nike', 'Zapatillas Air Max 90', 'Ropa y Accesorios', 1, 399.00, 399.00)
GO

-- Venta 000004
INSERT INTO DetalleVenta(idVenta, idProducto, marcaProducto, descripcionProducto, categoriaProducto, cantidad, precio, total) VALUES
(4, 7, 'Adidas', 'Polo deportivo Climacool', 'Ropa y Accesorios', 1, 89.00, 89.00)
GO

-- Venta 000005
INSERT INTO DetalleVenta(idVenta, idProducto, marcaProducto, descripcionProducto, categoriaProducto, cantidad, precio, total) VALUES
(5, 4, 'Sony', 'Audífonos Bluetooth WH-1000XM4', 'Electrónica', 1, 599.00, 599.00)
GO

-- Venta 000006
INSERT INTO DetalleVenta(idVenta, idProducto, marcaProducto, descripcionProducto, categoriaProducto, cantidad, precio, total) VALUES
(6, 3, 'HP', 'Laptop Core i5 8GB RAM 512GB SSD', 'Electrónica', 1, 2899.00, 2899.00)
GO

-- Venta 000007 (múltiples productos)
INSERT INTO DetalleVenta(idVenta, idProducto, marcaProducto, descripcionProducto, categoriaProducto, cantidad, precio, total) VALUES
(7, 6, 'Nike', 'Zapatillas Air Max 90', 'Ropa y Accesorios', 10, 399.00, 3990.00),
(7, 10, 'Coca Cola', 'Gaseosa 2L', 'Alimentos y Bebidas', 20, 8.50, 170.00)
GO

-- Venta 000008
INSERT INTO DetalleVenta(idVenta, idProducto, marcaProducto, descripcionProducto, categoriaProducto, cantidad, precio, total) VALUES
(8, 14, 'Oster', 'Licuadora 3 velocidades', 'Hogar y Jardín', 1, 149.00, 149.00)
GO

-- Venta 000009
INSERT INTO DetalleVenta(idVenta, idProducto, marcaProducto, descripcionProducto, categoriaProducto, cantidad, precio, total) VALUES
(9, 20, 'Mattel', 'Barbie Dreamhouse', 'Juguetes', 1, 299.00, 299.00)
GO

-- Venta 000010
INSERT INTO DetalleVenta(idVenta, idProducto, marcaProducto, descripcionProducto, categoriaProducto, cantidad, precio, total) VALUES
(10, 5, 'Apple', 'iPad 10.2 64GB WiFi', 'Electrónica', 1, 2199.00, 2199.00)
GO

-- Venta 000011
INSERT INTO DetalleVenta(idVenta, idProducto, marcaProducto, descripcionProducto, categoriaProducto, cantidad, precio, total) VALUES
(11, 10, 'Coca Cola', 'Gaseosa 2L', 'Alimentos y Bebidas', 1, 8.50, 8.50)
GO

-- Venta 000012
INSERT INTO DetalleVenta(idVenta, idProducto, marcaProducto, descripcionProducto, categoriaProducto, cantidad, precio, total) VALUES
(12, 9, 'Puma', 'Casaca deportiva con capucha', 'Ropa y Accesorios', 1, 179.00, 179.00)
GO

-- Venta 000013 (múltiples productos)
INSERT INTO DetalleVenta(idVenta, idProducto, marcaProducto, descripcionProducto, categoriaProducto, cantidad, precio, total) VALUES
(13, 3, 'HP', 'Laptop Core i5 8GB RAM 512GB SSD', 'Electrónica', 2, 2899.00, 5798.00),
(13, 4, 'Sony', 'Audífonos Bluetooth WH-1000XM4', 'Electrónica', 3, 599.00, 1797.00)
GO

-- Venta 000014
INSERT INTO DetalleVenta(idVenta, idProducto, marcaProducto, descripcionProducto, categoriaProducto, cantidad, precio, total) VALUES
(14, 4, 'Sony', 'Audífonos Bluetooth WH-1000XM4', 'Electrónica', 1, 599.00, 599.00)
GO

-- Venta 000015
INSERT INTO DetalleVenta(idVenta, idProducto, marcaProducto, descripcionProducto, categoriaProducto, cantidad, precio, total) VALUES
(15, 8, 'Levis', 'Jean 501 Original Fit', 'Ropa y Accesorios', 1, 249.00, 249.00)
GO

-- =============================================
-- CONFIGURACIÓN CLOUDINARY
-- =============================================
INSERT INTO Configuracion(recurso, propiedad, valor) VALUES
('Cloudinary', 'cloud_name', ''),
('Cloudinary', 'api_key', ''),
('Cloudinary', 'api_secret', ''),
('Cloudinary', 'carpeta_usuario', 'usuarios'),
('Cloudinary', 'carpeta_producto', 'productos'),
('Cloudinary', 'carpeta_logo', 'logos')
GO
