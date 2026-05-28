USE master;
GO

IF NOT EXISTS (SELECT name FROM sys.databases WHERE name = 'SegurosLafiseDB')
BEGIN
    CREATE DATABASE SegurosLafiseDB;
END
GO

USE SegurosLafiseDB;
GO

IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'Clientes')
BEGIN
    CREATE TABLE Clientes (
        Id             INT           NOT NULL IDENTITY(1,1) PRIMARY KEY,
        Nombre         NVARCHAR(150) NOT NULL,
        Identificacion NVARCHAR(20)  NOT NULL,
        Correo         NVARCHAR(200) NOT NULL,
        CONSTRAINT UQ_Clientes_Identificacion UNIQUE (Identificacion)
    );
END
GO

IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'Vehiculos')
BEGIN
    CREATE TABLE Vehiculos (
        Id             INT             NOT NULL IDENTITY(1,1) PRIMARY KEY,
        Placa          NVARCHAR(20)    NOT NULL,
        Marca          NVARCHAR(100)   NOT NULL,
        Modelo         NVARCHAR(100)   NOT NULL,
        Anio           INT             NOT NULL,
        ValorComercial DECIMAL(18,2)   NOT NULL
    );
END
GO

IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'Coberturas')
BEGIN
    CREATE TABLE Coberturas (
        Id             INT           NOT NULL IDENTITY(1,1) PRIMARY KEY,
        Nombre         NVARCHAR(150) NOT NULL,
        MontoCobertura DECIMAL(18,2) NOT NULL
    );
END
GO

IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'Polizas')
BEGIN
    CREATE TABLE Polizas (
        Id            INT           NOT NULL IDENTITY(1,1) PRIMARY KEY,
        NumeroPoliza  NVARCHAR(30)  NOT NULL,
        ClienteId     INT           NOT NULL,
        VehiculoId    INT           NOT NULL,
        FechaEmision  DATETIME2     NOT NULL,
        SumaAsegurada DECIMAL(18,2) NOT NULL,
        PrimaTotal    DECIMAL(18,2) NOT NULL,
        CONSTRAINT UQ_Polizas_NumeroPoliza UNIQUE (NumeroPoliza),
        CONSTRAINT FK_Polizas_Clientes  FOREIGN KEY (ClienteId)  REFERENCES Clientes(Id),
        CONSTRAINT FK_Polizas_Vehiculos FOREIGN KEY (VehiculoId) REFERENCES Vehiculos(Id)
    );
END
GO

IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'PolizaCoberturas')
BEGIN
    CREATE TABLE PolizaCoberturas (
        PolizaId    INT NOT NULL,
        CoberturaId INT NOT NULL,
        CONSTRAINT PK_PolizaCoberturas PRIMARY KEY (PolizaId, CoberturaId),
        CONSTRAINT FK_PolizaCoberturas_Polizas    FOREIGN KEY (PolizaId)    REFERENCES Polizas(Id),
        CONSTRAINT FK_PolizaCoberturas_Coberturas FOREIGN KEY (CoberturaId) REFERENCES Coberturas(Id)
    );
END
GO

IF NOT EXISTS (SELECT 1 FROM Coberturas)
BEGIN
    INSERT INTO Coberturas (Nombre, MontoCobertura) VALUES
        ('Robo',                   1500.00),
        ('Choque',                 2000.00),
        ('Responsabilidad Civil',  1000.00),
        ('Daños Naturales',         800.00),
        ('Asistencia Vial',         300.00);
END
GO

IF NOT EXISTS (SELECT 1 FROM Clientes)
BEGIN
    INSERT INTO Clientes (Nombre, Identificacion, Correo) VALUES
        ('Juan Carlos Pérez',     '0801199012345', 'jcperez@email.com'),
        ('María López Rodríguez', '0501198067890', 'mlopez@email.com'),
        ('Empresa ABC S.A.',      'RTN-1234567890','admin@empresaabc.com');
END
GO

PRINT 'Script ejecutado correctamente.';
