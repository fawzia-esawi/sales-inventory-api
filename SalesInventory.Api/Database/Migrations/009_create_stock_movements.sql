CREATE TABLE StockMovements (
    Id             BIGINT       NOT NULL AUTO_INCREMENT,
    ProductId      BIGINT       NOT NULL,
    ChangeQuantity INT          NOT NULL,
    Reason         VARCHAR(50)  NOT NULL,
    ReferenceId    BIGINT       NULL,
    CreatedAt      DATETIME     NOT NULL DEFAULT (UTC_TIMESTAMP()),
    CreatedBy      BIGINT       NOT NULL,
    PRIMARY KEY (Id),
    CONSTRAINT FK_StockMovements_Products
        FOREIGN KEY (ProductId) REFERENCES Products (Id),
    CONSTRAINT FK_StockMovements_Users_CreatedBy
        FOREIGN KEY (CreatedBy) REFERENCES Users (Id),
    CONSTRAINT CK_StockMovements_ChangeQuantity CHECK (ChangeQuantity <> 0),
    INDEX IX_StockMovements_ProductId (ProductId),
    INDEX IX_StockMovements_CreatedBy (CreatedBy),
    INDEX IX_StockMovements_CreatedAt (CreatedAt)
) ENGINE = InnoDB DEFAULT CHARSET = utf8mb4;