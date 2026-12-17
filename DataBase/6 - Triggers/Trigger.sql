CREATE TRIGGER trg_Permissions_Audit
ON Permissions
AFTER INSERT, UPDATE
AS
BEGIN
    SET NOCOUNT ON;
    
    --  ”ÃÌ· «·≈÷«›…  ·ﬁ«∆Ì«
    IF EXISTS (SELECT 1 FROM inserted) AND NOT EXISTS (SELECT 1 FROM deleted)
    BEGIN
        INSERT INTO AuditLogs (UserID, TableName, RecordID, ActionType, NewValues, Notes)
        SELECT 1, 'Permissions', CAST(i.PermissionID AS NVARCHAR(100)), 'INSERT',
               CONCAT('Name: ', i.PermissionName, ' | Code: ', i.PermissionCode),
               N'≈÷«›… ’·«ÕÌ… ÃœÌœ…'
        FROM inserted i;
    END

    --  ”ÃÌ· «· ⁄œÌ·  ·ﬁ«∆Ì«
    IF EXISTS (SELECT 1 FROM inserted) AND EXISTS (SELECT 1 FROM deleted)
    BEGIN
        INSERT INTO AuditLogs (UserID, TableName, RecordID, ActionType, OldValues, NewValues, Notes)
        SELECT 1, 'Permissions', CAST(i.PermissionID AS NVARCHAR(100)), 'UPDATE',
               CONCAT('Name: ', d.PermissionName, ' | Code: ', d.PermissionCode),
               CONCAT('Name: ', i.PermissionName, ' | Code: ', i.PermissionCode),
               N' ⁄œÌ· »Ì«‰«  ’·«ÕÌ…'
        FROM inserted i
        INNER JOIN deleted d ON i.PermissionID = d.PermissionID;
    END
END;
GO




-- 3. Trigger «· œﬁÌﬁ «·√„‰Ì ⁄·Ï ÃœÊ· Roles
CREATE OR ALTER TRIGGER [dbo].[trg_Roles_Audit]
ON [dbo].[Roles]
AFTER INSERT, UPDATE, DELETE
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @CurrentUserID INT = ISNULL(TRY_CAST(SESSION_CONTEXT(N'CurrentUserID') AS INT), 1);

    IF NOT EXISTS (SELECT 1 FROM [dbo].[Users] WHERE UserID = @CurrentUserID)
        RETURN;

    IF EXISTS (SELECT * FROM inserted) AND EXISTS (SELECT * FROM deleted)
    BEGIN
        INSERT INTO [dbo].[AuditLogs] (UserID, TableName, RecordID, ActionType, OldValues, NewValues)
        SELECT 
            @CurrentUserID, 'Roles', CAST(i.RoleID AS VARCHAR(100)), 'UPDATE',
            CONCAT(N'RoleName: ', d.RoleName, N' | IsActive: ', d.IsActive),
            CONCAT(N'RoleName: ', i.RoleName, N' | IsActive: ', i.IsActive)
        FROM inserted i
        INNER JOIN deleted d ON i.RoleID = d.RoleID;
    END
    ELSE IF EXISTS (SELECT * FROM inserted)
    BEGIN
        INSERT INTO [dbo].[AuditLogs] (UserID, TableName, RecordID, ActionType, NewValues)
        SELECT 
            @CurrentUserID, 'Roles', CAST(RoleID AS VARCHAR(100)), 'INSERT',
            CONCAT(N'RoleName: ', RoleName, N' | IsActive: ', IsActive)
        FROM inserted;
    END
    ELSE
    BEGIN
        INSERT INTO [dbo].[AuditLogs] (UserID, TableName, RecordID, ActionType, OldValues)
        SELECT 
            @CurrentUserID, 'Roles', CAST(RoleID AS VARCHAR(100)), 'DELETE',
            CONCAT(N'RoleName: ', RoleName)
        FROM deleted;
    END
END
GO

-- 4. Trigger «· œﬁÌﬁ «·√„‰Ì ⁄·Ï ÃœÊ· RolePermissions
CREATE OR ALTER TRIGGER [dbo].[trg_RolePermissions_Audit]
ON [dbo].[RolePermissions]
AFTER INSERT, DELETE
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @CurrentUserID INT = ISNULL(TRY_CAST(SESSION_CONTEXT(N'CurrentUserID') AS INT), 1);

    IF NOT EXISTS (SELECT 1 FROM [dbo].[Users] WHERE UserID = @CurrentUserID)
        RETURN;

    IF EXISTS (SELECT * FROM inserted)
    BEGIN
        INSERT INTO [dbo].[AuditLogs] (UserID, TableName, RecordID, ActionType, NewValues)
        SELECT 
            @CurrentUserID, 'RolePermissions', CAST(RolePermissionID AS VARCHAR(100)), 'INSERT',
            CONCAT(N'RoleID: ', RoleID, N' | PermissionID: ', PermissionID)
        FROM inserted;
    END

    IF EXISTS (SELECT * FROM deleted)
    BEGIN
        INSERT INTO [dbo].[AuditLogs] (UserID, TableName, RecordID, ActionType, OldValues)
        SELECT 
            @CurrentUserID, 'RolePermissions', CAST(RolePermissionID AS VARCHAR(100)), 'DELETE',
            CONCAT(N'RoleID: ', RoleID, N' | PermissionID: ', PermissionID)
        FROM deleted;
    END
END
GO





------------------ employees 



CREATE OR ALTER TRIGGER [dbo].[trg_Employees_DeactivateLinkedUser]
ON [dbo].[Employees]
AFTER UPDATE
AS
BEGIN
    SET NOCOUNT ON;

    IF NOT UPDATE(IsActive)
        RETURN;

    UPDATE U
    SET U.IsActive = 0
    FROM [dbo].[Users] U
    INNER JOIN inserted I ON U.EmployeeID = I.EmployeeID
    INNER JOIN deleted D  ON I.EmployeeID = D.EmployeeID
    WHERE D.IsActive = 1
      AND I.IsActive = 0;
END
GO



-- ÌÃ» «‰ «⁄œ· «Ê·« «·œ« « «ﬂ““ Ê«÷Ì› «·ﬂ—‰  ÌÊ“—
-- =============================================
-- 1.  —Ìﬁ— ≈÷«›… „ÊŸ› (ÌÃ·» —ﬁ„ «·„” Œœ„ „‰ «·Ã·”…)
-- =============================================
CREATE OR ALTER TRIGGER [dbo].[trg_Employees_AfterInsert]
ON [dbo].[Employees]
AFTER INSERT
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @CurrentUserID INT = ISNULL(TRY_CAST(SESSION_CONTEXT(N'CurrentUserID') AS INT), 1);

    INSERT INTO [dbo].[AuditLogs]
        (UserID, TableName, RecordID, ActionType, OldValues, NewValues, Notes)
    SELECT
        @CurrentUserID,
        'Employees',
        CAST(I.EmployeeID AS VARCHAR(100)),
        'INSERT',
        NULL,
        N'«·«”„: ' + I.FirstName + N' ' + I.SecondName + N' ' + I.LastName +
        N' | «·ﬁ”„: ' + I.Department +
        N' | «·—« »: ' + CAST(I.BaseSalary AS NVARCHAR(50)),
        N' „  ≈÷«›… „ÊŸ› ÃœÌœ'
    FROM inserted I;
END
GO

-- =============================================
-- 2.  —Ìﬁ—  ⁄œÌ· „ÊŸ› (ÌÃ·» —ﬁ„ «·„” Œœ„ „‰ «·Ã·”…)
-- =============================================
CREATE OR ALTER TRIGGER [dbo].[trg_Employees_AfterUpdate]
ON [dbo].[Employees]
AFTER UPDATE
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @CurrentUserID INT = ISNULL(TRY_CAST(SESSION_CONTEXT(N'CurrentUserID') AS INT), 1);

    INSERT INTO [dbo].[AuditLogs]
        (UserID, TableName, RecordID, ActionType, OldValues, NewValues, Notes)
    SELECT
        @CurrentUserID,
        'Employees',
        CAST(I.EmployeeID AS VARCHAR(100)),
        'UPDATE',
        N'«·«”„: ' + D.FirstName + N' ' + D.SecondName + N' ' + D.LastName +
        N' | «·ﬁ”„: ' + D.Department +
        N' | «·—« »: ' + CAST(D.BaseSalary AS NVARCHAR(50)) +
        N' | ‰‘ÿ: ' + CAST(D.IsActive AS NVARCHAR(5)),
        N'«·«”„: ' + I.FirstName + N' ' + I.SecondName + N' ' + I.LastName +
        N' | «·ﬁ”„: ' + I.Department +
        N' | «·—« »: ' + CAST(I.BaseSalary AS NVARCHAR(50)) +
        N' | ‰‘ÿ: ' + CAST(I.IsActive AS NVARCHAR(5)),
        N' „  ⁄œÌ· »Ì«‰«  «·„ÊŸ›'
    FROM inserted I
    INNER JOIN deleted D ON I.EmployeeID = D.EmployeeID;

    --  ⁄ÿÌ· Õ”«» «·„” Œœ„ «·„— »ÿ ≈–« √’»Õ «·„ÊŸ› €Ì— ‰‘ÿ
    UPDATE U
    SET U.IsActive = 0
    FROM [dbo].[Users] U
    INNER JOIN inserted I ON U.EmployeeID = I.EmployeeID
    INNER JOIN deleted D  ON I.EmployeeID = D.EmployeeID
    WHERE D.IsActive = 1 AND I.IsActive = 0;
END
GO

-- =============================================
-- 3.  —Ìﬁ— Õ–› „ÊŸ› (ÌÃ·» —ﬁ„ «·„” Œœ„ „‰ «·Ã·”…)
-- =============================================
CREATE OR ALTER TRIGGER [dbo].[trg_Employees_AfterDelete]
ON [dbo].[Employees]
AFTER DELETE
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @CurrentUserID INT = ISNULL(TRY_CAST(SESSION_CONTEXT(N'CurrentUserID') AS INT), 1);

    INSERT INTO [dbo].[AuditLogs]
        (UserID, TableName, RecordID, ActionType, OldValues, NewValues, Notes)
    SELECT
        @CurrentUserID,
        'Employees',
        CAST(D.EmployeeID AS VARCHAR(100)),
        'DELETE',
        N'«·«”„: ' + D.FirstName + N' ' + D.SecondName + N' ' + D.LastName +
        N' | «·ﬁ”„: ' + D.Department +
        N' | «·Â« ›: ' + D.Phone,
        NULL,
        N' „ Õ–› ”Ã· «·„ÊŸ›'
    FROM deleted D;
END
GO




-----------------
USE VenueMasterProDB;
GO

-- =============================================
-- 1.  —Ìﬁ—  ”ÃÌ· ≈÷«›… „” Œœ„ ÃœÌœ
-- =============================================
CREATE OR ALTER TRIGGER [dbo].[trg_Users_AfterInsert]
ON [dbo].[Users]
AFTER INSERT
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @CurrentUserID INT = ISNULL(TRY_CAST(SESSION_CONTEXT(N'CurrentUserID') AS INT), 1);

    INSERT INTO [dbo].[AuditLogs]
        (UserID, TableName, RecordID, ActionType, OldValues, NewValues, Notes)
    SELECT
        @CurrentUserID,
        'Users',
        CAST(I.UserID AS VARCHAR(100)),
        'INSERT',
        NULL,
        N'«”„ «·„” Œœ„: ' + I.Username +
        N' | —ﬁ„ «·„ÊŸ›: ' + CAST(I.EmployeeID AS NVARCHAR(20)) +
        N' | —ﬁ„ «·œÊ—: ' + CAST(I.RoleID AS NVARCHAR(20)) +
        N' | ‰‘ÿ: ' + CAST(I.IsActive AS NVARCHAR(5)),
        N' „  ≈÷«›… Õ”«» „” Œœ„ ÃœÌœ'
    FROM inserted I;
END
GO

-- =============================================
-- 2.  —Ìﬁ—  ”ÃÌ·  ⁄œÌ· »Ì«‰«  „” Œœ„
-- =============================================
CREATE OR ALTER TRIGGER [dbo].[trg_Users_AfterUpdate]
ON [dbo].[Users]
AFTER UPDATE
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @CurrentUserID INT = ISNULL(TRY_CAST(SESSION_CONTEXT(N'CurrentUserID') AS INT), 1);

    INSERT INTO [dbo].[AuditLogs]
        (UserID, TableName, RecordID, ActionType, OldValues, NewValues, Notes)
    SELECT
        @CurrentUserID,
        'Users',
        CAST(I.UserID AS VARCHAR(100)),
        'UPDATE',
        N'«”„ «·„” Œœ„: ' + D.Username +
        N' | —ﬁ„ «·„ÊŸ›: ' + CAST(D.EmployeeID AS NVARCHAR(20)) +
        N' | —ﬁ„ «·œÊ—: ' + CAST(D.RoleID AS NVARCHAR(20)) +
        N' | ‰‘ÿ: ' + CAST(D.IsActive AS NVARCHAR(5)),
        N'«”„ «·„” Œœ„: ' + I.Username +
        N' | —ﬁ„ «·„ÊŸ›: ' + CAST(I.EmployeeID AS NVARCHAR(20)) +
        N' | —ﬁ„ «·œÊ—: ' + CAST(I.RoleID AS NVARCHAR(20)) +
        N' | ‰‘ÿ: ' + CAST(I.IsActive AS NVARCHAR(5)) +
        CASE WHEN D.PasswordHash <> I.PasswordHash THEN N' | ( „  €ÌÌ— ﬂ·„… «·„—Ê—)' ELSE N'' END,
        N' „  ⁄œÌ· »Ì«‰«  «·„” Œœ„'
    FROM inserted I
    INNER JOIN deleted D ON I.UserID = D.UserID;
END
GO

-- =============================================
-- 3.  —Ìﬁ—  ”ÃÌ· Õ–› „” Œœ„
-- =============================================
CREATE OR ALTER TRIGGER [dbo].[trg_Users_AfterDelete]
ON [dbo].[Users]
AFTER DELETE
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @CurrentUserID INT = ISNULL(TRY_CAST(SESSION_CONTEXT(N'CurrentUserID') AS INT), 1);

    INSERT INTO [dbo].[AuditLogs]
        (UserID, TableName, RecordID, ActionType, OldValues, NewValues, Notes)
    SELECT
        @CurrentUserID,
        'Users',
        CAST(D.UserID AS VARCHAR(100)),
        'DELETE',
        N'«”„ «·„” Œœ„: ' + D.Username +
        N' | —ﬁ„ «·„ÊŸ›: ' + CAST(D.EmployeeID AS NVARCHAR(20)) +
        N' | —ﬁ„ «·œÊ—: ' + CAST(D.RoleID AS NVARCHAR(20)),
        NULL,
        N' „ Õ–› Õ”«» «·„” Œœ„'
    FROM deleted D;
END
GO





--- customers 


USE [VenueMasterProDB];
GO

--  ”ÃÌ· ≈÷«›… ⁄„Ì· ÃœÌœ
CREATE OR ALTER TRIGGER [dbo].[trg_Customers_AfterInsert]
ON [dbo].[Customers]
AFTER INSERT
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @CurrentUserID INT = ISNULL(TRY_CAST(SESSION_CONTEXT(N'CurrentUserID') AS INT), 1);

    INSERT INTO [dbo].[AuditLogs]
        (UserID, TableName, RecordID, ActionType, OldValues, NewValues, Notes)
    SELECT
        @CurrentUserID,
        'Customers',
        CAST(I.CustomerID AS VARCHAR(100)),
        'INSERT',
        NULL,
        N'«·«”„: ' + [dbo].[fn_Customers_GetFullName](I.FirstName, I.SecondName, I.ThirdName, I.LastName) +
        N' | «·Â« ›: ' + CAST(I.Phone AS NVARCHAR(30)) +
        N' | «·ÂÊÌ…: ' + ISNULL(CAST(I.IdentityNumber AS NVARCHAR(50)), N'€Ì— „Õœœ') +
        N' | «·⁄‰Ê«‰: ' + ISNULL(I.Address, N'€Ì— „Õœœ'),
        N' „  ≈÷«›… ⁄„Ì· ÃœÌœ'
    FROM inserted I;
END
GO

--  ”ÃÌ·  ⁄œÌ· »Ì«‰«  ⁄„Ì·
CREATE OR ALTER TRIGGER [dbo].[trg_Customers_AfterUpdate]
ON [dbo].[Customers]
AFTER UPDATE
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @CurrentUserID INT = ISNULL(TRY_CAST(SESSION_CONTEXT(N'CurrentUserID') AS INT), 1);

    INSERT INTO [dbo].[AuditLogs]
        (UserID, TableName, RecordID, ActionType, OldValues, NewValues, Notes)
    SELECT
        @CurrentUserID,
        'Customers',
        CAST(I.CustomerID AS VARCHAR(100)),
        'UPDATE',
        N'«·«”„: ' + [dbo].[fn_Customers_GetFullName](D.FirstName, D.SecondName, D.ThirdName, D.LastName) +
        N' | «·Â« ›: ' + CAST(D.Phone AS NVARCHAR(30)) +
        N' | «·ÂÊÌ…: ' + ISNULL(CAST(D.IdentityNumber AS NVARCHAR(50)), N'€Ì— „Õœœ') +
        N' | «·⁄‰Ê«‰: ' + ISNULL(D.Address, N'€Ì— „Õœœ'),
        N'«·«”„: ' + [dbo].[fn_Customers_GetFullName](I.FirstName, I.SecondName, I.ThirdName, I.LastName) +
        N' | «·Â« ›: ' + CAST(I.Phone AS NVARCHAR(30)) +
        N' | «·ÂÊÌ…: ' + ISNULL(CAST(I.IdentityNumber AS NVARCHAR(50)), N'€Ì— „Õœœ') +
        N' | «·⁄‰Ê«‰: ' + ISNULL(I.Address, N'€Ì— „Õœœ'),
        N' „  ⁄œÌ· »Ì«‰«  «·⁄„Ì·'
    FROM inserted I
    INNER JOIN deleted D ON I.CustomerID = D.CustomerID;
END
GO

--  ”ÃÌ· Õ–› ⁄„Ì·
CREATE OR ALTER TRIGGER [dbo].[trg_Customers_AfterDelete]
ON [dbo].[Customers]
AFTER DELETE
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @CurrentUserID INT = ISNULL(TRY_CAST(SESSION_CONTEXT(N'CurrentUserID') AS INT), 1);

    INSERT INTO [dbo].[AuditLogs]
        (UserID, TableName, RecordID, ActionType, OldValues, NewValues, Notes)
    SELECT
        @CurrentUserID,
        'Customers',
        CAST(D.CustomerID AS VARCHAR(100)),
        'DELETE',
        N'«·«”„: ' + [dbo].[fn_Customers_GetFullName](D.FirstName, D.SecondName, D.ThirdName, D.LastName) +
        N' | «·Â« ›: ' + CAST(D.Phone AS NVARCHAR(30)) +
        N' | «·ÂÊÌ…: ' + ISNULL(CAST(D.IdentityNumber AS NVARCHAR(50)), N'€Ì— „Õœœ'),
        NULL,
        N' „ Õ–› »Ì«‰«  «·⁄„Ì·'
    FROM deleted D;
END
GO