CREATE TABLE PermissionGroupPermissions (
    GroupId       BIGINT  NOT NULL,
    PermissionId  BIGINT  NOT NULL,

    PRIMARY KEY (GroupId, PermissionId),
    CONSTRAINT FK_PermissionGroupPermissions_Groups
        FOREIGN KEY (GroupId) REFERENCES PermissionGroups (Id),
    CONSTRAINT FK_PermissionGroupPermissions_Permissions
        FOREIGN KEY (PermissionId) REFERENCES Permissions (Id)
) ENGINE = InnoDB DEFAULT CHARSET = utf8mb4;