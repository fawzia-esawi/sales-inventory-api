CREATE TABLE PermissionGroups (
    Id           BIGINT        NOT NULL AUTO_INCREMENT,
    Name         VARCHAR(100)  NOT NULL,
    Description  VARCHAR(255)  NULL,

    CreatedAt    DATETIME      NOT NULL DEFAULT (UTC_TIMESTAMP()),
    CreatedBy    BIGINT        NULL,
    UpdatedAt    DATETIME      NULL,
    UpdatedBy    BIGINT        NULL,

    PRIMARY KEY (Id),
    CONSTRAINT UQ_PermissionGroups_Name UNIQUE (Name),
    CONSTRAINT FK_PermissionGroups_Users_CreatedBy FOREIGN KEY (CreatedBy) REFERENCES Users (Id),
    CONSTRAINT FK_PermissionGroups_Users_UpdatedBy FOREIGN KEY (UpdatedBy) REFERENCES Users (Id)
) ENGINE = InnoDB DEFAULT CHARSET = utf8mb4;