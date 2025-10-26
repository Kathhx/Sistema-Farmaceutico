/*--------------------------------------------------------------------------------
  Script: sp_Usuario.sql
  Descripción: CRUD completo para la tabla Usuario.
  SPs incluidos:
    - sp_InsertUsuario
    - sp_UpdateUsuario
    - sp_DeleteUsuario
    - sp_GetUsuarioById
    - sp_GetUsuarios
    - sp_GetUsuarioByEmail
--------------------------------------------------------------------------------*/

-- Eliminar procedimientos existentes
IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'sp_InsertUsuario')
    DROP PROCEDURE sp_InsertUsuario;
GO

IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'sp_UpdateUsuario')
    DROP PROCEDURE sp_UpdateUsuario;
GO

IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'sp_DeleteUsuario')
    DROP PROCEDURE sp_DeleteUsuario;
GO

IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'sp_GetUsuarioById')
    DROP PROCEDURE sp_GetUsuarioById;
GO

IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'sp_GetUsuarios')
    DROP PROCEDURE sp_GetUsuarios;
GO

IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'sp_GetUsuarioByEmail')
    DROP PROCEDURE sp_GetUsuarioByEmail;
GO

-- Crear procedimiento para insertar usuario
CREATE PROCEDURE sp_InsertUsuario
    @IdRol INT,
    @NombreUsuario NVARCHAR(50),
    @Email NVARCHAR(100),
    @Contrasena NVARCHAR(100),
    @Activo BIT = 1
AS
BEGIN
    SET NOCOUNT ON;
    
    INSERT INTO Usuario (IdRol, NombreUsuario, Email, Contrasena, Activo, FechaCreacion)
    VALUES (@IdRol, @NombreUsuario, @Email, @Contrasena, @Activo, GETDATE());
    
    SELECT SCOPE_IDENTITY() AS IdUsuario;
END;
GO

-- Crear procedimiento para actualizar usuario
CREATE PROCEDURE sp_UpdateUsuario
    @IdUsuario INT,
    @IdRol INT = NULL,
    @NombreUsuario NVARCHAR(50) = NULL,
    @Email NVARCHAR(100) = NULL,
    @Contrasena NVARCHAR(100) = NULL,
    @Activo BIT = NULL
AS
BEGIN
    SET NOCOUNT ON;
    
    UPDATE Usuario 
    SET IdRol = ISNULL(@IdRol, IdRol),
        NombreUsuario = ISNULL(@NombreUsuario, NombreUsuario),
        Email = ISNULL(@Email, Email),
        Contrasena = ISNULL(@Contrasena, Contrasena),
        Activo = ISNULL(@Activo, Activo)
    WHERE IdUsuario = @IdUsuario;
    
    SELECT @@ROWCOUNT AS RowsAffected;
END;
GO

-- Crear procedimiento para eliminar usuario (soft delete)
CREATE PROCEDURE sp_DeleteUsuario
    @IdUsuario INT
AS
BEGIN
    SET NOCOUNT ON;
    
    UPDATE Usuario 
    SET Activo = 0
    WHERE IdUsuario = @IdUsuario;
    
    SELECT @@ROWCOUNT AS RowsAffected;
END;
GO

-- Crear procedimiento para obtener usuario por ID
CREATE PROCEDURE sp_GetUsuarioById
    @IdUsuario INT
AS
BEGIN
    SET NOCOUNT ON;
    
    SELECT u.IdUsuario, u.IdRol, u.NombreUsuario, u.Email, u.Contrasena, 
           u.Activo, u.FechaCreacion, r.NombreRol
    FROM Usuario u
    INNER JOIN Rol r ON u.IdRol = r.IdRol
    WHERE u.IdUsuario = @IdUsuario AND u.Activo = 1;
END;
GO

-- Crear procedimiento para obtener todos los usuarios
CREATE PROCEDURE sp_GetUsuarios
AS
BEGIN
    SET NOCOUNT ON;
    
    SELECT u.IdUsuario, u.IdRol, u.NombreUsuario, u.Email, u.Contrasena, 
           u.Activo, u.FechaCreacion, r.NombreRol
    FROM Usuario u
    INNER JOIN Rol r ON u.IdRol = r.IdRol
    WHERE u.Activo = 1
    ORDER BY u.FechaCreacion DESC;
END;
GO

-- Crear procedimiento para obtener usuario por email
CREATE PROCEDURE sp_GetUsuarioByEmail
    @Email NVARCHAR(100)
AS
BEGIN
    SET NOCOUNT ON;
    
    SELECT u.IdUsuario, u.IdRol, u.NombreUsuario, u.Email, u.Contrasena, 
           u.Activo, u.FechaCreacion, r.NombreRol
    FROM Usuario u
    INNER JOIN Rol r ON u.IdRol = r.IdRol
    WHERE u.Email = @Email AND u.Activo = 1;
END;
GO
