CREATE TABLE Categories (
    Id         BIGINT        NOT NULL AUTO_INCREMENT,
    Name       VARCHAR(100)  NOT NULL,
    IsActive   TINYINT(1)    NOT NULL DEFAULT 1,

    CreatedAt  DATETIME      NOT NULL DEFAULT (UTC_TIMESTAMP()),
    CreatedBy  BIGINT        NULL,
    UpdatedAt  DATETIME      NULL,
    UpdatedBy  BIGINT        NULL,

    PRIMARY KEY (Id),
    CONSTRAINT UQ_Categories_Name UNIQUE (Name),
    CONSTRAINT FK_Categories_Users_CreatedBy FOREIGN KEY (CreatedBy) REFERENCES Users (Id),
    CONSTRAINT FK_Categories_Users_UpdatedBy FOREIGN KEY (UpdatedBy) REFERENCES Users (Id)
) ENGINE = InnoDB DEFAULT CHARSET = utf8mb4;