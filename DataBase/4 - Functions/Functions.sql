
----------Persmissions 

-- √. œ«·… «· Õﬁﬁ ⁄‰œ «·≈÷«›… «·ÃœÌœ…
CREATE FUNCTION dbo.fn_Permissions_IsExistsForInsert
(
    @PermissionCode NVARCHAR(100),
    @PermissionName NVARCHAR(100)
)
RETURNS BIT
AS
BEGIN
    IF EXISTS (SELECT 1 FROM Permissions WHERE PermissionCode = @PermissionCode OR PermissionName = @PermissionName)
        RETURN 1;
    RETURN 0;
END;
GO

-- ». œ«·… «· Õﬁﬁ ⁄‰œ «· ÕœÌÀ ( ” À‰Ì «·”Ã· «·Õ«·Ì ·ﬂÌ ·«  ⁄ —÷ ⁄·Ï  ⁄œÌ· ‰›” «·’·«ÕÌ…)
CREATE FUNCTION dbo.fn_Permissions_IsExistsForUpdate
(
    @PermissionID INT,
    @PermissionCode NVARCHAR(100),
    @PermissionName NVARCHAR(100)
)
RETURNS BIT
AS
BEGIN
    IF EXISTS (
        SELECT 1 FROM Permissions 
        WHERE (PermissionCode = @PermissionCode OR PermissionName = @PermissionName)
          AND PermissionID <> @PermissionID
    )
        RETURN 1;
    RETURN 0;
END;
GO



----------------------


-- roles and rolesPermission tables 

-- 1. Scalar Function ·· Õﬁﬁ „‰ «„ ·«ﬂ «·œÊ— ·’·«ÕÌ… „⁄Ì‰…
CREATE OR ALTER FUNCTION [dbo].[fn_RoleHasPermission]
(
    @RoleID INT,
    @PermissionCode VARCHAR(100)
)
RETURNS BIT
AS
BEGIN
    DECLARE @HasPerm BIT = 0;

    IF EXISTS (
        SELECT 1
        FROM [dbo].[RolePermissions] RP
        INNER JOIN [dbo].[Permissions] P ON RP.PermissionID = P.PermissionID
        INNER JOIN [dbo].[Roles] R ON RP.RoleID = R.RoleID
        WHERE RP.RoleID = @RoleID
          AND P.PermissionCode = @PermissionCode
          AND P.IsActive = 1
          AND R.IsActive = 1
    )
        SET @HasPerm = 1;

    RETURN @HasPerm;
END
GO




--------------Employees
-- œ«·… «· Õﬁﬁ „‰  ﬂ—«— —ﬁ„ «·Â« › ⁄‰œ «·≈÷«›…
CREATE OR ALTER FUNCTION [dbo].[fn_Employees_IsPhoneExistsForInsert]
(
    @Phone VARCHAR(20)
)
RETURNS BIT
AS
BEGIN
    IF EXISTS (SELECT 1 FROM [dbo].[Employees] WHERE Phone = @Phone)
        RETURN 1;

    RETURN 0;
END
GO



-- œ«·… «· Õﬁﬁ „‰  ﬂ—«— —ﬁ„ «·Â« › ⁄‰œ «· ⁄œÌ·
CREATE OR ALTER FUNCTION [dbo].[fn_Employees_IsPhoneExistsForUpdate]
(
    @EmployeeID INT,
    @Phone      VARCHAR(20)
)
RETURNS BIT
AS
BEGIN
    IF EXISTS (SELECT 1 FROM [dbo].[Employees] WHERE Phone = @Phone AND EmployeeID <> @EmployeeID)
        RETURN 1;

    RETURN 0;
END
GO

-- œ«·…  Ã„Ì⁄ «·«”„ «·ﬂ«„· ··„ÊŸ›
CREATE OR ALTER FUNCTION [dbo].[fn_Employees_GetFullName]
(
    @FirstName  NVARCHAR(50),
    @SecondName NVARCHAR(50),
    @ThirdName  NVARCHAR(50),
    @LastName   NVARCHAR(50)
)
RETURNS NVARCHAR(220)
AS
BEGIN
    RETURN LTRIM(RTRIM(
        CONCAT_WS(
            N' ',
            NULLIF(LTRIM(RTRIM(@FirstName)), N''),
            NULLIF(LTRIM(RTRIM(@SecondName)), N''),
            NULLIF(LTRIM(RTRIM(@ThirdName)), N''),
            NULLIF(LTRIM(RTRIM(@LastName)), N'')
        )
    ));
END
GO





---------- users 

-- «· Õﬁﬁ „‰  ﬂ—«— «”„ «·„” Œœ„ ⁄‰œ «·≈÷«›…
CREATE OR ALTER FUNCTION [dbo].[fn_Users_IsUsernameExistsForInsert]
(
    @Username VARCHAR(50)
)
RETURNS BIT
AS
BEGIN
    IF EXISTS (SELECT 1 FROM [dbo].[Users] WHERE Username = @Username)
        RETURN 1;

    RETURN 0;
END
GO


-- «· Õﬁﬁ „‰ √‰ «·„ÊŸ› ·Ì” „— »ÿ« »Õ”«» „” Œœ„ ¬Œ— ⁄‰œ «·≈÷«›…
CREATE OR ALTER FUNCTION [dbo].[fn_Users_IsEmployeeLinkedForInsert]
(
    @EmployeeID INT
)
RETURNS BIT
AS
BEGIN
    IF EXISTS (SELECT 1 FROM [dbo].[Users] WHERE EmployeeID = @EmployeeID)
        RETURN 1;

    RETURN 0;
END
GO




-- «· Õﬁﬁ „‰ √‰ «·„ÊŸ› ·Ì” „— »ÿ« »Õ”«» „” Œœ„ ¬Œ— ⁄‰œ «· ⁄œÌ·
CREATE OR ALTER FUNCTION [dbo].[fn_Users_IsEmployeeLinkedForUpdate]
(
    @UserID     INT,
    @EmployeeID INT
)
RETURNS BIT
AS
BEGIN
    IF EXISTS (SELECT 1 FROM [dbo].[Users] WHERE EmployeeID = @EmployeeID AND UserID <> @UserID)
        RETURN 1;

    RETURN 0;
END
GO


-- 
CREATE OR ALTER FUNCTION [dbo].[fn_Users_IsUsernameExistsForUpdate]
(
    @UserID   INT,
    @Username VARCHAR(50)
)
RETURNS BIT
AS
BEGIN
    IF EXISTS (
        SELECT 1
        FROM [dbo].[Users]
        WHERE Username = @Username
          AND UserID <> @UserID
    )
        RETURN 1;

    RETURN 0;
END
GO



----------- customers 
USE [VenueMasterProDB];
GO

--  Ã„Ì⁄ «·«”„ «·ﬂ«„· ··⁄„Ì·
CREATE OR ALTER FUNCTION [dbo].[fn_Customers_GetFullName]
(
    @FirstName  NVARCHAR(50),
    @SecondName NVARCHAR(50),
    @ThirdName  NVARCHAR(50),
    @LastName   NVARCHAR(50)
)
RETURNS NVARCHAR(210)
AS
BEGIN
    RETURN LTRIM(RTRIM(
        CONCAT_WS(
            N' ',
            NULLIF(LTRIM(RTRIM(@FirstName)), N''),
            NULLIF(LTRIM(RTRIM(@SecondName)), N''),
            NULLIF(LTRIM(RTRIM(@ThirdName)), N''),
            NULLIF(LTRIM(RTRIM(@LastName)), N'')
        )
	));  
END
GO

-- «· Õﬁﬁ „‰  ﬂ—«— —ﬁ„ «·ÂÊÌ… ⁄‰œ «·≈÷«›…
CREATE OR ALTER FUNCTION [dbo].[fn_Customers_IsIdentityExistsForInsert]
(
    @IdentityNumber VARCHAR(50)
)
RETURNS BIT
AS
BEGIN
    IF @IdentityNumber IS NULL OR LTRIM(RTRIM(@IdentityNumber)) = ''
        RETURN 0;

    IF EXISTS (SELECT 1 FROM [dbo].[Customers] WHERE IdentityNumber = @IdentityNumber)
        RETURN 1;

    RETURN 0;
END
GO

-- «· Õﬁﬁ „‰  ﬂ—«— —ﬁ„ «·ÂÊÌ… ⁄‰œ «· ⁄œÌ·
CREATE OR ALTER FUNCTION [dbo].[fn_Customers_IsIdentityExistsForUpdate]
(
    @CustomerID     INT,
    @IdentityNumber VARCHAR(50)
)
RETURNS BIT
AS
BEGIN
    IF @IdentityNumber IS NULL OR LTRIM(RTRIM(@IdentityNumber)) = ''
        RETURN 0;

    IF EXISTS (
        SELECT 1
        FROM [dbo].[Customers]
        WHERE IdentityNumber = @IdentityNumber
          AND CustomerID <> @CustomerID  -- «” »⁄œ ”Ã· «·⁄„Ì· «·–Ì ‰ﬁÊ„ » ⁄œÌ·Â Õ«·Ì«
    )
        RETURN 1;

    RETURN 0;
END
GO

-- «· Õﬁﬁ „‰  ﬂ—«— —ﬁ„ «·Â« › ⁄‰œ «·≈÷«›…
CREATE OR ALTER FUNCTION [dbo].[fn_Customers_IsPhoneExistsForInsert]
(
    @Phone VARCHAR(20)
)
RETURNS BIT
AS
BEGIN
    IF EXISTS (SELECT 1 FROM [dbo].[Customers] WHERE Phone = @Phone)
        RETURN 1;

    RETURN 0;
END
GO

-- «· Õﬁﬁ „‰  ﬂ—«— —ﬁ„ «·Â« › ⁄‰œ «· ⁄œÌ·
CREATE OR ALTER FUNCTION [dbo].[fn_Customers_IsPhoneExistsForUpdate]
(
    @CustomerID INT,
    @Phone      VARCHAR(20)
)
RETURNS BIT
AS
BEGIN
    IF EXISTS (
        SELECT 1
        FROM [dbo].[Customers]
        WHERE Phone = @Phone
          AND CustomerID <> @CustomerID
    )
        RETURN 1;

    RETURN 0;
END
GO


