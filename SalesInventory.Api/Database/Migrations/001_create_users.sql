CREATE TABLE Users (
    Id            BIGINT        NOT NULL AUTO_INCREMENT,
    FullName      VARCHAR(150)  NOT NULL,
    Username      VARCHAR(50)   NOT NULL,
    PasswordHash  VARCHAR(255)  NOT NULL,
    IsActive      TINYINT(1)    NOT NULL DEFAULT 1,

    CreatedAt     DATETIME      NOT NULL DEFAULT (UTC_TIMESTAMP()),
    CreatedBy     BIGINT        NULL,
    UpdatedAt     DATETIME      NULL,
    UpdatedBy     BIGINT        NULL,

    PRIMARY KEY (Id),
    CONSTRAINT UQ_Users_Username UNIQUE (Username),
    CONSTRAINT FK_Users_CreatedBy FOREIGN KEY (CreatedBy) REFERENCES Users (Id),
    CONSTRAINT FK_Users_UpdatedBy FOREIGN KEY (UpdatedBy) REFERENCES Users (Id)
) ENGINE = InnoDB DEFAULT CHARSET = utf8mb4;