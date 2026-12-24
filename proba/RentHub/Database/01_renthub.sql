-- Baza RentHubDB sa tabelom Rentals
IF DB_ID(N'RentHubDB') IS NULL
    CREATE DATABASE RentHubDB;
GO
USE RentHubDB;
GO
DROP TABLE IF EXISTS Rentals;
GO
CREATE TABLE Rentals (
    IdRental    INT IDENTITY(1,1) PRIMARY KEY,
    Customer    NVARCHAR(100) NOT NULL,
    CarModel    NVARCHAR(50)  NOT NULL,
    StartDate   DATETIME2     NOT NULL,
    Days        INT           NOT NULL,
    PricePerDay DECIMAL(10,2) NOT NULL
);
GO
INSERT INTO Rentals (Customer, CarModel, StartDate, Days, PricePerDay) VALUES
    (N'Marko Petrović', N'Škoda Octavia', '2026-12-04', 3, 4500),
    (N'Jelena Jovanović', N'Fiat 500', '2026-12-12', 7, 3000),
    (N'Nikola Ilić', N'VW Golf', '2026-12-20', 2, 4000),
    (N'Ana Đorđević', N'Toyota RAV4', '2026-12-27', 10, 6500),
    (N'Stefan Marić', N'Renault Clio', '2027-01-17', 5, 3200),
    (N'Milica Kovačević', N'Opel Astra', '2027-02-06', 8, 1200);
GO
