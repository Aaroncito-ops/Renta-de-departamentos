USE master;
GO

IF EXISTS (SELECT name FROM sys.databases WHERE name = 'RentaDepartamentos')
BEGIN
    ALTER DATABASE RentaDepartamentos SET SINGLE_USER WITH ROLLBACK IMMEDIATE;
    DROP DATABASE RentaDepartamentos;
END
GO

CREATE DATABASE RentaDepartamentos;
GO

USE RentaDepartamentos;
GO

CREATE TABLE Departamentos (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    Direccion NVARCHAR(150) NOT NULL,
    Colonia NVARCHAR(100) NOT NULL,
    Ciudad NVARCHAR(100) NOT NULL,
    Habitaciones INT NOT NULL,
    Banios INT NOT NULL,
    PrecioRenta DECIMAL(10,2) NOT NULL,
    Estado NVARCHAR(30) NOT NULL,
    Arrendatario NVARCHAR(120) NULL,
    FechaInicioRenta DATE NULL
);
GO

INSERT INTO Departamentos
(Direccion, Colonia, Ciudad, Habitaciones, Banios, PrecioRenta, Estado, Arrendatario, FechaInicioRenta)
VALUES
('Calle 21 #145', 'Francisco de Montejo', 'Mérida', 2, 1, 6500.00, 'Disponible', NULL, NULL),
('Av. Itzáes #300', 'Centro', 'Mérida', 1, 1, 4800.00, 'Rentado', 'Carlos Pérez', '2026-06-01'),
('Calle 60 #210', 'Chuburná', 'Mérida', 3, 2, 8500.00, 'Mantenimiento', NULL, NULL),
('Calle 50 #87', 'Las Américas', 'Mérida', 2, 1, 7000.00, 'Disponible', NULL, NULL),
('Calle 19 #92', 'Altabrisa', 'Mérida', 3, 2, 12000.00, 'Disponible', NULL, NULL);
GO

SELECT * FROM Departamentos;
GO