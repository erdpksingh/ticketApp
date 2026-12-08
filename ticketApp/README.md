# Ticket App

A backend-only support ticket API built with ASP.NET Core (.NET 10), EF Core, and SQL Server. Use Swagger UI to list tickets, filter by customer or status, and close tickets.

## Run locally

1. Install the **.NET 10 SDK** and **SQL Server**. Using SQL Server Management Studio (SSMS), connect to your SQL Server instance. On a fresh setup, run the script below to create and seed the `ticketapp` database. If the tables already exist, skip the script.
2. Set `ConnectionStrings:TicketDb` in `ticketApp/appsettings.Development.json`. This example uses SQL Server Express with Windows authentication:

   ```json
   {
     "ConnectionStrings": {
       "TicketDb": "Server=localhost\\SQLEXPRESS;Database=ticketapp;Trusted_Connection=True;TrustServerCertificate=True;"
     }
   }
   ```

3. Run this from the repository root:

   ```powershell
   dotnet run --project .\ticketApp\ticketApp.csproj --launch-profile http
   ```

4. Open [Swagger UI](http://localhost:5087/swagger/index.html). If you change ports, use the address printed in the terminal and append `/swagger/index.html`.

## API endpoints

| Method | Route | Behavior |
| --- | --- | --- |
| GET | `/api/tickets` | Lists tickets. Optional filters: `customerId` and `status` (`Open` or `Closed`). Returns `200 OK` with an empty array if nothing matches, or `400 Bad Request` for invalid filters. |
| PATCH | `/api/tickets/{id}/close` | Closes a ticket and records the UTC timestamp. Returns `204 No Content` for both a newly closed and an already closed ticket, and `404 Not Found` if the ticket does not exist. No request body is required. |

The GET endpoint sorts newest first by `CreatedAtUtc`, then by descending `Id` if timestamps match. Closing an already closed ticket preserves the original `ClosedAtUtc`.

### Try it in Swagger

- On a fresh database, get Customer A's open tickets with `GET /api/tickets?customerId=1&status=Open`. Expect two results.
- Call `PATCH /api/tickets/{id}/close` twice on one of those tickets. Both calls should return `204`. Use the GET endpoint with `status=Closed` after each call to verify that `ClosedAtUtc` stays the same.

## Database setup

A customer can have many tickets. Every ticket has a required `CustomerId` foreign key, and its status must be `Open` or `Closed`. The app uses the schema below rather than applying EF Core migrations at startup.

```sql
USE [master];
GO
IF DB_ID(N'ticketapp') IS NULL
    CREATE DATABASE [ticketapp];
GO

USE [ticketapp];
GO

SET XACT_ABORT ON;
BEGIN TRANSACTION;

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
    CONSTRAINT CK_Tickets_Status CHECK (Status IN (N'Open', N'Closed'))
);

INSERT INTO dbo.Customers (Name) VALUES (N'Customer A');
DECLARE @CustomerA INT = CONVERT(INT, SCOPE_IDENTITY());
INSERT INTO dbo.Customers (Name) VALUES (N'Customer B');
DECLARE @CustomerB INT = CONVERT(INT, SCOPE_IDENTITY());
INSERT INTO dbo.Customers (Name) VALUES (N'Customer C');

INSERT INTO dbo.Tickets (CustomerId, Title, Status, ClosedAtUtc)
VALUES
    (@CustomerA, N'Cannot log in', N'Open', NULL),
    (@CustomerA, N'Export not working', N'Open', NULL),
    (@CustomerA, N'Password reset', N'Closed', SYSUTCDATETIME()),
    (@CustomerB, N'Update billing info', N'Closed', SYSUTCDATETIME());

COMMIT TRANSACTION;
```

### Optional: open tickets per customer

The status filter belongs in the join so that customers with zero open tickets still appear.

```sql
SELECT c.Id, c.Name, COUNT(t.Id) AS OpenTicketCount
FROM dbo.Customers AS c
LEFT JOIN dbo.Tickets AS t
    ON t.CustomerId = c.Id AND t.Status = N'Open'
GROUP BY c.Id, c.Name
ORDER BY OpenTicketCount DESC, c.Name, c.Id;
```

With fresh sample data, the report returns Customer A = 2, Customer B = 0, and Customer C = 0.
