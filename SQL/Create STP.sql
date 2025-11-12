USE App_Plantilla
GO
-- =============================================
-- Author: Francisco Padilla
-- Create date: 11/11/2025
-- Description: Obtener credenciales de usuario
-- =============================================
ALTER PROCEDURE stp_Get_UserData (
  @loginUser varchar(25)
, @Password varchar(255)
)
AS
BEGIN
	SET NOCOUNT ON;

	SELECT 
        idUser,
        Name,
		loginUser,
        PasswordHash,
        Status,
		dateCreate,
		userCreate,
		dateAlter,
		userAlter
    FROM Users
    WHERE loginUser = TRIM(@loginUser)
      AND PasswordHash = @Password
      AND Status = 1
END
GO

-- =============================================
-- Author: Francisco Padilla
-- Create date: 11/11/2025
-- Description: Crear un Rol
-- =============================================
ALTER PROCEDURE [dbo].[Stp_Set_RolCreate]
	  @Name varchar(50)
	, @Description varchar(150)
	, @userCreate varchar(25)
	, @idRol int output
	, @Success bit output
	, @Message varchar(500) output
AS
BEGIN
	SET NOCOUNT ON; 

	SET @Success = 0
    SET @Message = ''

	BEGIN TRY
	BEGIN TRAN
		IF NOT EXISTS (SELECT 1 FROM Roles WHERE Name = @Name)
		BEGIN
			INSERT INTO Roles (
			  Name
			, Description
			, userCreate
			, systemComments
			)
			VALUES (
			  @Name
			, @Description
			, @userCreate
			, 'Creado desde Stp_Set_CreateRol'
			)
			IF @@ROWCOUNT = 1
			BEGIN
				SET @idRol = SCOPE_IDENTITY()
				SET @Success = 1
				SET @Message = 'Rol registrado exitosamente con el ID: ' + cast(@idRol as varchar(20))

				INSERT INTO App_Log (STP, Params, userCreate) 
				VALUES ('Stp_Set_CreateRol', CONCAT(@Name,',', @Description,',',@userCreate), @userCreate)	
			END
			ELSE
			BEGIN
				SET @Success = 0
				SET @Message = 'El Rol no se pudo registrar. Contacte a Soporte.'
			END
		END
		ELSE
		BEGIN
			SET @Success = 0
			SET @Message = 'Ya existe un rol con el nombre: ' + @Name
		END
	COMMIT TRAN
	END TRY
	BEGIN CATCH
		IF @@TRANCOUNT > 0
			ROLLBACK TRAN

		SET @Success = 0
		SET @Message = 'Ocurrio un error en sistema. Contacte a Soporte.'

		INSERT INTO App_Log_Errors
			(ErrorMessage, ErrorProcedure, Params, ErrorLine, ErrorNumber, userCreate)
		VALUES
			(ERROR_MESSAGE(), ERROR_PROCEDURE(), CONCAT(@Name,',', @Description,',',@userCreate), ERROR_LINE(), ERROR_NUMBER(), @userCreate)
	END CATCH
END
GO

-- =============================================
-- Author: Francisco Padilla
-- Create date: 11/11/2025
-- Description: Actualizar un Rol
-- =============================================
ALTER PROCEDURE [dbo].[Stp_Set_RolUpdate]
      @idRol int
	, @Name varchar(50)
	, @Description varchar(150)
	, @Status bit
	, @userAlter varchar(25)
	, @Success bit output
	, @Message varchar(500) output
AS
BEGIN
	SET NOCOUNT ON; 

	SET @Success = 0
    SET @Message = ''

	BEGIN TRY
	BEGIN TRAN
		IF EXISTS (SELECT 1 FROM Roles WHERE idRol = @idRol)
		BEGIN
			UPDATE Roles SET
			  Name = @Name
			, Description = @Description
			, userAlter = @userAlter
			, dateAlter = GETDATE()
			, Status= @Status
			WHERE idRol = @idRol

			SET @Success = 1
			SET @Message = 'Rol actualizado exitosamente.'

			INSERT INTO App_Log (STP, Params, userCreate) 
			VALUES ('Stp_Set_RolUpdate', CONCAT(@idRol,',',@Name,',', @Description,',',@userAlter), @userAlter)	
		END
		ELSE
		BEGIN
			SET @Success = 0
			SET @Message = 'No existe el Rol con ID: ' + @idRol
		END
	COMMIT TRAN
	END TRY
	BEGIN CATCH
		IF @@TRANCOUNT > 0
			ROLLBACK TRAN

		SET @Success = 0
		SET @Message = 'Ocurrio un error en sistema. Contacte a Soporte.'

		INSERT INTO App_Log_Errors
			(ErrorMessage, ErrorProcedure, Params, ErrorLine, ErrorNumber, userCreate)
		VALUES
			(ERROR_MESSAGE(), ERROR_PROCEDURE(), CONCAT(@Name,',', @Description,',',@userAlter), ERROR_LINE(), ERROR_NUMBER(), @userAlter)
	END CATCH
END
GO

-- =============================================
-- Author: Francisco Padilla
-- Create date: 11/11/2025
-- Description: Eliminar lógucamente un Rol
-- =============================================
ALTER PROCEDURE [dbo].[Stp_Set_RolDelete]
      @idRol int
	, @userAction varchar(25) = null
	, @Success bit output
	, @Message varchar(500) output
AS
BEGIN
	SET NOCOUNT ON; 

	SET @Success = 0
    SET @Message = ''

	BEGIN TRY
	BEGIN TRAN
		IF EXISTS (SELECT 1 FROM Roles WHERE idRol = @idRol)
		BEGIN
			UPDATE Roles SET
			  Status = 0
			, userDelete = @userAction
			, dateDelete = GETDATE()
			WHERE idRol = @idRol

			SET @Success = 1
			SET @Message = 'Rol eliminado exitosamente.'

			INSERT INTO App_Log (STP, Params, userCreate) 
			VALUES ('Stp_Set_RolDelete', CONCAT(@idRol,',',@userAction), @userAction)	
		END
		ELSE
		BEGIN
			SET @Success = 0
			SET @Message = 'No existe el Rol con ID: ' + @idRol
		END
	COMMIT TRAN
	END TRY
	BEGIN CATCH
		IF @@TRANCOUNT > 0
			ROLLBACK TRAN

		SET @Success = 0
		SET @Message = 'Ocurrio un error en sistema. Contacte a Soporte.'

		INSERT INTO App_Log_Errors
			(ErrorMessage, ErrorProcedure, Params, ErrorLine, ErrorNumber, userCreate)
		VALUES
			(ERROR_MESSAGE(), ERROR_PROCEDURE(), CONCAT(@idRol,',',@userAction), ERROR_LINE(), ERROR_NUMBER(), @userAction)
	END CATCH
END
GO

-- =============================================
-- Author: Francisco Padilla
-- Create date: 11/11/2025
-- Description: Obtener el listado de todos los Roles
-- =============================================
ALTER PROCEDURE stp_Get_RolAllData(
	@mostrarEliminados bit = 0
)
AS
BEGIN
	SET NOCOUNT ON;

	SELECT 
	  idRol
	, Name
	, Description
	, dateCreate
	, userCreate
	, dateAlter
	, userAlter
	, Status
	FROM Roles
	WHERE 1 = 1
	AND (((@mostrarEliminados = 0 or @mostrarEliminados is null) and Status = 1))
END
GO

-- =============================================
-- Author: Francisco Padilla
-- Create date: 11/11/2025
-- Description: Obtener el Rol por su ID
-- =============================================
ALTER PROCEDURE stp_Get_RolDataById(
	@idRol int
)
AS
BEGIN
	SET NOCOUNT ON;

	SELECT 
	  idRol
	, Name
	, Description
	, dateCreate
	, userCreate
	, dateAlter
	, userAlter
	, Status
	FROM Roles
	WHERE idRol = @idRol
END
GO

-- =============================================
-- Author: Francisco Padilla
-- Create date: 11/11/2025
-- Description: Crear un Usuario
-- =============================================
ALTER PROCEDURE [dbo].[Stp_Set_UserCreate]
	  @IdRol int
	, @Name varchar(50)
	, @loginUser varchar(150)
	, @passwordHash varchar(255)
	, @userCreate varchar(25)
	, @idUser int output
	, @Success bit output
	, @Message varchar(500) output
AS
BEGIN
	SET NOCOUNT ON; 

	SET @Success = 0
    SET @Message = ''

	BEGIN TRY
	BEGIN TRAN
		IF NOT EXISTS (SELECT 1 FROM Users WHERE Name = @loginUser)
		BEGIN
			INSERT INTO Users(
			  idRol 
			, Name
			, loginUser
			, PasswordHash
			, userCreate
			, systemComments
			)
			VALUES (
			  @IdRol
			, @Name
			, @loginUser
			, @passwordHash
			, @userCreate
			, 'Creado desde Stp_Set_UserCreate'
			)
			IF @@ROWCOUNT = 1
			BEGIN
				SET @idUser = SCOPE_IDENTITY()
				SET @Success = 1
				SET @Message = 'Usuario registrado exitosamente con el ID: ' + cast(@idUser as varchar(20))

				INSERT INTO App_Log (STP, Params, userCreate) 
				VALUES ('Stp_Set_UserCreate', CONCAT(@IdRol,',',@Name,',',@loginUser,',',@userCreate), @userCreate)	
			END
			ELSE
			BEGIN
				SET @Success = 0
				SET @Message = 'El usuario no se pudo registrar. Contacte a Soporte.'
			END
		END
		ELSE
		BEGIN
			SET @Success = 0
			SET @Message = 'Ya existe el usuario con el nombre: ' + @loginUser
		END
	COMMIT TRAN
	END TRY
	BEGIN CATCH
		IF @@TRANCOUNT > 0
			ROLLBACK TRAN

		SET @Success = 0
		SET @Message = 'Ocurrio un error en sistema. Contacte a Soporte.'

		INSERT INTO App_Log_Errors
			(ErrorMessage, ErrorProcedure, Params, ErrorLine, ErrorNumber, userCreate)
		VALUES
			(ERROR_MESSAGE(), ERROR_PROCEDURE(), CONCAT(@IdRol,',',@Name,',',@loginUser,',',@userCreate), ERROR_LINE(), ERROR_NUMBER(), @userCreate)
	END CATCH
END
GO

-- =============================================
-- Author: Francisco Padilla
-- Create date: 11/11/2025
-- Description: Actualizar un Usuario
-- =============================================
ALTER PROCEDURE [dbo].[Stp_Set_UserUpdate]
	  @idUser int
    , @idRol int
	, @Name varchar(50)
	, @loginUser varchar(25)
	, @passwordHash varchar(255)
	, @Status bit
	, @userAction varchar(25)
	, @Success bit output
	, @Message varchar(500) output
AS
BEGIN
	SET NOCOUNT ON; 

	SET @Success = 0
    SET @Message = ''

	BEGIN TRY
	BEGIN TRAN
		IF EXISTS (SELECT 1 FROM Users WHERE idUser = @idUser)
		BEGIN
			UPDATE Users SET
			  idRol = @idRol
			, Name = @Name
			, loginUser = @loginUser
			, PasswordHash = @passwordHash
			, dateAlter = GETDATE()
			, userAlter = @userAction
			, Status= @Status
			WHERE idUser = @idUser

			SET @Success = 1
			SET @Message = 'Usuario actualizado exitosamente.'

			INSERT INTO App_Log (STP, Params, userCreate) 
			VALUES ('Stp_Set_UserUpdate', CONCAT(@idUser,',',@idRol,',',@Name,',',@loginUser,',',@Status,',',@userAction), @userAction)	
		END
		ELSE
		BEGIN
			SET @Success = 0
			SET @Message = 'No existe el Usuario con ID: ' + @idRol
		END
	COMMIT TRAN
	END TRY
	BEGIN CATCH
		IF @@TRANCOUNT > 0
			ROLLBACK TRAN

		SET @Success = 0
		SET @Message = 'Ocurrio un error en sistema. Contacte a Soporte.'

		INSERT INTO App_Log_Errors
			(ErrorMessage, ErrorProcedure, Params, ErrorLine, ErrorNumber, userCreate)
		VALUES
			(ERROR_MESSAGE(), ERROR_PROCEDURE(), CONCAT(@idUser,',',@idRol,',',@Name,',',@loginUser,',',@Status,',',@userAction), ERROR_LINE(), ERROR_NUMBER(), @userAction)
	END CATCH
END
GO

-- =============================================
-- Author: Francisco Padilla
-- Create date: 11/11/2025
-- Description: Eliminar lógicamente un Usuario
-- =============================================
ALTER PROCEDURE [dbo].[Stp_Set_UserDelete]
      @idUser int
	, @userAction varchar(25) = null
	, @Success bit output
	, @Message varchar(500) output
AS
BEGIN
	SET NOCOUNT ON; 

	SET @Success = 0
    SET @Message = ''

	BEGIN TRY
	BEGIN TRAN
		IF EXISTS (SELECT 1 FROM Users WHERE idUser = @idUser)
		BEGIN
			UPDATE Users SET
			  Status = 0
			, userDelete = @userAction
			, dateDelete = GETDATE()
			WHERE idUser = @idUser

			SET @Success = 1
			SET @Message = 'Usuario eliminado exitosamente.'

			INSERT INTO App_Log (STP, Params, userCreate) 
			VALUES ('Stp_Set_UserDelete', CONCAT(@idUser,',',@userAction), @userAction)	
		END
		ELSE
		BEGIN
			SET @Success = 0
			SET @Message = 'No existe el Usuario con ID: ' + @idUser
		END
	COMMIT TRAN
	END TRY
	BEGIN CATCH
		IF @@TRANCOUNT > 0
			ROLLBACK TRAN

		SET @Success = 0
		SET @Message = 'Ocurrio un error en sistema. Contacte a Soporte.'

		INSERT INTO App_Log_Errors
			(ErrorMessage, ErrorProcedure, Params, ErrorLine, ErrorNumber, userCreate)
		VALUES
			(ERROR_MESSAGE(), ERROR_PROCEDURE(), CONCAT(@idUser,',',@userAction), ERROR_LINE(), ERROR_NUMBER(), @userAction)
	END CATCH
END
GO

-- =============================================
-- Author: Francisco Padilla
-- Create date: 11/11/2025
-- Description: Obtener el listado de todos los Usuarios
-- =============================================
ALTER PROCEDURE stp_Get_UserAllData(
	@mostrarEliminados bit = 0
)
AS
BEGIN
	SET NOCOUNT ON;

	SELECT 
	  idUser
	, idRol
	, Name
	, loginUser
	, PasswordHash
	, dateCreate
	, userCreate
	, dateAlter
	, userAlter
	, Status
	FROM Users
	WHERE 1 = 1
	AND (((@mostrarEliminados = 0 or @mostrarEliminados is null) and Status = 1))
END
GO

-- =============================================
-- Author: Francisco Padilla
-- Create date: 11/11/2025
-- Description: Obtener el Usuario por su ID
-- =============================================
ALTER PROCEDURE stp_Get_UserDataById(
	@idUser int
)
AS
BEGIN
	SET NOCOUNT ON;

	SELECT 
	  idUser
	, idRol
	, Name
	, loginUser
	, PasswordHash
	, dateCreate
	, userCreate
	, dateAlter
	, userAlter
	, Status
	FROM Users
	WHERE idUser = @idUser
END
GO