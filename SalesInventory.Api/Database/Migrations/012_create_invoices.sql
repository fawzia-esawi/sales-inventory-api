CREATE TABLE Invoices (
    Id              BIGINT        NOT NULL AUTO_INCREMENT,
    InvoiceNumber   VARCHAR(30)   NOT NULL,
    EmployeeId      BIGINT        NOT NULL,
    ShiftId         BIGINT        NOT NULL,
    DiscountRuleId  BIGINT        NULL,
    SubTotal        DECIMAL(18,2) NOT NULL,
    DiscountPercent DECIMAL(5,2)  NOT NULL DEFAULT 0,
    DiscountAmount  DECIMAL(18,2) NOT NULL DEFAULT 0,
    FinalTotal      DECIMAL(18,2) NOT NULL,
    IssuedAt        DATETIME      NOT NULL DEFAULT (UTC_TIMESTAMP()),
    PRIMARY KEY (Id),
    UNIQUE KEY UX_Invoices_InvoiceNumber (InvoiceNumber),
    CONSTRAINT FK_Invoices_Users_EmployeeId
        FOREIGN KEY (EmployeeId) REFERENCES Users (Id),
    CONSTRAINT FK_Invoices_Shifts
        FOREIGN KEY (ShiftId) REFERENCES Shifts (Id),
    CONSTRAINT FK_Invoices_DiscountRules
        FOREIGN KEY (DiscountRuleId) REFERENCES DiscountRules (Id),
    CONSTRAINT CK_Invoices_SubTotal CHECK (SubTotal >= 0),
    CONSTRAINT CK_Invoices_DiscountPercent CHECK (DiscountPercent >= 0 AND DiscountPercent <= 100),
    CONSTRAINT CK_Invoices_DiscountAmount CHECK (DiscountAmount >= 0 AND DiscountAmount <= SubTotal),
    CONSTRAINT CK_Invoices_FinalTotal CHECK (FinalTotal = SubTotal - DiscountAmount),
    INDEX IX_Invoices_EmployeeId (EmployeeId),
    INDEX IX_Invoices_ShiftId (ShiftId),
    INDEX IX_Invoices_IssuedAt (IssuedAt)
) ENGINE = InnoDB DEFAULT CHARSET = utf8mb4;