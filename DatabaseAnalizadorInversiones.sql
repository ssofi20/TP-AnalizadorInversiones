-- 1. Crear la base de datos
CREATE DATABASE AnalizadorInversiones;
GO

USE AnalizadorInversiones;
GO

-- 2. Creacion de la tabla de Bancos
CREATE TABLE Bancos (
    BancoID INT IDENTITY(1,1),
    Nombre VARCHAR(100) NOT NULL UNIQUE,
    CONSTRAINT PK_BANCOS PRIMARY KEY (BancoID)
);
GO

-- 3. Insertar los bancos sugeridos 
INSERT INTO Bancos (Nombre) VALUES
('Banco Provincia'),
('Banco Nación'),
('Banco Hipotecario');
GO

-- 4. Creacion de la tabla para las tasas históricas (guardará cada tasa anual que el usuario ingrese)
CREATE TABLE TasasHistoricas (
    TasaID INT PRIMARY KEY IDENTITY(1,1),
    BancoID INT NOT NULL,
    Anio INT NOT NULL, 
    TasaAnual DECIMAL(10, 4) NOT NULL, 
    FechaRegistro DATETIME DEFAULT GETDATE(),
    CONSTRAINT FK_TasasHistoricas_Bancos FOREIGN KEY (BancoID) REFERENCES Bancos(BancoID)
);
GO

-- 5. Procedimiento almacenado para insertar tasas
CREATE PROCEDURE sp_InsertarTasaHistorica
    @NombreBanco VARCHAR(100),
    @Anio INT,
    @TasaAnual DECIMAL(10, 4)
AS
BEGIN
    DECLARE @BancoID INT;
    SELECT @BancoID = BancoID FROM Bancos WHERE Nombre = @NombreBanco;

    IF @BancoID IS NOT NULL
    BEGIN
        INSERT INTO TasasHistoricas (BancoID, Anio, TasaAnual)
        VALUES (@BancoID, @Anio, @TasaAnual);
    END
END;
GO