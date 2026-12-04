CREATE TABLE UserPermissionGroups (
    UserId     BIGINT    NOT NULL,
    GroupId    BIGINT    NOT NULL,

    CreatedAt  DATETIME  NOT NULL DEFAULT (UTC_TIMESTAMP()),
    CreatedBy  BIGINT    NULL,

    PRIMARY KEY (UserId, GroupId),
    CONSTRAINT FK_UserPermissionGroups_Users
        FOREIGN KEY (UserId) REFERENCES Users (Id),
    CONSTRAINT FK_UserPermissionGroups_Groups
        FOREIGN KEY (GroupId) REFERENCES PermissionGroups (Id),
    CONSTRAINT FK_UserPermissionGroups_Users_CreatedBy
        FOREIGN KEY (CreatedBy) REFERENCES Users (Id)
) ENGINE = InnoDB DEFAULT CHARSET = utf8mb4;