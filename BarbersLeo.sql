SET QUOTED_IDENTIFIER ON;
GO

IF DB_ID(N'BarbersLeoDB') IS NOT NULL
BEGIN
    ALTER DATABASE BarbersLeoDB SET SINGLE_USER WITH ROLLBACK IMMEDIATE;
    DROP DATABASE BarbersLeoDB;
END
GO

CREATE DATABASE BarbersLeoDB;
GO

USE BarbersLeoDB;
GO

CREATE TABLE Usuarios
(
    Id INT IDENTITY(1, 1) NOT NULL,
    Correo NVARCHAR(120) NOT NULL,
    ClaveHash NVARCHAR(200) NOT NULL,
    Rol NVARCHAR(40) NOT NULL,
    CONSTRAINT PK_Usuarios PRIMARY KEY (Id),
    CONSTRAINT UQ_Usuarios_Correo UNIQUE (Correo)
);
GO

CREATE TABLE Clientes
(
    Id INT IDENTITY(1, 1) NOT NULL,
    Documento NVARCHAR(15) NULL,
    Nombre NVARCHAR(100) NOT NULL,
    Telefono NVARCHAR(20) NOT NULL,
    Correo NVARCHAR(120) NOT NULL,
    UsuarioId INT NULL,
    CONSTRAINT PK_Clientes PRIMARY KEY (Id),
    CONSTRAINT UQ_Clientes_Documento UNIQUE (Documento),
    CONSTRAINT FK_Clientes_Usuarios FOREIGN KEY (UsuarioId)
        REFERENCES Usuarios (Id)
);
GO

CREATE UNIQUE INDEX UQ_Clientes_UsuarioId ON Clientes (UsuarioId) WHERE UsuarioId IS NOT NULL;
GO

CREATE TABLE Especialidades
(
    Id INT IDENTITY(1, 1) NOT NULL,
    Nombre NVARCHAR(40) NOT NULL,
    CONSTRAINT PK_Especialidades PRIMARY KEY (Id),
    CONSTRAINT UQ_Especialidades_Nombre UNIQUE (Nombre)
);
GO

CREATE TABLE Estilistas
(
    Id INT IDENTITY(1, 1) NOT NULL,
    Nombre NVARCHAR(100) NOT NULL,
    Especialidad NVARCHAR(40) NOT NULL,
    Imagen NVARCHAR(200) NULL,
    UsuarioId INT NOT NULL,
    CONSTRAINT PK_Estilistas PRIMARY KEY (Id),
    CONSTRAINT UQ_Estilistas_UsuarioId UNIQUE (UsuarioId),
    CONSTRAINT FK_Estilistas_Usuarios FOREIGN KEY (UsuarioId)
        REFERENCES Usuarios (Id)
);
GO

CREATE TABLE Servicios
(
    Id INT IDENTITY(1, 1) NOT NULL,
    Nombre NVARCHAR(40) NOT NULL,
    Descripcion NVARCHAR(240) NULL,
    Precio DECIMAL(8, 2) NOT NULL,
    Imagen NVARCHAR(200) NULL,
    DuracionMinutos INT NOT NULL,
    Activo BIT NOT NULL,
    CONSTRAINT PK_Servicios PRIMARY KEY (Id),
    CONSTRAINT UQ_Servicios_Nombre UNIQUE (Nombre),
    CONSTRAINT CK_Servicios_Precio CHECK (Precio > 0),
    CONSTRAINT CK_Servicios_Duracion CHECK (DuracionMinutos BETWEEN 10 AND 240)
);
GO

CREATE TABLE Horarios
(
    Id INT IDENTITY(1, 1) NOT NULL,
    EstilistaId INT NOT NULL,
    DiaSemana INT NOT NULL,
    HoraInicio TIME(0) NOT NULL,
    HoraFin TIME(0) NOT NULL,
    CONSTRAINT PK_Horarios PRIMARY KEY (Id),
    CONSTRAINT FK_Horarios_Estilistas FOREIGN KEY (EstilistaId)
        REFERENCES Estilistas (Id),
    CONSTRAINT UQ_Horarios_Estilista_Dia UNIQUE (EstilistaId, DiaSemana),
    CONSTRAINT CK_Horarios_Dia CHECK (DiaSemana BETWEEN 1 AND 7),
    CONSTRAINT CK_Horarios_Rango CHECK (HoraInicio < HoraFin)
);
GO

CREATE TABLE Citas
(
    Id INT IDENTITY(1, 1) NOT NULL,
    ClienteId INT NOT NULL,
    EstilistaId INT NOT NULL,
    FechaHora DATETIME2(0) NOT NULL,
    ServicioId INT NOT NULL,
    Precio DECIMAL(8, 2) NOT NULL,
    DuracionMinutos INT NOT NULL,
    Estado NVARCHAR(20) NOT NULL,
    Pago NVARCHAR(20) NOT NULL,
    CONSTRAINT PK_Citas PRIMARY KEY (Id),
    CONSTRAINT FK_Citas_Clientes FOREIGN KEY (ClienteId)
        REFERENCES Clientes (Id),
    CONSTRAINT FK_Citas_Estilistas FOREIGN KEY (EstilistaId)
        REFERENCES Estilistas (Id),
    CONSTRAINT FK_Citas_Servicios FOREIGN KEY (ServicioId)
        REFERENCES Servicios (Id),
    CONSTRAINT CK_Citas_Precio CHECK (Precio > 0),
    CONSTRAINT CK_Citas_Duracion CHECK (DuracionMinutos BETWEEN 10 AND 240),
    CONSTRAINT CK_Citas_Estado CHECK (Estado IN (N'Reservada', N'Atendida', N'No asistió')),
    CONSTRAINT CK_Citas_Pago CHECK (Pago IN (N'Pendiente', N'Pagado'))
);
GO

-- Clave de prueba: Salon2026!
INSERT INTO Usuarios (Correo, ClaveHash, Rol)
VALUES
    (N'recepcion@barbersleo.pe', N'$2a$11$bN0/7fkp1DA87k7DMmAoxe0yecGgTGsZMvADv3tJYSvMOWt6/fZu.', N'Recepcionista'),
    (N'ana@barbersleo.pe', N'$2a$11$bN0/7fkp1DA87k7DMmAoxe0yecGgTGsZMvADv3tJYSvMOWt6/fZu.', N'Estilista'),
    (N'luis@barbersleo.pe', N'$2a$11$bN0/7fkp1DA87k7DMmAoxe0yecGgTGsZMvADv3tJYSvMOWt6/fZu.', N'Estilista'),
    (N'camila@barbersleo.pe', N'$2a$11$bN0/7fkp1DA87k7DMmAoxe0yecGgTGsZMvADv3tJYSvMOWt6/fZu.', N'Cliente');
GO

INSERT INTO Clientes (Documento, Nombre, Telefono, Correo, UsuarioId)
VALUES
    (N'70123456', N'Camila Rojas', N'+51 987111222', N'camila@barbersleo.pe', 4),
    (N'71234567', N'Jorge Medina', N'+51 987333444', N'jorge.medina@correo.com', NULL),
    (N'72345678', N'Sofía Delgado', N'+51 987555666', N'sofia.delgado@correo.com', NULL);
GO

INSERT INTO Especialidades (Nombre)
VALUES
    (N'Corte'),
    (N'Color'),
    (N'Barba');
GO

INSERT INTO Estilistas (Nombre, Especialidad, UsuarioId)
VALUES
    (N'Ana Torres', N'Color', 2),
    (N'Luis Paredes', N'Corte', 3);
GO

INSERT INTO Servicios (Nombre, Descripcion, Precio, DuracionMinutos, Activo)
VALUES
    (N'Corte', N'Corte clásico o a tijera, con acabado en el sillón.', 25.00, 30, 1),
    (N'Barba', N'Perfilado de barba y bigote.', 15.00, 20, 1),
    (N'Tinte', N'Color de cabello, con tiempo de pose incluido.', 80.00, 90, 1),
    (N'Peinado', N'Peinado para un evento o un cambio de look.', 45.00, 45, 1),
    (N'Alisado', N'Tratamiento de alisado sobre el cabello.', 120.00, 120, 1);
GO

INSERT INTO Horarios (EstilistaId, DiaSemana, HoraInicio, HoraFin)
SELECT e.Id, d.Dia, '09:00', '19:00'
FROM Estilistas e
CROSS JOIN (VALUES (1), (2), (3), (4), (5), (6)) d (Dia);
GO

INSERT INTO Citas (ClienteId, EstilistaId, FechaHora, ServicioId, Precio, DuracionMinutos, Estado, Pago)
VALUES
    (1, 1, '2026-12-02T10:00:00', 1, 25.00, 30, N'Reservada', N'Pendiente'),
    (2, 1, '2026-12-02T11:30:00', 3, 80.00, 90, N'Reservada', N'Pendiente'),
    (3, 2, '2026-12-03T16:00:00', 2, 15.00, 20, N'Reservada', N'Pendiente'),
    (1, 2, '2026-11-28T09:00:00', 1, 25.00, 30, N'Atendida', N'Pagado'),
    (2, 1, '2026-11-29T15:00:00', 4, 45.00, 45, N'Atendida', N'Pendiente');
GO
