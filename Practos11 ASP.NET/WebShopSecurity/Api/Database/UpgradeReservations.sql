USE WebShopDB;
GO

SET XACT_ABORT ON;
IF COL_LENGTH('dbo.Products', 'StockQuantity') IS NULL
BEGIN
    ALTER TABLE dbo.Products ADD StockQuantity int NOT NULL
        CONSTRAINT DF_Products_StockQuantity DEFAULT 20 WITH VALUES;
    ALTER TABLE dbo.Products DROP CONSTRAINT DF_Products_StockQuantity;
    ALTER TABLE dbo.Products ADD CONSTRAINT DF_Products_StockQuantity DEFAULT 0 FOR StockQuantity;
    EXEC(N'ALTER TABLE dbo.Products ADD CONSTRAINT CK_Products_StockQuantity CHECK (StockQuantity >= 0)');
END;
GO

IF COL_LENGTH('dbo.Products', 'RowVersion') IS NULL
    ALTER TABLE dbo.Products ADD RowVersion rowversion NOT NULL;
GO

IF OBJECT_ID('dbo.ProductReservations', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.ProductReservations (
        ReservationID int IDENTITY(1,1) NOT NULL PRIMARY KEY,
        UserID int NOT NULL,
        ProductID int NOT NULL,
        Quantity int NOT NULL CHECK (Quantity > 0),
        CreatedAt datetime2 NOT NULL,
        CancelledAt datetime2 NULL,
        RowVersion rowversion NOT NULL,
        CONSTRAINT FK_Reservations_Users FOREIGN KEY (UserID) REFERENCES dbo.Users(UserID),
        CONSTRAINT FK_Reservations_Products FOREIGN KEY (ProductID) REFERENCES dbo.Products(ProductID),
        CONSTRAINT CK_Reservations_Dates CHECK (CancelledAt IS NULL OR CancelledAt >= CreatedAt)
    );
    CREATE INDEX IX_Reservations_UserID ON dbo.ProductReservations(UserID);
    CREATE INDEX IX_Reservations_ProductID ON dbo.ProductReservations(ProductID);
END;
GO
