CREATE TABLE ActivityLogs (
    Id         BIGINT        NOT NULL AUTO_INCREMENT,
    UserId     BIGINT        NOT NULL,
    Action     VARCHAR(50)   NOT NULL,
    EntityName VARCHAR(100)  NOT NULL,
    EntityId   BIGINT        NULL,
    Details    VARCHAR(1000) NULL,
    CreatedAt  DATETIME      NOT NULL DEFAULT (UTC_TIMESTAMP()),
    PRIMARY KEY (Id),
    CONSTRAINT FK_ActivityLogs_Users
        FOREIGN KEY (UserId) REFERENCES Users (Id),
    INDEX IX_ActivityLogs_UserId (UserId),
    INDEX IX_ActivityLogs_CreatedAt (CreatedAt),
    INDEX IX_ActivityLogs_Entity (EntityName, EntityId)
) ENGINE = InnoDB DEFAULT CHARSET = utf8mb4;