-- Baza HotelHubDB sa tabelom Reservations
IF DB_ID(N'HotelHubDB') IS NULL
    CREATE DATABASE HotelHubDB;
GO
USE HotelHubDB;
GO
DROP TABLE IF EXISTS Reservations;
GO
CREATE TABLE Reservations (
    IdReservation INT IDENTITY(1,1) PRIMARY KEY,
    Guest         NVARCHAR(100) NOT NULL,
    RoomType      NVARCHAR(50)  NOT NULL,
    CheckIn       DATETIME2     NOT NULL,
    Nights        INT           NOT NULL,
    PricePerNight DECIMAL(10,2) NOT NULL
);
GO
INSERT INTO Reservations (Guest, RoomType, CheckIn, Nights, PricePerNight) VALUES
    (N'Marko Petrović', N'Tip sobe 1', '2026-12-04', 3, 4500),
    (N'Jelena Jovanović', N'Tip sobe 2', '2026-12-12', 7, 3000),
    (N'Nikola Ilić', N'Tip sobe 3', '2026-12-20', 2, 4000),
    (N'Ana Đorđević', N'Tip sobe 4', '2026-12-27', 10, 6500),
    (N'Stefan Marić', N'Tip sobe 5', '2027-01-17', 5, 3200),
    (N'Milica Kovačević', N'Tip sobe 6', '2027-02-06', 8, 1200);
GO
