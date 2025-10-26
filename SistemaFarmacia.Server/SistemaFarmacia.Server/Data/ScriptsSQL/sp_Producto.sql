/*--------------------------------------------------------------------------------
  Script: sp_Producto.sql
  Descripción: CRUD completo para la tabla Producto.
  SPs incluidos:
    - sp_InsertProducto
    - sp_UpdateProducto
    - sp_DeleteProducto
    - sp_GetProductoById
    - sp_GetProductos
--------------------------------------------------------------------------------*/

-- Eliminar procedimientos existentes
IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'sp_InsertProducto')
    DROP PROCEDURE sp_InsertProducto;
GO

IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'sp_UpdateProducto')
    DROP PROCEDURE sp_UpdateProducto;
GO

IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'sp_DeleteProducto')
    DROP PROCEDURE sp_DeleteProducto;
GO

IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'sp_GetProductoById')
    DROP PROCEDURE sp_GetProductoById;
GO

IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'sp_GetProductos')
    DROP PROCEDURE sp_GetProductos;
GO

-- Crear procedimiento para insertar producto
CREATE PROCEDURE sp_InsertProducto
    @IdTipo INT,
    @IdMarca INT = NULL,
    @NombreProducto NVARCHAR(200),
    @Descripcion NVARCHAR(MAX) = NULL,
    @RequiereReceta BIT = 0
AS
BEGIN
    SET NOCOUNT ON;
    
    INSERT INTO Producto (IdTipo, IdMarca, NombreProducto, Descripcion, RequiereReceta)
    VALUES (@IdTipo, @IdMarca, @NombreProducto, @Descripcion, @RequiereReceta);
    
    SELECT SCOPE_IDENTITY() AS IdProducto;
END;
GO

-- Crear procedimiento para actualizar producto
CREATE PROCEDURE sp_UpdateProducto
    @IdProducto INT,
    @IdTipo INT = NULL,
    @IdMarca INT = NULL,
    @NombreProducto NVARCHAR(200) = NULL,
    @Descripcion NVARCHAR(MAX) = NULL,
    @RequiereReceta BIT = NULL
AS
BEGIN
    SET NOCOUNT ON;
    
    UPDATE Producto 
    SET IdTipo = ISNULL(@IdTipo, IdTipo),
        IdMarca = @IdMarca,
        NombreProducto = ISNULL(@NombreProducto, NombreProducto),
        Descripcion = @Descripcion,
        RequiereReceta = ISNULL(@RequiereReceta, RequiereReceta)
    WHERE IdProducto = @IdProducto;
    
    SELECT @@ROWCOUNT AS RowsAffected;
END;
GO

-- Crear procedimiento para eliminar producto
CREATE PROCEDURE sp_DeleteProducto
    @IdProducto INT
AS
BEGIN
    SET NOCOUNT ON;
    
    DELETE FROM Producto WHERE IdProducto = @IdProducto;
    
    SELECT @@ROWCOUNT AS RowsAffected;
END;
GO

-- Crear procedimiento para obtener producto por ID
CREATE PROCEDURE sp_GetProductoById
    @IdProducto INT
AS
BEGIN
    SET NOCOUNT ON;
    
    SELECT p.IdProducto, p.IdTipo, p.IdMarca, p.NombreProducto, p.Descripcion, 
           p.RequiereReceta, t.NombreTipo, m.NombreMarca
    FROM Producto p
    INNER JOIN Tipo t ON p.IdTipo = t.IdTipo
    LEFT JOIN Marca m ON p.IdMarca = m.IdMarca
    WHERE p.IdProducto = @IdProducto;
END;
GO

-- Crear procedimiento para obtener todos los productos
CREATE PROCEDURE sp_GetProductos
AS
BEGIN
    SET NOCOUNT ON;
    
    SELECT p.IdProducto, p.IdTipo, p.IdMarca, p.NombreProducto, p.Descripcion, 
           p.RequiereReceta, t.NombreTipo, m.NombreMarca
    FROM Producto p
    INNER JOIN Tipo t ON p.IdTipo = t.IdTipo
    LEFT JOIN Marca m ON p.IdMarca = m.IdMarca
    ORDER BY p.NombreProducto;
END;
GO
