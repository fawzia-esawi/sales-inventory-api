CREATE TABLE DiscountRules (
    Id              BIGINT        NOT NULL AUTO_INCREMENT,
    MinInvoiceTotal DECIMAL(18,2) NOT NULL,
    DiscountPercent DECIMAL(5,2)  NOT NULL,
    IsActive        TINYINT(1)    NOT NULL DEFAULT 1,
    CreatedAt       DATETIME      NOT NULL DEFAULT (UTC_TIMESTAMP()),
    CreatedBy       BIGINT        NOT NULL,
    UpdatedAt       DATETIME      NULL,
    UpdatedBy       BIGINT        NULL,
    PRIMARY KEY (Id),
    CONSTRAINT FK_DiscountRules_Users_CreatedBy
        FOREIGN KEY (CreatedBy) REFERENCES Users (Id),
    CONSTRAINT FK_DiscountRules_Users_UpdatedBy
        FOREIGN KEY (UpdatedBy) REFERENCES Users (Id),
    CONSTRAINT CK_DiscountRules_MinInvoiceTotal CHECK (MinInvoiceTotal >= 0),
    CONSTRAINT CK_DiscountRules_DiscountPercent CHECK (DiscountPercent > 0 AND DiscountPercent <= 100),
    INDEX IX_DiscountRules_IsActive (IsActive),
    INDEX IX_DiscountRules_MinInvoiceTotal (MinInvoiceTotal)
) ENGINE = InnoDB DEFAULT CHARSET = utf8mb4;