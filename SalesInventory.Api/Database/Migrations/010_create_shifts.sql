CREATE TABLE Shifts (
    Id                 BIGINT        NOT NULL AUTO_INCREMENT,
    EmployeeId         BIGINT        NOT NULL,
    OpenedAt           DATETIME      NOT NULL DEFAULT (UTC_TIMESTAMP()),
    ClosedAt           DATETIME      NULL,
    OpeningCashBalance DECIMAL(18,2) NOT NULL,
    ClosingCashBalance DECIMAL(18,2) NULL,
    Status             VARCHAR(10)   NOT NULL DEFAULT 'Open',
    OpenShiftKey       BIGINT GENERATED ALWAYS AS
                           (CASE WHEN Status = 'Open' THEN EmployeeId END) STORED,
    CreatedAt          DATETIME      NOT NULL DEFAULT (UTC_TIMESTAMP()),
    CreatedBy          BIGINT        NOT NULL,
    UpdatedAt          DATETIME      NULL,
    UpdatedBy          BIGINT        NULL,
    PRIMARY KEY (Id),
    CONSTRAINT FK_Shifts_Users_EmployeeId
        FOREIGN KEY (EmployeeId) REFERENCES Users (Id),
    CONSTRAINT FK_Shifts_Users_CreatedBy
        FOREIGN KEY (CreatedBy) REFERENCES Users (Id),
    CONSTRAINT FK_Shifts_Users_UpdatedBy
        FOREIGN KEY (UpdatedBy) REFERENCES Users (Id),
    CONSTRAINT CK_Shifts_Status CHECK (Status IN ('Open', 'Closed')),
    CONSTRAINT CK_Shifts_OpeningCash CHECK (OpeningCashBalance >= 0),
    CONSTRAINT CK_Shifts_ClosingCash CHECK (ClosingCashBalance IS NULL OR ClosingCashBalance >= 0),
    CONSTRAINT CK_Shifts_ClosedConsistency CHECK (
        (Status = 'Open' AND ClosedAt IS NULL) OR (Status = 'Closed' AND ClosedAt IS NOT NULL)),
    UNIQUE KEY UX_Shifts_OneOpenPerEmployee (OpenShiftKey),
    INDEX IX_Shifts_EmployeeId (EmployeeId),
    INDEX IX_Shifts_Status (Status),
    INDEX IX_Shifts_OpenedAt (OpenedAt)
) ENGINE = InnoDB DEFAULT CHARSET = utf8mb4;