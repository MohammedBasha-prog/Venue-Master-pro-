-- =============================================
-- 1. ÇáÅÌÑÇÁÇÊ ÇáãÎÒäÉ áÌÏæá Permissions
-- =============================================
CREATE OR ALTER PROCEDURE [dbo].[sp_Permissions_Insert]
    @PermissionName NVARCHAR(100),
    @PermissionCode NVARCHAR(100),
    @Description    NVARCHAR(250) = NULL,
    @IsActive       BIT = 1,
    @NewPermissionID INT OUTPUT
AS
BEGIN
    SET NOCOUNT ON;
    SET @NewPermissionID = -1;

    BEGIN TRY
        IF dbo.fn_Permissions_IsExistsForInsert(@PermissionCode, @PermissionName) = 1
        BEGIN
            RAISERROR(N'ßæÏ ÇáÕáÇÍíÉ Ãæ ÇáÇÓã ãæÌæÏ ãÓÈÞÇð!', 16, 1);
            RETURN;
        END

        INSERT INTO [dbo].[Permissions] (PermissionName, PermissionCode, Description, IsActive)
        VALUES (@PermissionName, @PermissionCode, @Description, @IsActive);

        SET @NewPermissionID = SCOPE_IDENTITY();
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0
            ROLLBACK TRANSACTION;
        THROW;
    END CATCH
END
GO

CREATE OR ALTER PROCEDURE [dbo].[sp_Permissions_Update]
    @PermissionID   INT,
    @PermissionName NVARCHAR(100),
    @PermissionCode NVARCHAR(100),
    @Description    NVARCHAR(250) = NULL,
    @IsActive       BIT
AS
BEGIN
    SET NOCOUNT ON;

    BEGIN TRY
        IF dbo.fn_Permissions_IsExistsForUpdate(@PermissionID, @PermissionCode, @PermissionName) = 1
        BEGIN
            RAISERROR(N'ßæÏ ÇáÕáÇÍíÉ Ãæ ÇáÇÓã ãÓÊÎÏã áÕáÇÍíÉ ÃÎÑì!', 16, 1);
            RETURN;
        END

        UPDATE [dbo].[Permissions]
        SET PermissionName = @PermissionName,
            PermissionCode = @PermissionCode,
            Description    = @Description,
            IsActive       = @IsActive
        WHERE PermissionID = @PermissionID;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0
            ROLLBACK TRANSACTION;
        THROW;
    END CATCH
END
GO

CREATE OR ALTER PROCEDURE [dbo].[sp_Permissions_Delete]
    @PermissionID INT
AS
BEGIN
    SET NOCOUNT ON;

    BEGIN TRY
        IF EXISTS (SELECT 1 FROM [dbo].[RolePermissions] WHERE PermissionID = @PermissionID)
            UPDATE [dbo].[Permissions] SET IsActive = 0 WHERE PermissionID = @PermissionID;
        ELSE
            DELETE FROM [dbo].[Permissions] WHERE PermissionID = @PermissionID;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0
            ROLLBACK TRANSACTION;
        THROW;
    END CATCH
END
GO

CREATE OR ALTER PROCEDURE [dbo].[sp_Permissions_GetById]
    @PermissionID INT
AS
BEGIN
    SET NOCOUNT ON;
    SELECT * FROM [dbo].[Permissions] WHERE PermissionID = @PermissionID;
END
GO

CREATE OR ALTER PROCEDURE [dbo].[sp_Permissions_GetAll]
    @OnlyActive BIT = 0
AS
BEGIN
    SET NOCOUNT ON;
    SELECT *
    FROM [dbo].[vw_PermissionsDetails]
    WHERE (@OnlyActive = 0 OR IsActive = 1)
    ORDER BY PermissionID ASC;
END
GO

-- =============================================
-- 2. ÇáÅÌÑÇÁÇÊ ÇáãÎÒäÉ áÌÏæá Roles
-- =============================================
CREATE OR ALTER PROCEDURE [dbo].[sp_Roles_GetAll]
    @OnlyActive BIT = 0
AS
BEGIN
    SET NOCOUNT ON;
    SELECT *
    FROM [dbo].[vw_RolesDetails]
    WHERE (@OnlyActive = 0 OR IsActive = 1)
    ORDER BY RoleID ASC;
END
GO

CREATE OR ALTER PROCEDURE [dbo].[sp_Roles_GetById]
    @RoleID INT
AS
BEGIN
    SET NOCOUNT ON;
    SELECT RoleID, RoleName, Description, IsActive
    FROM [dbo].[Roles]
    WHERE RoleID = @RoleID;
END
GO

CREATE OR ALTER PROCEDURE [dbo].[sp_Roles_Insert]
    @RoleName    NVARCHAR(100),
    @Description NVARCHAR(250) = NULL,
    @IsActive    BIT = 1,
    @NewRoleID   INT OUTPUT
AS
BEGIN
    SET NOCOUNT ON;
    SET @NewRoleID = -1;

    BEGIN TRY
        IF EXISTS (SELECT 1 FROM [dbo].[Roles] WHERE RoleName = @RoleName)
        BEGIN
            RAISERROR(N'ÇÓã ÇáÏæÑ ÇáæÙíÝí ãÓÌá ãÓÈÞÇð Ýí ÇáäÙÇã.', 16, 1);
            RETURN;
        END

        INSERT INTO [dbo].[Roles] (RoleName, Description, IsActive)
        VALUES (@RoleName, @Description, @IsActive);

        SET @NewRoleID = SCOPE_IDENTITY();
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0
            ROLLBACK TRANSACTION;
        THROW;
    END CATCH
END
GO

CREATE OR ALTER PROCEDURE [dbo].[sp_Roles_Update]
    @RoleID      INT,
    @RoleName    NVARCHAR(100),
    @Description NVARCHAR(250) = NULL,
    @IsActive    BIT
AS
BEGIN
    SET NOCOUNT ON;

    BEGIN TRY
        IF EXISTS (SELECT 1 FROM [dbo].[Roles] WHERE RoleName = @RoleName AND RoleID <> @RoleID)
        BEGIN
            RAISERROR(N'ÇÓã ÇáÏæÑ ÇáæÙíÝí ãÓÊÎÏã áÏæÑ ÂÎÑ.', 16, 1);
            RETURN;
        END

        UPDATE [dbo].[Roles]
        SET RoleName    = @RoleName,
            Description = @Description,
            IsActive    = @IsActive
        WHERE RoleID = @RoleID;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0
            ROLLBACK TRANSACTION;
        THROW;
    END CATCH
END
GO

CREATE OR ALTER PROCEDURE [dbo].[sp_Roles_Delete]
    @RoleID INT
AS
BEGIN
    SET NOCOUNT ON;

    BEGIN TRY
        BEGIN TRANSACTION;

        IF EXISTS (SELECT 1 FROM [dbo].[Users] WHERE RoleID = @RoleID)
        BEGIN
            ROLLBACK TRANSACTION;
            SELECT CAST(0 AS INT) AS RowsAffected;
            RETURN;
        END

        DELETE FROM [dbo].[RolePermissions] WHERE RoleID = @RoleID;

        DELETE FROM [dbo].[Roles] WHERE RoleID = @RoleID;
        DECLARE @Affected INT = @@ROWCOUNT;

        COMMIT TRANSACTION;

        SET NOCOUNT OFF;
        SELECT @Affected AS RowsAffected;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0
            ROLLBACK TRANSACTION;
        THROW;
    END CATCH
END
GO

-- =============================================
-- 3. ÇáÅÌÑÇÁÇÊ ÇáãÎÒäÉ áÌÏæá RolePermissions
-- =============================================
CREATE OR ALTER PROCEDURE [dbo].[sp_RolePermissions_GetByRoleID]
    @RoleID INT
AS
BEGIN
    SET NOCOUNT ON;

    SELECT 
        P.PermissionID,
        P.PermissionName,
        P.PermissionCode,
        CAST(CASE WHEN RP.RolePermissionID IS NOT NULL THEN 1 ELSE 0 END AS BIT) AS IsSelected
    FROM [dbo].[Permissions] P
    LEFT JOIN [dbo].[RolePermissions] RP 
        ON P.PermissionID = RP.PermissionID AND RP.RoleID = @RoleID
    WHERE P.IsActive = 1
    ORDER BY P.PermissionID ASC;
END
GO

-------------

CREATE OR ALTER PROCEDURE [dbo].[sp_RolePermissions_SyncForRole]
    @RoleID        INT,
    @PermissionIDs NVARCHAR(MAX)
AS
BEGIN
    SET NOCOUNT ON;

    BEGIN TRY
        BEGIN TRANSACTION;

        IF @PermissionIDs IS NULL OR LTRIM(RTRIM(@PermissionIDs)) = N''
        BEGIN
            DELETE FROM [dbo].[RolePermissions] WHERE RoleID = @RoleID;
        END
        ELSE
        BEGIN
            DELETE FROM [dbo].[RolePermissions]
            WHERE RoleID = @RoleID
              AND PermissionID NOT IN (
                  SELECT TRY_CAST(LTRIM(RTRIM(value)) AS INT)
                  FROM STRING_SPLIT(@PermissionIDs, ',')
                  WHERE TRY_CAST(LTRIM(RTRIM(value)) AS INT) IS NOT NULL
              );

            INSERT INTO [dbo].[RolePermissions] (RoleID, PermissionID)
            SELECT DISTINCT @RoleID, TRY_CAST(LTRIM(RTRIM(S.value)) AS INT)
            FROM STRING_SPLIT(@PermissionIDs, ',') S
            WHERE TRY_CAST(LTRIM(RTRIM(S.value)) AS INT) IS NOT NULL
              AND NOT EXISTS (
                  SELECT 1
                  FROM [dbo].[RolePermissions] RP
                  WHERE RP.RoleID = @RoleID
                    AND RP.PermissionID = TRY_CAST(LTRIM(RTRIM(S.value)) AS INT)
              );
        END

        COMMIT TRANSACTION;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0
            ROLLBACK TRANSACTION;
        THROW;
    END CATCH
END
GO










------------------ employees

-- ÌáÈ ÌãíÚ ÇáãæÙÝíä (Ãæ ÇáäÔØíä ÝÞØ ÍÓÈ @OnlyActive)
CREATE  PROCEDURE [dbo].[sp_Employees_GetAll]
    @OnlyActive BIT = 0
AS
BEGIN
    SET NOCOUNT ON;

    SELECT *
    FROM [dbo].[vw_EmployeesDetails]
    WHERE (@OnlyActive = 0 OR IsActive = 1)
    ORDER BY EmployeeID ASC;
END
GO




---------- ÌáÈ ãæÙÝ æÇÍÏ ÈÇáãÚÑøÝ
CREATE OR ALTER PROCEDURE [dbo].[sp_Employees_GetById]
    @EmployeeID INT
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        EmployeeID,
        FirstName,
        SecondName,
        ThirdName,
        LastName,
        JobTitle,
        Department,
        Phone,
        BaseSalary,
        HireDate,
        IsActive
    FROM [dbo].[Employees]
    WHERE EmployeeID = @EmployeeID;
END
GO



-- ÅÖÇÝÉ ãæÙÝ ÌÏíÏ
CREATE OR ALTER PROCEDURE [dbo].[sp_Employees_Insert]
    @FirstName     NVARCHAR(50),
    @SecondName    NVARCHAR(50),
    @ThirdName     NVARCHAR(50) = NULL,
    @LastName      NVARCHAR(50),
    @JobTitle      NVARCHAR(100),
    @Department    NVARCHAR(100),
    @Phone         VARCHAR(20),
    @BaseSalary    DECIMAL(18,2),
    @HireDate      DATE,
    @IsActive      BIT = 1,
    @NewEmployeeID INT OUTPUT
AS
BEGIN
    SET NOCOUNT ON;
    SET @NewEmployeeID = -1;

    BEGIN TRY
        IF dbo.fn_Employees_IsPhoneExistsForInsert(@Phone) = 1
        BEGIN
            RAISERROR(N'ÑÞã ÇáåÇÊÝ ãÓÌá áãæÙÝ ÂÎÑ Ýí ÇáäÙÇã.', 16, 1);
            RETURN;
        END

        INSERT INTO [dbo].[Employees]
        (
            FirstName, SecondName, ThirdName, LastName,
            JobTitle, Department, Phone, BaseSalary, HireDate, IsActive
        )
        VALUES
        (
            @FirstName,
            @SecondName,
            NULLIF(LTRIM(RTRIM(@ThirdName)), N''),
            @LastName,
            @JobTitle,
            @Department,
            @Phone,
            @BaseSalary,
            @HireDate,
            @IsActive
        );

        SET @NewEmployeeID = SCOPE_IDENTITY();
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0
            ROLLBACK TRANSACTION;
        THROW;
    END CATCH
END
GO

-- ÊÚÏíá ÈíÇäÇÊ ãæÙÝ
CREATE OR ALTER PROCEDURE [dbo].[sp_Employees_Update]
    @EmployeeID INT,
    @FirstName  NVARCHAR(50),
    @SecondName NVARCHAR(50),
    @ThirdName  NVARCHAR(50) = NULL,
    @LastName   NVARCHAR(50),
    @JobTitle   NVARCHAR(100),
    @Department NVARCHAR(100),
    @Phone      VARCHAR(20),
    @BaseSalary DECIMAL(18,2),
    @HireDate   DATE,
    @IsActive   BIT
AS
BEGIN
    SET NOCOUNT ON;

    BEGIN TRY
        IF dbo.fn_Employees_IsPhoneExistsForUpdate(@EmployeeID, @Phone) = 1
        BEGIN
            RAISERROR(N'ÑÞã ÇáåÇÊÝ ãÓÊÎÏã áãæÙÝ ÂÎÑ.', 16, 1);
            RETURN;
        END

        UPDATE [dbo].[Employees]
        SET FirstName  = @FirstName,
            SecondName = @SecondName,
            ThirdName  = NULLIF(LTRIM(RTRIM(@ThirdName)), N''),
            LastName   = @LastName,
            JobTitle   = @JobTitle,
            Department = @Department,
            Phone      = @Phone,
            BaseSalary = @BaseSalary,
            HireDate   = @HireDate,
            IsActive   = @IsActive
        WHERE EmployeeID = @EmployeeID;

        IF @IsActive = 0
        BEGIN
            UPDATE [dbo].[Users]
            SET IsActive = 0
            WHERE EmployeeID = @EmployeeID;
        END
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0
            ROLLBACK TRANSACTION;
        THROW;
    END CATCH
END
GO



-- ÍÐÝ Ãæ ÊÚØíá Âãä ááãæÙÝ
--scalare ÇÑÌÚäÇ ÓáßÊ áÐÇáß ÓäÊÚÇãá ãÚåÇ ÈÇ    output  åäÇ áã äÌÚ ÇáÏÇáå ÊÑÌÚ 
CREATE  PROCEDURE [dbo].[sp_Employees_Delete]
    @EmployeeID INT
AS
BEGIN
    SET NOCOUNT ON;

    BEGIN TRY
        DECLARE @Affected INT = 0;

        IF EXISTS (SELECT 1 FROM [dbo].[Users] WHERE EmployeeID = @EmployeeID)
           OR EXISTS (SELECT 1 FROM [dbo].[EmployeeTransactions] WHERE EmployeeID = @EmployeeID)
           OR EXISTS (SELECT 1 FROM [dbo].[BookingCollaterals] WHERE ReceivedByEmployeeID = @EmployeeID OR ReturnedByEmployeeID = @EmployeeID)
        BEGIN
            UPDATE [dbo].[Employees]
            SET IsActive = 0
            WHERE EmployeeID = @EmployeeID;

            SET @Affected = @@ROWCOUNT;

            UPDATE [dbo].[Users]
            SET IsActive = 0
            WHERE EmployeeID = @EmployeeID;
        END
        ELSE
        BEGIN
            DELETE FROM [dbo].[Employees]
            WHERE EmployeeID = @EmployeeID;

            SET @Affected = @@ROWCOUNT;
        END

        SET NOCOUNT OFF;
        SELECT @Affected AS RowsAffected;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0
            ROLLBACK TRANSACTION;
        THROW;
    END CATCH
END
GO




------------ users 
USE VenueMasterProDB;
GO

-- ÌáÈ ÌãíÚ ÇáãÓÊÎÏãíä (Ãæ ÇáäÔØíä ÝÞØ ÍÓÈ @OnlyActive)
CREATE OR ALTER PROCEDURE [dbo].[sp_Users_GetAll]
    @OnlyActive BIT = 0
AS
BEGIN
    SET NOCOUNT ON;

    SELECT *
    FROM [dbo].[vw_UsersDetails]
    WHERE (@OnlyActive = 0 OR IsActive = 1)
    ORDER BY UserID ASC;
END
GO

-- ÌáÈ ãÓÊÎÏã æÇÍÏ ÈÇáãÚÑøÝ
CREATE OR ALTER PROCEDURE [dbo].[sp_Users_GetById]
    @UserID INT
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        U.UserID,
        U.EmployeeID,
        dbo.fn_Employees_GetFullName(E.FirstName, E.SecondName, E.ThirdName, E.LastName) AS FullName,
        U.Username,
        U.PasswordHash,
        U.RoleID,
        R.RoleName,
        U.IsActive
    FROM [dbo].[Users] U
    INNER JOIN [dbo].[Employees] E ON U.EmployeeID = E.EmployeeID
    INNER JOIN [dbo].[Roles] R ON U.RoleID = R.RoleID
    WHERE U.UserID = @UserID;
END
GO

-- ÌáÈ ãÓÊÎÏã æÇÍÏ ÈÇÓã ÇáãÓÊÎÏã (áÊÓÌíá ÇáÏÎæá)
CREATE OR ALTER PROCEDURE [dbo].[sp_Users_GetByUsername]
    @Username VARCHAR(50)
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        U.UserID,
        U.EmployeeID,
        dbo.fn_Employees_GetFullName(E.FirstName, E.SecondName, E.ThirdName, E.LastName) AS FullName,
        U.Username,
        U.PasswordHash,
        U.RoleID,
        R.RoleName,
        U.IsActive
    FROM [dbo].[Users] U
    INNER JOIN [dbo].[Employees] E ON U.EmployeeID = E.EmployeeID
    INNER JOIN [dbo].[Roles] R ON U.RoleID = R.RoleID
    WHERE U.Username = @Username;
END
GO

-- ÅÖÇÝÉ ãÓÊÎÏã ÌÏíÏ
CREATE OR ALTER PROCEDURE [dbo].[sp_Users_Insert]
    @EmployeeID   INT,
    @Username     VARCHAR(50),
    @PasswordHash VARCHAR(255),
    @RoleID       INT,
    @IsActive     BIT = 1,
    @NewUserID    INT OUTPUT
AS
BEGIN
    SET NOCOUNT ON;
    SET @NewUserID = -1;

    BEGIN TRY
        IF NOT EXISTS (SELECT 1 FROM [dbo].[Employees] WHERE EmployeeID = @EmployeeID)
        BEGIN
            RAISERROR(N'ÇáãæÙÝ ÇáãÍÏÏ ÛíÑ ãæÌæÏ.', 16, 1);
            RETURN;
        END

        IF dbo.fn_Users_IsEmployeeLinkedForInsert(@EmployeeID) = 1
        BEGIN
            RAISERROR(N'åÐÇ ÇáãæÙÝ ãÑÊÈØ ÈÍÓÇÈ ãÓÊÎÏã ãÓÈÞÇð.', 16, 1);
            RETURN;
        END

        IF dbo.fn_Users_IsUsernameExistsForInsert(@Username) = 1
        BEGIN
            RAISERROR(N'ÇÓã ÇáãÓÊÎÏã ãÓÌá ãÓÈÞÇð Ýí ÇáäÙÇã.', 16, 1);
            RETURN;
        END

        IF NOT EXISTS (SELECT 1 FROM [dbo].[Roles] WHERE RoleID = @RoleID)
        BEGIN
            RAISERROR(N'ÇáÏæÑ ÇáæÙíÝí ÇáãÍÏÏ ÛíÑ ãæÌæÏ.', 16, 1);
            RETURN;
        END

        INSERT INTO [dbo].[Users] (EmployeeID, Username, PasswordHash, RoleID, IsActive)
        VALUES (@EmployeeID, @Username, @PasswordHash, @RoleID, @IsActive);

        SET @NewUserID = SCOPE_IDENTITY();
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0
            ROLLBACK TRANSACTION;
        THROW;
    END CATCH
END
GO

-- ÊÚÏíá ÈíÇäÇÊ ãÓÊÎÏã
CREATE OR ALTER PROCEDURE [dbo].[sp_Users_Update]
    @UserID       INT,
    @EmployeeID   INT,
    @Username     VARCHAR(50),
    @PasswordHash VARCHAR(255) = NULL,
    @RoleID       INT,
    @IsActive     BIT
AS
BEGIN
    SET NOCOUNT ON;

    BEGIN TRY
        IF NOT EXISTS (SELECT 1 FROM [dbo].[Employees] WHERE EmployeeID = @EmployeeID)
        BEGIN
            RAISERROR(N'ÇáãæÙÝ ÇáãÍÏÏ ÛíÑ ãæÌæÏ.', 16, 1);
            RETURN;
        END

        IF dbo.fn_Users_IsEmployeeLinkedForUpdate(@UserID, @EmployeeID) = 1
        BEGIN
            RAISERROR(N'åÐÇ ÇáãæÙÝ ãÑÊÈØ ÈÍÓÇÈ ãÓÊÎÏã ÂÎÑ.', 16, 1);
            RETURN;
        END

        IF dbo.fn_Users_IsUsernameExistsForUpdate(@UserID, @Username) = 1
        BEGIN
            RAISERROR(N'ÇÓã ÇáãÓÊÎÏã ãÓÊÎÏã áÍÓÇÈ ÂÎÑ.', 16, 1);
            RETURN;
        END

        IF NOT EXISTS (SELECT 1 FROM [dbo].[Roles] WHERE RoleID = @RoleID)
        BEGIN
            RAISERROR(N'ÇáÏæÑ ÇáæÙíÝí ÇáãÍÏÏ ÛíÑ ãæÌæÏ.', 16, 1);
            RETURN;
        END

        UPDATE [dbo].[Users]
        SET EmployeeID   = @EmployeeID,
            Username     = @Username,
            PasswordHash = CASE
                             WHEN @PasswordHash IS NULL OR LTRIM(RTRIM(@PasswordHash)) = '' THEN PasswordHash
                             ELSE @PasswordHash
                           END,
            RoleID       = @RoleID,
            IsActive     = @IsActive
        WHERE UserID = @UserID;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0
            ROLLBACK TRANSACTION;
        THROW;
    END CATCH
END
GO

-- ÍÐÝ ãÓÊÎÏã
CREATE OR ALTER PROCEDURE [dbo].[sp_Users_Delete]
    @UserID INT
AS
BEGIN
    SET NOCOUNT ON;

    BEGIN TRY
        DELETE FROM [dbo].[Users]
        WHERE UserID = @UserID;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0
            ROLLBACK TRANSACTION;
        THROW;
    END CATCH
END
GO



--
USE VenueMasterProDB;
GO

CREATE OR ALTER PROCEDURE [dbo].[sp_Employees_GetAvailableForUser]
    @IncludeEmployeeID INT = -1
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        E.EmployeeID,
        dbo.fn_Employees_GetFullName(E.FirstName, E.SecondName, E.ThirdName, E.LastName) AS FullName,
        E.JobTitle,
        E.Department
    FROM [dbo].[Employees] E
    WHERE E.IsActive = 1
      AND (
            NOT EXISTS (SELECT 1 FROM [dbo].[Users] U WHERE U.EmployeeID = E.EmployeeID)
            OR E.EmployeeID = @IncludeEmployeeID
          )
    ORDER BY FullName ASC;
END
GO





USE [VenueMasterProDB];
GO

-- ÌáÈ ÌãíÚ ÇáÚãáÇÁ
CREATE OR ALTER PROCEDURE [dbo].[sp_Customers_GetAll]
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        CustomerID,
        FirstName,
        SecondName,
        ThirdName,
        LastName,
        FullName,
        IdentityNumber,
        Phone,
        Address,
        CreatedDate,
        BookingsCount
    FROM [dbo].[vw_CustomersDetails]
    ORDER BY CustomerID DESC;
END
GO


-- ÌáÈ ÈíÇäÇÊ Úãíá ÍÓÈ ÇáãÚÑÝ
CREATE OR ALTER PROCEDURE [dbo].[sp_Customers_GetByID]
    @CustomerID INT
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        CustomerID,
        FirstName,
        SecondName,
        ThirdName,
        LastName,
        [dbo].[fn_Customers_GetFullName](FirstName, SecondName, ThirdName, LastName) AS FullName,
        IdentityNumber,
        Phone,
        Address,
        CreatedDate
    FROM [dbo].[Customers]
    WHERE CustomerID = @CustomerID;
END
GO

-- ÅÖÇÝÉ Úãíá ÌÏíÏ
CREATE OR ALTER PROCEDURE [dbo].[sp_Customers_Insert]
    @FirstName       NVARCHAR(50),
    @SecondName      NVARCHAR(50),
    @ThirdName       NVARCHAR(50) = NULL,
    @LastName        NVARCHAR(50),
    @IdentityNumber  VARCHAR(50) = NULL,
    @Phone           VARCHAR(20),
    @Address         NVARCHAR(255) = NULL,
    @NewCustomerID   INT OUTPUT
AS
BEGIN
    SET NOCOUNT ON;
    SET @NewCustomerID = -1;

    BEGIN TRY
        SET @ThirdName = NULLIF(LTRIM(RTRIM(@ThirdName)), N'');
        SET @IdentityNumber = NULLIF(LTRIM(RTRIM(@IdentityNumber)), '');
        SET @Address = NULLIF(LTRIM(RTRIM(@Address)), N'');

        IF [dbo].[fn_Customers_IsIdentityExistsForInsert](@IdentityNumber) = 1
        BEGIN
            RAISERROR(N'ÑÞã ÇáåæíÉ ãÓÌá áÚãíá ÂÎÑ ãÓÈÞÇð.', 16, 1);
            RETURN;
        END

        IF [dbo].[fn_Customers_IsPhoneExistsForInsert](@Phone) = 1
        BEGIN
            RAISERROR(N'ÑÞã ÇáåÇÊÝ ãÓÌá áÚãíá ÂÎÑ ãÓÈÞÇð.', 16, 1);
            RETURN;
        END

        INSERT INTO [dbo].[Customers]
            (FirstName, SecondName, ThirdName, LastName, IdentityNumber, Phone, Address)
        VALUES
            (@FirstName, @SecondName, @ThirdName, @LastName, @IdentityNumber, @Phone, @Address);

        SET @NewCustomerID = SCOPE_IDENTITY();
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0
            ROLLBACK TRANSACTION;
        THROW;
    END CATCH
END
GO


-- ÊÚÏíá ÈíÇäÇÊ Úãíá
CREATE OR ALTER PROCEDURE [dbo].[sp_Customers_Update]
    @CustomerID      INT,
    @FirstName       NVARCHAR(50),
    @SecondName      NVARCHAR(50),
    @ThirdName       NVARCHAR(50) = NULL,
    @LastName        NVARCHAR(50),
    @IdentityNumber  VARCHAR(50) = NULL,
    @Phone           VARCHAR(20),
    @Address         NVARCHAR(255) = NULL
AS
BEGIN
    SET NOCOUNT ON;

    BEGIN TRY
        IF NOT EXISTS (SELECT 1 FROM [dbo].[Customers] WHERE CustomerID = @CustomerID)
        BEGIN
            RAISERROR(N'ÇáÚãíá ÇáãÍÏÏ ÛíÑ ãæÌæÏ.', 16, 1);
            RETURN;
        END

        SET @ThirdName = NULLIF(LTRIM(RTRIM(@ThirdName)), N'');
        SET @IdentityNumber = NULLIF(LTRIM(RTRIM(@IdentityNumber)), '');
        SET @Address = NULLIF(LTRIM(RTRIM(@Address)), N'');

        IF [dbo].[fn_Customers_IsIdentityExistsForUpdate](@CustomerID, @IdentityNumber) = 1
        BEGIN
            RAISERROR(N'ÑÞã ÇáåæíÉ ãÓÌá áÚãíá ÂÎÑ.', 16, 1);
            RETURN;
        END

        IF [dbo].[fn_Customers_IsPhoneExistsForUpdate](@CustomerID, @Phone) = 1
        BEGIN
            RAISERROR(N'ÑÞã ÇáåÇÊÝ ãÓÌá áÚãíá ÂÎÑ.', 16, 1);
            RETURN;
        END

        UPDATE [dbo].[Customers]
        SET FirstName      = @FirstName,
            SecondName     = @SecondName,
            ThirdName      = @ThirdName,
            LastName       = @LastName,
            IdentityNumber = @IdentityNumber,
            Phone          = @Phone,
            Address        = @Address
        WHERE CustomerID = @CustomerID;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0
            ROLLBACK TRANSACTION;
        THROW;
    END CATCH
END
GO



-- ÍÐÝ Úãíá (íãäÚ ÇáÍÐÝ ÅÐÇ ßÇä ãÑÊÈØÇð ÈÍÌæÒÇÊ)CREATE OR ALTER PROCEDURE [dbo].[sp_Customers_Delete]
   CREATE OR ALTER PROCEDURE [dbo].[sp_Customers_Delete]
    @CustomerID INT
AS
BEGIN
    SET NOCOUNT ON;

    BEGIN TRY
        IF EXISTS (SELECT 1 FROM [dbo].[Bookings] WHERE CustomerID = @CustomerID)
        BEGIN
            RAISERROR(N'áÇ íãßä ÍÐÝ ÇáÚãíá áÇÑÊÈÇØå ÈÍÌæÒÇÊ Ýí ÇáäÙÇã.', 16, 1);
            RETURN;
        END

        DELETE FROM [dbo].[Customers]
        WHERE CustomerID = @CustomerID;

        SELECT @@ROWCOUNT AS RowsAffected;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0
            ROLLBACK TRANSACTION;
        THROW;
    END CATCH
END
GO