IF DB_ID(N'TicketAppDb') IS NULL
    CREATE DATABASE TicketAppDb;
GO

USE TicketAppDb;
GO

CREATE TABLE dbo.Customers (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    Name NVARCHAR(100) NOT NULL
);

CREATE TABLE dbo.Tickets (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    CustomerId INT NOT NULL,
    Title NVARCHAR(200) NOT NULL,
    Status NVARCHAR(10) NOT NULL,
    CreatedAtUtc DATETIME2 NOT NULL DEFAULT SYSUTCDATETIME(),
    ClosedAtUtc DATETIME2 NULL,

    CONSTRAINT FK_Tickets_Customers
        FOREIGN KEY (CustomerId) REFERENCES dbo.Customers(Id),
    CONSTRAINT CK_Tickets_Status
        CHECK (Status IN (N'Open', N'Closed'))
);

INSERT INTO dbo.Customers (Name) VALUES (N'Customer A');
DECLARE @CustomerA INT = CONVERT(INT, SCOPE_IDENTITY());

INSERT INTO dbo.Customers (Name) VALUES (N'Customer B');
DECLARE @CustomerB INT = CONVERT(INT, SCOPE_IDENTITY());

INSERT INTO dbo.Customers (Name) VALUES (N'Customer C');

INSERT INTO dbo.Tickets (CustomerId, Title, Status, ClosedAtUtc)
VALUES
    (@CustomerA, N'Cannot log in',       N'Open',   NULL),
    (@CustomerA, N'Export not working',  N'Open',   NULL),
    (@CustomerA, N'Password reset',      N'Closed', SYSUTCDATETIME()),
    (@CustomerB, N'Update billing info', N'Closed', SYSUTCDATETIME());

SELECT c.Id, c.Name, COUNT(t.Id) AS OpenTicketCount
FROM dbo.Customers AS c
LEFT JOIN dbo.Tickets AS t
    ON t.CustomerId = c.Id AND t.Status = N'Open'
GROUP BY c.Id, c.Name
ORDER BY OpenTicketCount DESC, c.Name, c.Id;