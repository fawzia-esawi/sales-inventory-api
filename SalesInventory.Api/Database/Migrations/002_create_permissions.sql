CREATE TABLE Permissions (
    Id           BIGINT        NOT NULL AUTO_INCREMENT,
    Code         VARCHAR(100)  NOT NULL,
    Name         VARCHAR(150)  NOT NULL,
    Description  VARCHAR(255)  NULL,

    PRIMARY KEY (Id),
    CONSTRAINT UQ_Permissions_Code UNIQUE (Code)
) ENGINE = InnoDB DEFAULT CHARSET = utf8mb4;