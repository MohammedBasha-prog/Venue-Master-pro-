-- ==========================================================
-- 1. ÃœÊ· «·√œÊ«— (Roles)
-- ==========================================================
SET IDENTITY_INSERT Roles ON;
GO
INSERT INTO Roles (RoleID, RoleName, Description, IsActive) VALUES 
(1, 'Admin', '„œÌ— «·‰Ÿ«„ - ’·«ÕÌ«  ﬂ«„·… ⁄·Ï ﬂ«›… √ﬁ”«„ ÊﬁÊ«⁄œ «·»Ì«‰« ', 1),
(2, 'Accountant', '„Õ«”» - ≈œ«—… «·Õ”«»« ° «·”‰œ« ° «·œ›⁄« ° Ê«· ﬁ«—Ì— «·„«·Ì…', 1),
(3, 'Receptionist', '„”ƒÊ· «·«” ﬁ»«· Ê«·ÕÃÊ“«  - ≈œ«—… «·ÕÃÊ“«  Ê«·⁄„·«¡', 1);
GO
SET IDENTITY_INSERT Roles OFF;
GO

-- ==========================================================
-- 2. ÃœÊ· «·’·«ÕÌ«  «· ›’Ì·Ì… (Permissions)
-- ==========================================================
SET IDENTITY_INSERT Permissions ON;
GO
INSERT INTO Permissions (PermissionID, PermissionName, PermissionCode, Description, IsActive) VALUES 
(1, '≈÷«›… ÕÃ“ ÃœÌœ', 'BOOKINGS_ADD', ' ”„Õ ··„” Œœ„ »≈‰‘«¡ Ê À»Ì  ÕÃ“ ÃœÌœ ··ﬁ«⁄…', 1),
(2, ' ⁄œÌ· «·ÕÃÊ“« ', 'BOOKINGS_EDIT', ' ”„Õ » ⁄œÌ· »Ì«‰«  «·ÕÃÊ“«  «·ﬁ«∆„…', 1),
(3, '≈·€«¡ «·ÕÃÊ“« ', 'BOOKINGS_CANCEL', ' ”„Õ »≈·€«¡ «·ÕÃÊ“«  «·„”Ã·…', 1),
(4, '≈œ«—… «·⁄„·«¡', 'CUSTOMERS_MANAGE', '≈÷«›… Ê ⁄œÌ· »Ì«‰«  «·⁄„·«¡ Ê«·»ÕÀ ⁄‰Â„', 1),
(5, 'ﬁ»÷ «·œ›⁄«  «·„«·Ì…', 'PAYMENTS_RECEIVE', ' ”ÃÌ· ”‰œ«  «·ﬁ»÷ Ê«·⁄—»Ê‰« ', 1),
(6, '≈œ«—… «·„ÊŸ›Ì‰ Ê«·—Ê« »', 'EMPLOYEES_MANAGE', '≈œ«—… »Ì«‰«  «·„ÊŸ›Ì‰ Ê«·Õ—ﬂ«  «·„«·Ì…', 1),
(7, '⁄—÷ «· ﬁ«—Ì— «·„«·Ì…', 'REPORTS_VIEW', '«·«ÿ·«⁄ ⁄·Ï «·√—»«Õ° «·œŒ·° Ê«· ﬁ«—Ì— «·⁄«„…', 1);
GO
SET IDENTITY_INSERT Permissions OFF;
GO

-- ==========================================================
-- 3. ÃœÊ· —»ÿ «·√œÊ«— »«·’·«ÕÌ«  (RolePermissions)
-- ==========================================================
INSERT INTO RolePermissions (RoleID, PermissionID) VALUES 
(1, 1), (1, 2), (1, 3), (1, 4), (1, 5), (1, 6), (1, 7),
(2, 1), (2, 2), (2, 4), (2, 5), (2, 7),
(3, 1), (3, 2), (3, 4);
GO

-- ==========================================================
-- 4. ÃœÊ· «·„ÊŸ›Ê‰ Ê«·⁄„«· (Employees)
-- ==========================================================
SET IDENTITY_INSERT Employees ON;
GO
INSERT INTO Employees (EmployeeID, FirstName, SecondName, ThirdName, LastName, JobTitle, Department, Phone, BaseSalary, HireDate, IsActive) VALUES 
(1, 'Mohammed', 'Ahmed', 'Ali', 'Al-basha', '„œÌ— «·‰Ÿ«„', '«·≈œ«—… «·⁄·Ì«', '777123456', 1200.00, '2025-01-01', 1),
(2, 'Abdullah', 'Saleh', 'Mohammed', 'Al-basha', '„Õ«”» √Ê·', '«·ﬁ”„ «·„«·Ì', '733987654', 800.00, '2025-02-15', 1),
(3, 'Ibrahim', 'Hassan', 'Qassim', 'Al-bahsa', '„”ƒÊ· «” ﬁ»«·', '«· ‘€Ì·', '711555444', 600.00, '2025-03-10', 1);
GO
SET IDENTITY_INSERT Employees OFF;
GO

-- ==========================================================
-- 5. ÃœÊ· «·„” Œœ„Ì‰ (Users)
-- ==========================================================
--SET IDENTITY_INSERT Users ON;
--GO
--INSERT INTO Users (UserID, EmployeeID, Username, PasswordHash, RoleID, IsActive) VALUES 
--(1, 1, 'admin', '8d969eef6ecad3c29a3a629280e686cf0c3f5d5a86aff3ca12020c923adc6c9c', 1, 1),
--(2, 2, 'accountant', '8d969eef6ecad3c29a3a629280e686cf0c3f5d5a86aff3ca12020c923adc6c9c', 2, 1),
--(3, 3, 'reception', '8d969eef6ecad3c29a3a629280e686cf0c3f5d5a86aff3ca12020c923adc6c9c', 3, 1);
--GO
--SET IDENTITY_INSERT Users OFF;
--GO
-- ==========================================================
-- 5. ÃœÊ· «·„” Œœ„Ì‰ (Users)
-- ==========================================================
SET IDENTITY_INSERT Users ON;

DECLARE @Hash123456 VARCHAR(64) = LOWER(CONVERT(VARCHAR(64), HASHBYTES('SHA2_256', CAST('123456' AS VARCHAR(100))), 2));
DECLARE @Hash1234   VARCHAR(64) = LOWER(CONVERT(VARCHAR(64), HASHBYTES('SHA2_256', CAST('1234'   AS VARCHAR(100))), 2));

-- 1. admin (ﬂ·„… «·”—: 123456)
IF EXISTS (SELECT 1 FROM Users WHERE UserID = 1)
    UPDATE Users SET EmployeeID = 1, Username = 'admin', PasswordHash = @Hash123456, RoleID = 1, IsActive = 1 WHERE UserID = 1;
ELSE
    INSERT INTO Users (UserID, EmployeeID, Username, PasswordHash, RoleID, IsActive)
    VALUES (1, 1, 'admin', @Hash123456, 1, 1);

-- 2. accountant (ﬂ·„… «·”—: 123456)
IF EXISTS (SELECT 1 FROM Users WHERE UserID = 2)
    UPDATE Users SET EmployeeID = 2, Username = 'accountant', PasswordHash = @Hash123456, RoleID = 2, IsActive = 1 WHERE UserID = 2;
ELSE
    INSERT INTO Users (UserID, EmployeeID, Username, PasswordHash, RoleID, IsActive)
    VALUES (2, 2, 'accountant', @Hash123456, 2, 1);

-- 3. reception (ﬂ·„… «·”—: 123456)
IF EXISTS (SELECT 1 FROM Users WHERE UserID = 3)
    UPDATE Users SET EmployeeID = 3, Username = 'reception', PasswordHash = @Hash123456, RoleID = 3, IsActive = 1 WHERE UserID = 3;
ELSE
    INSERT INTO Users (UserID, EmployeeID, Username, PasswordHash, RoleID, IsActive)
    VALUES (3, 3, 'reception', @Hash123456, 3, 1);

SET IDENTITY_INSERT Users OFF;
GO
-- ==========================================================
-- 8. ÃœÊ· √‰Ê«⁄ «·„‰«”»«  (EventTypes)
-- ==========================================
SET IDENTITY_INSERT EventTypes ON;
GO
INSERT INTO EventTypes (EventTypeID, TypeName, Description) VALUES 
(1, 'Õ›· “›«›', 'Õ›· “Ê«Ã —”„Ì'),
(2, 'Õ›· ŒÿÊ»…', 'Õ›· ≈⁄·«‰ ŒÿÊ»…'),
(3, '„ƒ „— / ‰œÊ« ', '›⁄«·Ì«  ‘—ﬂ«  Ê«Ã „«⁄«  —”„Ì…Ì…'),
(4, 'Õ›·  Œ—Ã', '«Õ ›«·«   Œ—Ã «·ÿ·«» Ê«·Ã«„⁄« ');
GO
SET IDENTITY_INSERT EventTypes OFF;
GO

-- ==========================================================
-- 9. ÃœÊ· Õ«·«  «·ÕÃ“ (BookingStatuses)
-- ==========================================
SET IDENTITY_INSERT BookingStatuses ON;
GO
INSERT INTO BookingStatuses (StatusID, StatusName, Description) VALUES 
(1, '„»œ∆Ì', ' „ ÕÃ“ «·„Ê⁄œ „ƒﬁ « »«‰ Ÿ«— œ›⁄ «·⁄—»Ê‰'),
(2, '„ƒﬂœ', ' „ œ›⁄ «·⁄—»Ê‰ Ê √ﬂÌœ «·ÕÃ“ —”„Ì«'),
(3, '„ﬂ „·', ' „ ≈ﬁ«„… «·Õ›· Ê ”ÊÌ… «·Õ”«»«  ‰Â«∆Ì«'),
(4, '„·€Ì', ' „ ≈·€«¡ «·ÕÃ“ „‰ ﬁ»· «·⁄„Ì· √Ê «·≈œ«—…');
GO
SET IDENTITY_INSERT BookingStatuses OFF;
GO

-- ==========================================================
-- 10. ÃœÊ· √‰„«ÿ «·›—‘ Ê«· ‰”Ìﬁ (DecorationStyles)
-- ==========================================
SET IDENTITY_INSERT DecorationStyles ON;
GO
INSERT INTO DecorationStyles (DecorationStyleID, StyleName, DefaultPrice, Description) VALUES 
(1, '›—‘ „·ﬂÌ ›«Œ—', 300.00, 'ﬂÊ‘… „Êœ—‰ „⁄ „›«—‘ –Â»Ì…'),
(2, '›—‘  ﬁ·ÌœÌ Ì„‰Ì', 200.00, '„œ«ﬂÌ Ê„”«‰œ  ﬁ·ÌœÌ… „⁄  ‰”Ìﬁ  —«ÀÌ'),
(3, '›—‘ »”Ìÿ (ﬂ·«”Ìﬂ)', 100.00, ' ‰”Ìﬁ Â«œ∆ Ê»”Ìÿ');
GO
SET IDENTITY_INSERT DecorationStyles OFF;
GO

-- ==========================================================
-- 11. ÃœÊ· «·√’Ê· Ê«· ÃÂÌ“«  (Assets)
-- ==========================================
SET IDENTITY_INSERT Assets ON;
GO
INSERT INTO Assets (AssetID, AssetName, TotalQuantity, Notes) VALUES 
(1, 'ﬂ—”Ì »·«” Ìﬂ ›Œ„', 600, '»Õ«·… „„ «“…'),
(2, 'ÿ«Ê·… œ«∆—Ì… ··÷ÌÊ›', 70, '„⁄ „›«—‘ »Ì÷«¡'),
(3, '„ﬂ»—«  ’Ê Ì… √”«”Ì…', 4, '„÷Œ„«  ’Ê Ì… „⁄ «·„«Ìﬂ« ');
GO
SET IDENTITY_INSERT Assets OFF;
GO

-- ==========================================================
-- 12. ÃœÊ· «·Œœ„«  «·≈÷«›Ì… (Services)
-- ==========================================
SET IDENTITY_INSERT Services ON;
GO
INSERT INTO Services (ServiceID, ServiceName, DefaultPrice) VALUES 
(1, 'Œœ„… «·÷Ì«›… Ê«·ﬁÂÊ…', 150.00),
(2, 'œÌ ÃÌ (DJ) Ê≈÷«¡«  ·Ì“—', 200.00),
(3, ' ’ÊÌ— ›Ê Ê€—«›Ì Ê›ÌœÌÊ «Õ —«›Ì', 250.00);
GO
SET IDENTITY_INSERT Services OFF;
GO

-- ==========================================================
-- 13. ÃœÊ· √‰Ê«⁄ «·œ›⁄«  «·„«·Ì… (PaymentTypes)
-- ==========================================
SET IDENTITY_INSERT PaymentTypes ON;
GO
INSERT INTO PaymentTypes (PaymentTypeID, PaymentTypeName, Description) VALUES 
(1, '⁄—»Ê‰ („ﬁœ„ ÕÃ“)', '«·„»·€ «·„œ›Ê⁄ · À»Ì  «·ÕÃ“ √Ê· „—…'),
(2, 'œ›⁄… ≈ﬂ„«· «·Õ”«»', '«·„»·€ «·„ »ﬁÌ · ”ÊÌ… ﬁÌ„… «·ÕÃ“ «·ﬂ«„·…'),
(3, ' √„Ì‰ ‰ﬁœÌ', '„»·€ «· √„Ì‰ «·„” —œ ÷œ «· ·›Ì« '),
(4, ' ⁄ÊÌ÷  ·›Ì« ', '€—«„… Œ’„ „‰ «· √„Ì‰ „ﬁ«»·  ·› √’Ê·');
GO
SET IDENTITY_INSERT PaymentTypes OFF;
GO

-- ==========================================================
-- 14. ÃœÊ· ÿ—ﬁ «·œ›⁄ (PaymentMethods)
-- ==========================================
SET IDENTITY_INSERT PaymentMethods ON;
GO
INSERT INTO PaymentMethods (PaymentMethodID, PaymentMethodName, Description) VALUES 
(1, '‰ﬁœ« (ﬂ«‘)', '«·œ›⁄ «·›Ê—Ì »«·⁄„·… «·‰ﬁœÌ… «·ÌœÊÌ…'),
(2, ' ÕÊÌ· »‰ﬂÌ / ’—«›…', '⁄»— ‘»ﬂ«  «·ÕÊ«·«  «·„Õ·Ì… √Ê «·Õ”«»«  «·»‰ﬂÌ…');
GO
SET IDENTITY_INSERT PaymentMethods OFF;
GO












USE [VenueMasterProDB];
GO

-- 1. ≈÷«›… «·’·«ÕÌ«  «·‹ 3 «·ÃœÌœ…
SET IDENTITY_INSERT dbo.Permissions ON;
GO
INSERT INTO dbo.Permissions (PermissionID, PermissionName, PermissionCode, Description, IsActive) VALUES 
(8, '≈œ«—… «·ﬁ«⁄«  Ê«·Œœ„« ', 'HALLS_SERVICES_MANAGE', '≈÷«›… Ê ⁄œÌ· «·ﬁ«⁄« ° √‰„«ÿ «·›—‘° Ê«·Œœ„«  «·≈÷«›Ì… Ê√”⁄«—Â«', 1),
(9, '≈œ«—… «·√’Ê· Ê«· ÃÂÌ“« ', 'ASSETS_MANAGE', '≈œ«—… „Œ“Ê‰ «·ﬁ«⁄… „‰ «·ﬂ—«”Ì Ê«·ÿ«Ê·«  Ê«·„⁄œ«  Ê„ «»⁄… «· ·›Ì« ', 1),
(10, '≈œ«—… «·„” Œœ„Ì‰ Ê«·’·«ÕÌ« ', 'USERS_ROLES_MANAGE', '≈‰‘«¡ Ê ⁄œÌ· Õ”«»«  «·„” Œœ„Ì‰ Ê ⁄ÌÌ‰ «·√œÊ«— Ê«·’·«ÕÌ« ', 1);
GO
SET IDENTITY_INSERT dbo.Permissions OFF;
GO

-- 2. —»ÿ «·’·«ÕÌ«  «·ÃœÌœ… »«·√œÊ«— «·„‰«”»…
INSERT INTO dbo.RolePermissions (RoleID, PermissionID) VALUES 
-- Admin (RoleID = 1): Ì√Œ– Ã„Ì⁄ «·’·«ÕÌ«  «·ÃœÌœ… (8, 9, 10)
(1, 8), (1, 9), (1, 10),
-- Receptionist (RoleID = 3): Ì√Œ– ’·«ÕÌ… „ «»⁄… «·√’Ê· Ê«· ÃÂÌ“«  (9) √À‰«¡  ”·Ì„ Ê«” ·«„ «·ﬁ«⁄…
(3, 9);
GO