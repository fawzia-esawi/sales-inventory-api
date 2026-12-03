CREATE TABLE InvoiceDetails (
    Id              BIGINT        NOT NULL AUTO_INCREMENT,
    InvoiceId       BIGINT        NOT NULL,
    ProductId       BIGINT        NOT NULL,
    UnitPriceAtSale DECIMAL(18,2) NOT NULL,
    Quantity        INT           NOT NULL,
    TotalPrice      DECIMAL(18,2) NOT NULL,
    PRIMARY KEY (Id),
    CONSTRAINT FK_InvoiceDetails_Invoices
        FOREIGN KEY (InvoiceId) REFERENCES Invoices (Id),
    CONSTRAINT FK_InvoiceDetails_Products
        FOREIGN KEY (ProductId) REFERENCES Products (Id),
    CONSTRAINT CK_InvoiceDetails_Quantity CHECK (Quantity > 0),
    CONSTRAINT CK_InvoiceDetails_UnitPrice CHECK (UnitPriceAtSale >= 0),
    CONSTRAINT CK_InvoiceDetails_TotalPrice CHECK (TotalPrice = UnitPriceAtSale * Quantity),
    INDEX IX_InvoiceDetails_InvoiceId (InvoiceId),
    INDEX IX_InvoiceDetails_ProductId (ProductId)
) ENGINE = InnoDB DEFAULT CHARSET = utf8mb4;