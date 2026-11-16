USE WebShopDB;
GO
IF COL_LENGTH('dbo.Users', 'IsActive') IS NULL
    ALTER TABLE dbo.Users ADD IsActive bit NOT NULL CONSTRAINT DF_Users_IsActive DEFAULT 1 WITH VALUES;
GO
IF NOT EXISTS (SELECT 1 FROM dbo.Roles WHERE RoleName = N'Admin')
    INSERT dbo.Roles (RoleName) VALUES (N'Admin');
IF NOT EXISTS (SELECT 1 FROM dbo.Roles WHERE RoleName = N'User')
    INSERT dbo.Roles (RoleName) VALUES (N'User');
GO
