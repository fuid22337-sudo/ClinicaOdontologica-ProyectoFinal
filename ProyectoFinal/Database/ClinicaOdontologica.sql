IF DB_ID(N'ClinicaOdontologica') IS NOT NULL
BEGIN
    ALTER DATABASE ClinicaOdontologica SET SINGLE_USER WITH ROLLBACK IMMEDIATE;
    DROP DATABASE ClinicaOdontologica;
END;
GO

CREATE DATABASE ClinicaOdontologica;
GO

USE ClinicaOdontologica;
GO

CREATE TABLE dbo.Clientes
(
    Id int IDENTITY(1,1) NOT NULL CONSTRAINT PK_Clientes PRIMARY KEY,
    Nombre nvarchar(120) NOT NULL,
    Telefono nvarchar(30) NOT NULL,
    Correo nvarchar(120) NOT NULL CONSTRAINT DF_Clientes_Correo DEFAULT N'',
    EsFrecuente bit NOT NULL CONSTRAINT DF_Clientes_EsFrecuente DEFAULT 0,
    Activo bit NOT NULL CONSTRAINT DF_Clientes_Activo DEFAULT 1
);
GO

CREATE TABLE dbo.Pacientes
(
    Id int IDENTITY(1,1) NOT NULL CONSTRAINT PK_Pacientes PRIMARY KEY,
    Nombre nvarchar(120) NOT NULL,
    NotasClinicas nvarchar(250) NOT NULL CONSTRAINT DF_Pacientes_Notas DEFAULT N'Sin alergias registradas',
    IdCliente int NOT NULL,
    Activo bit NOT NULL CONSTRAINT DF_Pacientes_Activo DEFAULT 1,
    CONSTRAINT FK_Pacientes_Clientes FOREIGN KEY (IdCliente) REFERENCES dbo.Clientes(Id)
);
GO

CREATE TABLE dbo.Servicios
(
    Id int IDENTITY(1,1) NOT NULL CONSTRAINT PK_Servicios PRIMARY KEY,
    Nombre nvarchar(120) NOT NULL,
    PrecioBase decimal(12,2) NOT NULL,
    Activo bit NOT NULL CONSTRAINT DF_Servicios_Activo DEFAULT 1,
    CONSTRAINT CK_Servicios_PrecioBase CHECK (PrecioBase >= 0)
);
GO

CREATE TABLE dbo.Tecnicos
(
    Id int IDENTITY(1,1) NOT NULL CONSTRAINT PK_Tecnicos PRIMARY KEY,
    Nombre nvarchar(120) NOT NULL,
    Especialidad nvarchar(100) NOT NULL CONSTRAINT DF_Tecnicos_Especialidad DEFAULT N'Odontología General',
    Activo bit NOT NULL CONSTRAINT DF_Tecnicos_Activo DEFAULT 1
);
GO

CREATE TABLE dbo.Citas
(
    Id int IDENTITY(1,1) NOT NULL CONSTRAINT PK_Citas PRIMARY KEY,
    IdCliente int NOT NULL,
    IdPaciente int NOT NULL,
    IdServicio int NOT NULL,
    IdTecnico int NOT NULL,
    FechaHora datetime2(0) NOT NULL,
    Estatus nvarchar(20) NOT NULL CONSTRAINT DF_Citas_Estatus DEFAULT N'Pendiente',
    DuracionMinutos int NOT NULL CONSTRAINT DF_Citas_Duracion DEFAULT 60,
    TipoServicio nvarchar(20) NOT NULL CONSTRAINT DF_Citas_TipoServicio DEFAULT N'Estandar',
    Diagnostico nvarchar(500) NOT NULL CONSTRAINT DF_Citas_Diagnostico DEFAULT N'',
    CantidadInsumos int NOT NULL CONSTRAINT DF_Citas_CantidadInsumos DEFAULT 1,
    Subtotal decimal(12,2) NOT NULL CONSTRAINT DF_Citas_Subtotal DEFAULT 0,
    Impuesto decimal(12,2) NOT NULL CONSTRAINT DF_Citas_Impuesto DEFAULT 0,
    Total decimal(12,2) NOT NULL CONSTRAINT DF_Citas_Total DEFAULT 0,
    CONSTRAINT FK_Citas_Clientes FOREIGN KEY (IdCliente) REFERENCES dbo.Clientes(Id),
    CONSTRAINT FK_Citas_Pacientes FOREIGN KEY (IdPaciente) REFERENCES dbo.Pacientes(Id),
    CONSTRAINT FK_Citas_Servicios FOREIGN KEY (IdServicio) REFERENCES dbo.Servicios(Id),
    CONSTRAINT FK_Citas_Tecnicos FOREIGN KEY (IdTecnico) REFERENCES dbo.Tecnicos(Id),
    CONSTRAINT CK_Citas_Estatus CHECK (Estatus IN (N'Pendiente', N'En Proceso', N'Finalizada', N'Cancelada')),
    CONSTRAINT CK_Citas_TipoServicio CHECK (TipoServicio IN (N'Estandar', N'Urgente', N'Garantia')),
    CONSTRAINT CK_Citas_Duracion CHECK (DuracionMinutos > 0),
    CONSTRAINT CK_Citas_CantidadInsumos CHECK (CantidadInsumos > 0)
);
GO

CREATE INDEX IX_Citas_Tecnico_FechaHora ON dbo.Citas(IdTecnico, FechaHora) INCLUDE (Estatus, DuracionMinutos);
GO

-- Datos de prueba realistas
INSERT INTO dbo.Clientes (Nombre, Telefono, Correo, EsFrecuente) VALUES
(N'Mariana López Estrada', N'449-123-4567', N'mariana.lopez@correo.com', 1),
(N'Carlos Alberto Mendoza', N'449-987-6543', N'cmendoza@correo.com', 0),
(N'Sofía Ramírez Galván', N'449-456-7890', N'sofia.ramirez@correo.com', 1),
(N'Jorge Luis Navarro', N'449-321-0987', N'jnavarro@correo.com', 0);

INSERT INTO dbo.Pacientes (Nombre, NotasClinicas, IdCliente) VALUES
(N'Mariana López Estrada', N'Titular - Sensibilidad dental leve', 1),
(N'Mateo López', N'Menor de edad - Ortodoncia preventiva', 1),
(N'Carlos Alberto Mendoza', N'Alergia a la penicilina', 2),
(N'Sofía Ramírez Galván', N'Titular - Control semestral', 3),
(N'Jorge Luis Navarro', N'Hipertensión controlada', 4);

INSERT INTO dbo.Servicios (Nombre, PrecioBase) VALUES
(N'Consulta de Valoración y Diagnóstico', 450.00),
(N'Profilaxis Dental (Limpieza Ultrasónica)', 750.00),
(N'Resina Compuesta Fotocurable', 950.00),
(N'Endodoncia Unirradicular', 2800.00),
(N'Extracción Simple', 850.00),
(N'Blanqueamiento Clínico LED', 3200.00);

INSERT INTO dbo.Tecnicos (Nombre, Especialidad) VALUES
(N'Dra. Valeria Domínguez', N'Odontología General y Estética'),
(N'Dr. Fernando Ríos', N'Endodoncia y Cirugía'),
(N'Dra. Camila Ortiz', N'Odontopediatría');

INSERT INTO dbo.Citas (IdCliente, IdPaciente, IdServicio, IdTecnico, FechaHora, Estatus, DuracionMinutos, TipoServicio, Diagnostico, CantidadInsumos, Subtotal, Impuesto, Total) VALUES
(1, 1, 2, 1, DATEADD(HOUR, 10, CAST(CAST(GETDATE() AS date) AS datetime2(0))), N'Finalizada', 60, N'Estandar', N'Limpieza general sin caries activas', 1, 712.50, 114.00, 826.50),
(2, 3, 3, 1, DATEADD(HOUR, 12, CAST(CAST(GETDATE() AS date) AS datetime2(0))), N'En Proceso', 60, N'Urgente', N'Fractura en premolar superior derecho', 2, 1140.00, 182.40, 1322.40),
(3, 4, 1, 3, DATEADD(HOUR, 16, CAST(CAST(GETDATE() AS date) AS datetime2(0))), N'Pendiente', 45, N'Estandar', N'Revisión periódica', 1, 427.50, 68.40, 495.90),
(4, 5, 5, 2, DATEADD(DAY, -1, DATEADD(HOUR, 11, CAST(CAST(GETDATE() AS date) AS datetime2(0)))), N'Cancelada', 60, N'Estandar', N'Cancelada por el paciente', 1, 850.00, 136.00, 986.00);
GO