CREATE DATABASE TicketManagementDb;
GO

USE TicketManagementDb;
GO

CREATE TABLE Users (
    Id INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
    Name NVARCHAR(120) NOT NULL,
    Email NVARCHAR(160) NOT NULL UNIQUE,
    Password NVARCHAR(100) NOT NULL,
    Role INT NOT NULL
);
GO

CREATE TABLE Tickets (
    Id INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
    Title NVARCHAR(160) NOT NULL,
    Description NVARCHAR(2000) NOT NULL,
    Status INT NOT NULL,
    Priority INT NOT NULL,
    CreatedAt DATETIME2 NOT NULL,
    UpdatedAt DATETIME2 NULL,
    CreatedById INT NOT NULL,
    AssignedToId INT NULL,
    CONSTRAINT FK_Tickets_Users_CreatedById
        FOREIGN KEY (CreatedById) REFERENCES Users(Id),
    CONSTRAINT FK_Tickets_Users_AssignedToId
        FOREIGN KEY (AssignedToId) REFERENCES Users(Id) ON DELETE SET NULL
);
GO

INSERT INTO Users (Name, Email, Password, Role)
VALUES
    ('Admin User', 'admin@example.com', 'admin123', 3),
    ('Support Agent', 'agent@example.com', 'agent123', 2),
    ('Regular User', 'user@example.com', 'user123', 1);
GO
