IF DB_ID(N'FlightHotelBookingDb') IS NULL
BEGIN
    CREATE DATABASE [FlightHotelBookingDb];
END
GO

USE [FlightHotelBookingDb];
GO

IF OBJECT_ID(N'dbo.Users', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Users
    (
        Id uniqueidentifier NOT NULL CONSTRAINT PK_Users PRIMARY KEY,
        FullName nvarchar(120) NOT NULL,
        Email nvarchar(200) NOT NULL,
        CreatedAtUtc datetime2 NOT NULL,
        UpdatedAtUtc datetime2 NULL,
        IsDeleted bit NOT NULL CONSTRAINT DF_Users_IsDeleted DEFAULT 0
    );

    CREATE UNIQUE INDEX IX_Users_Email ON dbo.Users(Email);
END
GO

IF OBJECT_ID(N'dbo.Flights', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Flights
    (
        Id uniqueidentifier NOT NULL CONSTRAINT PK_Flights PRIMARY KEY,
        Airline nvarchar(100) NOT NULL,
        FlightNumber nvarchar(20) NOT NULL,
        Origin nvarchar(80) NOT NULL,
        Destination nvarchar(80) NOT NULL,
        DepartureUtc datetime2 NOT NULL,
        ArrivalUtc datetime2 NOT NULL,
        Price decimal(18, 2) NOT NULL,
        AvailableSeats int NOT NULL,
        CreatedAtUtc datetime2 NOT NULL,
        UpdatedAtUtc datetime2 NULL,
        IsDeleted bit NOT NULL CONSTRAINT DF_Flights_IsDeleted DEFAULT 0
    );

    CREATE UNIQUE INDEX IX_Flights_FlightNumber ON dbo.Flights(FlightNumber);
    CREATE INDEX IX_Flights_Origin_Destination_DepartureUtc ON dbo.Flights(Origin, Destination, DepartureUtc);
END
GO

IF OBJECT_ID(N'dbo.Hotels', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Hotels
    (
        Id uniqueidentifier NOT NULL CONSTRAINT PK_Hotels PRIMARY KEY,
        Name nvarchar(160) NOT NULL,
        City nvarchar(80) NOT NULL,
        Country nvarchar(80) NOT NULL,
        NightlyRate decimal(18, 2) NOT NULL,
        AvailableRooms int NOT NULL,
        CreatedAtUtc datetime2 NOT NULL,
        UpdatedAtUtc datetime2 NULL,
        IsDeleted bit NOT NULL CONSTRAINT DF_Hotels_IsDeleted DEFAULT 0
    );

    CREATE INDEX IX_Hotels_City ON dbo.Hotels(City);
END
GO

IF OBJECT_ID(N'dbo.Flights', N'U') IS NOT NULL
    AND NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_Flights_Origin_Destination_DepartureUtc' AND object_id = OBJECT_ID(N'dbo.Flights'))
BEGIN
    CREATE INDEX IX_Flights_Origin_Destination_DepartureUtc ON dbo.Flights(Origin, Destination, DepartureUtc);
END
GO

IF OBJECT_ID(N'dbo.Hotels', N'U') IS NOT NULL
    AND NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_Hotels_City' AND object_id = OBJECT_ID(N'dbo.Hotels'))
BEGIN
    CREATE INDEX IX_Hotels_City ON dbo.Hotels(City);
END
GO

IF OBJECT_ID(N'dbo.FlightBookings', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.FlightBookings
    (
        Id uniqueidentifier NOT NULL CONSTRAINT PK_FlightBookings PRIMARY KEY,
        UserId uniqueidentifier NOT NULL,
        FlightId uniqueidentifier NOT NULL,
        PassengerCount int NOT NULL,
        TotalPrice decimal(18, 2) NOT NULL,
        Status nvarchar(30) NOT NULL,
        CreatedAtUtc datetime2 NOT NULL,
        UpdatedAtUtc datetime2 NULL,
        IsDeleted bit NOT NULL CONSTRAINT DF_FlightBookings_IsDeleted DEFAULT 0,
        CONSTRAINT FK_FlightBookings_Users_UserId FOREIGN KEY (UserId) REFERENCES dbo.Users(Id),
        CONSTRAINT FK_FlightBookings_Flights_FlightId FOREIGN KEY (FlightId) REFERENCES dbo.Flights(Id)
    );
END
GO

IF OBJECT_ID(N'dbo.HotelReservations', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.HotelReservations
    (
        Id uniqueidentifier NOT NULL CONSTRAINT PK_HotelReservations PRIMARY KEY,
        UserId uniqueidentifier NOT NULL,
        HotelId uniqueidentifier NOT NULL,
        CheckIn date NOT NULL,
        CheckOut date NOT NULL,
        RoomCount int NOT NULL,
        TotalPrice decimal(18, 2) NOT NULL,
        Status nvarchar(30) NOT NULL,
        CreatedAtUtc datetime2 NOT NULL,
        UpdatedAtUtc datetime2 NULL,
        IsDeleted bit NOT NULL CONSTRAINT DF_HotelReservations_IsDeleted DEFAULT 0,
        CONSTRAINT FK_HotelReservations_Users_UserId FOREIGN KEY (UserId) REFERENCES dbo.Users(Id),
        CONSTRAINT FK_HotelReservations_Hotels_HotelId FOREIGN KEY (HotelId) REFERENCES dbo.Hotels(Id)
    );
END
GO

DECLARE @seededAtUtc datetime2 = '2026-01-01T00:00:00';

IF NOT EXISTS (SELECT 1 FROM dbo.Users WHERE Email = N'amrit.singh@example.com')
BEGIN
    INSERT INTO dbo.Users (Id, FullName, Email, CreatedAtUtc, UpdatedAtUtc, IsDeleted)
    VALUES ('3b2a3c4d-1111-4f00-9000-000000000001', N'Amrit Singh', N'amrit.singh@example.com', @seededAtUtc, NULL, 0);
END

IF NOT EXISTS (SELECT 1 FROM dbo.Users WHERE Email = N'priya.sharma@example.com')
BEGIN
    INSERT INTO dbo.Users (Id, FullName, Email, CreatedAtUtc, UpdatedAtUtc, IsDeleted)
    VALUES ('3b2a3c4d-1111-4f00-9000-000000000002', N'Priya Sharma', N'priya.sharma@example.com', @seededAtUtc, NULL, 0);
END

IF NOT EXISTS (SELECT 1 FROM dbo.Flights WHERE FlightNumber = N'QF401')
BEGIN
    INSERT INTO dbo.Flights (Id, Airline, FlightNumber, Origin, Destination, DepartureUtc, ArrivalUtc, Price, AvailableSeats, CreatedAtUtc, UpdatedAtUtc, IsDeleted)
    VALUES ('1b2a3c4d-1111-4f00-9000-000000000001', N'Qantas', N'QF401', N'Sydney', N'Melbourne', '2026-06-05T22:00:00', '2026-06-05T23:35:00', 189.00, 42, @seededAtUtc, NULL, 0);
END

IF NOT EXISTS (SELECT 1 FROM dbo.Flights WHERE FlightNumber = N'VA812')
BEGIN
    INSERT INTO dbo.Flights (Id, Airline, FlightNumber, Origin, Destination, DepartureUtc, ArrivalUtc, Price, AvailableSeats, CreatedAtUtc, UpdatedAtUtc, IsDeleted)
    VALUES ('1b2a3c4d-1111-4f00-9000-000000000002', N'Virgin Australia', N'VA812', N'Melbourne', N'Brisbane', '2026-06-08T00:30:00', '2026-06-08T02:40:00', 225.00, 35, @seededAtUtc, NULL, 0);
END

IF NOT EXISTS (SELECT 1 FROM dbo.Flights WHERE FlightNumber = N'JQ510')
BEGIN
    INSERT INTO dbo.Flights (Id, Airline, FlightNumber, Origin, Destination, DepartureUtc, ArrivalUtc, Price, AvailableSeats, CreatedAtUtc, UpdatedAtUtc, IsDeleted)
    VALUES ('1b2a3c4d-1111-4f00-9000-000000000003', N'Jetstar', N'JQ510', N'Melbourne', N'Sydney', '2026-06-12T01:15:00', '2026-06-12T02:40:00', 165.00, 50, @seededAtUtc, NULL, 0);
END

IF NOT EXISTS (SELECT 1 FROM dbo.Hotels WHERE Name = N'Harbour View Suites')
BEGIN
    INSERT INTO dbo.Hotels (Id, Name, City, Country, NightlyRate, AvailableRooms, CreatedAtUtc, UpdatedAtUtc, IsDeleted)
    VALUES ('2b2a3c4d-1111-4f00-9000-000000000001', N'Harbour View Suites', N'Sydney', N'Australia', 310.00, 18, @seededAtUtc, NULL, 0);
END

IF NOT EXISTS (SELECT 1 FROM dbo.Hotels WHERE Name = N'Laneway Central Hotel')
BEGIN
    INSERT INTO dbo.Hotels (Id, Name, City, Country, NightlyRate, AvailableRooms, CreatedAtUtc, UpdatedAtUtc, IsDeleted)
    VALUES ('2b2a3c4d-1111-4f00-9000-000000000002', N'Laneway Central Hotel', N'Melbourne', N'Australia', 245.00, 24, @seededAtUtc, NULL, 0);
END

IF NOT EXISTS (SELECT 1 FROM dbo.Hotels WHERE Name = N'Riverfront Brisbane')
BEGIN
    INSERT INTO dbo.Hotels (Id, Name, City, Country, NightlyRate, AvailableRooms, CreatedAtUtc, UpdatedAtUtc, IsDeleted)
    VALUES ('2b2a3c4d-1111-4f00-9000-000000000003', N'Riverfront Brisbane', N'Brisbane', N'Australia', 275.00, 16, @seededAtUtc, NULL, 0);
END
GO
