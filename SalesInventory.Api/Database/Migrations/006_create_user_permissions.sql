CREATE TABLE UserPermissions (
    UserId        BIGINT    NOT NULL,
    PermissionId  BIGINT    NOT NULL,

    CreatedAt     DATETIME  NOT NULL DEFAULT (UTC_TIMESTAMP()),
    CreatedBy     BIGINT    NULL,

    PRIMARY KEY (UserId, PermissionId),
    CONSTRAINT FK_UserPermissions_Users
        FOREIGN KEY (UserId) REFERENCES Users (Id),
    CONSTRAINT FK_UserPermissions_Permissions
        FOREIGN KEY (PermissionId) REFERENCES Permissions (Id),
    CONSTRAINT FK_UserPermissions_Users_CreatedBy
        FOREIGN KEY (CreatedBy) REFERENCES Users (Id)
) ENGINE = InnoDB DEFAULT CHARSET = utf8mb4;