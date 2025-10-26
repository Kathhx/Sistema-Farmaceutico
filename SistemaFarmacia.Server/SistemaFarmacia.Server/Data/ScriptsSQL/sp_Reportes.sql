/*--------------------------------------------------------------------------------
  Script: sp_Reportes.sql
  Descripción: Stored Procedures para reportes del sistema.
  SPs incluidos:
    - sp_GetVentasPorMes
    - sp_GetProductosMasVendidos
    - sp_GetClientesFrecuentes
    - sp_GetDashboardStats
    - sp_GetReporteConsolidado (con 5+ INNER JOIN)
--------------------------------------------------------------------------------*/

-- Eliminar procedimientos existentes
IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'sp_GetVentasPorMes')
    DROP PROCEDURE sp_GetVentasPorMes;
GO

IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'sp_GetProductosMasVendidos')
    DROP PROCEDURE sp_GetProductosMasVendidos;
GO

IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'sp_GetClientesFrecuentes')
    DROP PROCEDURE sp_GetClientesFrecuentes;
GO

IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'sp_GetDashboardStats')
    DROP PROCEDURE sp_GetDashboardStats;
GO

IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'sp_GetReporteConsolidado')
    DROP PROCEDURE sp_GetReporteConsolidado;
GO

-- Reporte de ventas por mes
CREATE PROCEDURE sp_GetVentasPorMes
AS
BEGIN
    SET NOCOUNT ON;
    
    SELECT 
        DATENAME(MONTH, p.FechaPedido) + ' ' + CAST(YEAR(p.FechaPedido) AS VARCHAR) AS Mes,
        SUM(p.Total) AS TotalVentas,
        COUNT(p.IdPedido) AS CantidadPedidos
    FROM Pedido p
    WHERE p.Estado = 'Completado'
    GROUP BY YEAR(p.FechaPedido), MONTH(p.FechaPedido), DATENAME(MONTH, p.FechaPedido)
    ORDER BY YEAR(p.FechaPedido), MONTH(p.FechaPedido);
END;
GO

-- Reporte de productos más vendidos
CREATE PROCEDURE sp_GetProductosMasVendidos
AS
BEGIN
    SET NOCOUNT ON;
    
    SELECT TOP 10
        pr.IdProducto,
        pr.NombreProducto,
        SUM(dp.Cantidad) AS CantidadVendida,
        SUM(dp.Cantidad * dp.PrecioUnitario) AS TotalVentas
    FROM Producto pr
    INNER JOIN DetallePedido dp ON pr.IdProducto = dp.IdProducto
    INNER JOIN Pedido p ON dp.IdPedido = p.IdPedido
    WHERE p.Estado = 'Completado'
    GROUP BY pr.IdProducto, pr.NombreProducto
    ORDER BY CantidadVendida DESC;
END;
GO

-- Reporte de clientes frecuentes
CREATE PROCEDURE sp_GetClientesFrecuentes
AS
BEGIN
    SET NOCOUNT ON;
    
    SELECT TOP 10
        c.IdCliente,
        c.NombreCliente,
        COUNT(p.IdPedido) AS CantidadPedidos,
        SUM(p.Total) AS TotalCompras
    FROM Cliente c
    INNER JOIN Pedido p ON c.IdCliente = p.IdCliente
    WHERE p.Estado = 'Completado'
    GROUP BY c.IdCliente, c.NombreCliente
    ORDER BY CantidadPedidos DESC;
END;
GO

-- Estadísticas del dashboard
CREATE PROCEDURE sp_GetDashboardStats
AS
BEGIN
    SET NOCOUNT ON;
    
    SELECT 
        (SELECT COUNT(*) FROM Usuario WHERE Activo = 1) AS TotalUsuarios,
        (SELECT COUNT(*) FROM Producto) AS TotalProductos,
        (SELECT COUNT(*) FROM Pedido) AS TotalPedidos,
        (SELECT ISNULL(SUM(Total), 0) FROM Pedido WHERE Estado = 'Completado') AS TotalVentas,
        (SELECT COUNT(*) FROM Pedido WHERE Estado = 'Pendiente') AS PedidosPendientes,
        (SELECT COUNT(*) FROM Inventario WHERE CantidadStock < CantidadMinima) AS ProductosStockBajo;
END;
GO

-- Reporte consolidado con múltiples JOINs
CREATE PROCEDURE sp_GetReporteConsolidado
AS
BEGIN
    SET NOCOUNT ON;
    
    SELECT 
        p.IdPedido,
        p.FechaPedido,
        p.Total,
        p.Estado,
        c.NombreCliente,
        c.EmailCliente,
        c.TelefonoCliente,
        e.NombreEmpleado,
        e.EmailEmpleado,
        pr.NombreProducto,
        dp.Cantidad,
        dp.PrecioUnitario,
        dp.Subtotal,
        t.NombreTipo,
        m.NombreMarca,
        u.NombreUsuario AS UsuarioRegistro,
        r.NombreRol
    FROM Pedido p
    INNER JOIN Cliente c ON p.IdCliente = c.IdCliente
    INNER JOIN Empleado e ON p.IdEmpleado = e.IdEmpleado
    INNER JOIN DetallePedido dp ON p.IdPedido = dp.IdPedido
    INNER JOIN Producto pr ON dp.IdProducto = pr.IdProducto
    INNER JOIN Tipo t ON pr.IdTipo = t.IdTipo
    LEFT JOIN Marca m ON pr.IdMarca = m.IdMarca
    INNER JOIN Usuario u ON p.IdUsuarioRegistro = u.IdUsuario
    INNER JOIN Rol r ON u.IdRol = r.IdRol
    WHERE p.Estado = 'Completado'
    ORDER BY p.FechaPedido DESC;
END;
GO
