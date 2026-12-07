CREATE TABLE Products (
    Id          BIGINT         NOT NULL AUTO_INCREMENT,
    Name        VARCHAR(150)   NOT NULL,
    CategoryId  BIGINT         NOT NULL,
    Price       DECIMAL(18,2)  NOT NULL,
    Quantity    INT            NOT NULL DEFAULT 0,
    Threshold   INT            NOT NULL DEFAULT 0,
    IsActive    TINYINT(1)     NOT NULL DEFAULT 1,

    CreatedAt   DATETIME       NOT NULL DEFAULT (UTC_TIMESTAMP()),
    CreatedBy   BIGINT         NULL,
    UpdatedAt   DATETIME       NULL,
    UpdatedBy   BIGINT         NULL,

    PRIMARY KEY (Id),
    CONSTRAINT UQ_Products_Category_Name UNIQUE (CategoryId, Name),
    CONSTRAINT FK_Products_Categories FOREIGN KEY (CategoryId) REFERENCES Categories (Id),
    CONSTRAINT FK_Products_Users_CreatedBy FOREIGN KEY (CreatedBy) REFERENCES Users (Id),
    CONSTRAINT FK_Products_Users_UpdatedBy FOREIGN KEY (UpdatedBy) REFERENCES Users (Id),
    CONSTRAINT CK_Products_Price CHECK (Price > 0),
    CONSTRAINT CK_Products_Quantity CHECK (Quantity >= 0),
    CONSTRAINT CK_Products_Threshold CHECK (Threshold >= 0),

    INDEX IX_Products_IsActive (IsActive),
    INDEX IX_Products_Name (Name)
) ENGINE = InnoDB DEFAULT CHARSET = utf8mb4;