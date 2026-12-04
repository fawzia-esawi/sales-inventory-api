CREATE TABLE PermissionGroups (
    Id           BIGINT        NOT NULL AUTO_INCREMENT,
    Name         VARCHAR(100)  NOT NULL,
    Description  VARCHAR(255)  NULL,

    PRIMARY KEY (Id),
    CONSTRAINT UQ_PermissionGroups_Name UNIQUE (Name)
) ENGINE = InnoDB DEFAULT CHARSET = utf8mb4;