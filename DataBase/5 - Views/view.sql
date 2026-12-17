CREATE VIEW vw_PermissionsDetails
AS
SELECT 
    p.PermissionID,
    p.PermissionName,
    p.PermissionCode,
    p.Description,
    p.IsActive,
    CASE WHEN p.IsActive = 1 THEN N'ункс' ELSE N'укис' END AS StatusText,
    COUNT(rp.RoleID) AS AssignedRolesCount
FROM Permissions p
LEFT JOIN RolePermissions rp ON p.PermissionID = rp.PermissionID
GROUP BY p.PermissionID, p.PermissionName, p.PermissionCode, p.Description, p.IsActive;
GO





------------------- roles 
CREATE VIEW [dbo].[vw_RolesDetails]
AS
SELECT 
    R.RoleID,
    R.RoleName,
    R.Description,
    R.IsActive,
    CASE WHEN R.IsActive = 1 THEN N'ункс' ELSE N'укис' END AS StatusText,
    (SELECT COUNT(*) FROM [dbo].[RolePermissions] RP WHERE RP.RoleID = R.RoleID) AS PermissionsCount,
    (SELECT COUNT(*) FROM [dbo].[Users] U WHERE U.RoleID = R.RoleID) AS UsersCount
FROM [dbo].[Roles] R;
GO




------------ Employees
create or alter view vw_EmployeesDetails
as
select 
    E.EmployeeID,
    E.FirstName,
    E.SecondName,
    E.ThirdName,
    E.LastName,
    dbo.fn_Employees_GetFullName(E.FirstName, E.SecondName, E.ThirdName, E.LastName) AS FullName,
    E.JobTitle,
    E.Department,
    E.Phone,
    E.BaseSalary,
    E.HireDate,
    E.IsActive,
	CASE WHEN E.IsActive = 1 THEN N'фди' ELSE N'лэб фди' END AS StatusText,
    U.Username
FROM [dbo].[Employees] E
LEFT JOIN [dbo].[Users] U ON E.EmployeeID = U.EmployeeID;
GO










---------------- Users 

CREATE OR ALTER VIEW [dbo].[vw_UsersDetails]
AS
SELECT
    U.UserID,
    U.EmployeeID,
    dbo.fn_Employees_GetFullName(E.FirstName, E.SecondName, E.ThirdName, E.LastName) AS FullName,
    E.JobTitle,
    E.Department,
    U.Username,
    U.RoleID,
    R.RoleName,
    U.IsActive,
    CASE WHEN U.IsActive = 1 THEN N'фди' ELSE N'лэб фди' END AS StatusText
FROM [dbo].[Users] U
INNER JOIN [dbo].[Employees] E ON U.EmployeeID = E.EmployeeID
INNER JOIN [dbo].[Roles] R ON U.RoleID = R.RoleID;
GO




-------- CustomesSELECT
   USE [VenueMasterProDB];
GO

CREATE OR ALTER VIEW [dbo].[vw_CustomersDetails]
AS
SELECT
    C.CustomerID,
    C.FirstName,
    C.SecondName,
    C.ThirdName,
    C.LastName,
    [dbo].[fn_Customers_GetFullName](C.FirstName, C.SecondName, C.ThirdName, C.LastName) AS FullName,
    C.IdentityNumber,
    C.Phone,
    C.Address,
    C.CreatedDate,
    (
        SELECT COUNT(1)
        FROM [dbo].[Bookings] B
        WHERE B.CustomerID = C.CustomerID
    ) AS BookingsCount
FROM [dbo].[Customers] C;
GO