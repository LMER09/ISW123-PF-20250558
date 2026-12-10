USE master;
GO
DROP DATABASE IF EXISTS Cine_Centro_Comercial;
GO
CREATE DATABASE Cine_Centro_Comercial;
GO
USE Cine_Centro_Comercial;
GO

--TABLA PELICULA ------------------------------------
CREATE TABLE Pelicula (
 Id            INT IDENTITY(1,1) NOT NULL,
 Titulo        NVARCHAR(100)     NOT NULL,
 DuracionMin   INT               NOT NULL,
 Clasificacion NVARCHAR(10)      NOT NULL,
 CONSTRAINT PK_Pelicula PRIMARY KEY (Id),
 CONSTRAINT CK_Pelicula_DuracionMin CHECK (DuracionMin > 0)
);
GO

--TABLA SALA (Tipo: 1 Normal, 2 TresD, 3 Vip) --------
CREATE TABLE Sala (
 Id              INT IDENTITY(1,1) NOT NULL,
 Nombre          NVARCHAR(50)      NOT NULL,
 Tipo            INT               NOT NULL,
 Filas           INT               NOT NULL,
 AsientosPorFila INT               NOT NULL,
 CONSTRAINT PK_Sala PRIMARY KEY (Id),
 CONSTRAINT UQ_Sala_Nombre UNIQUE (Nombre),
 CONSTRAINT CK_Sala_Tipo CHECK (Tipo IN (1, 2, 3)),
 CONSTRAINT CK_Sala_Filas CHECK (Filas > 0),
 CONSTRAINT CK_Sala_AsientosPorFila CHECK (AsientosPorFila > 0)
);
GO

--TABLA ASIENTO -------------------------------------
CREATE TABLE Asiento (
 Id     INT IDENTITY(1,1) NOT NULL,
 SalaId INT               NOT NULL,
 Fila   CHAR(1)           NOT NULL,
 Numero INT               NOT NULL,
 CONSTRAINT PK_Asiento PRIMARY KEY (Id),
 CONSTRAINT UQ_Asiento_Sala_Fila_Numero UNIQUE (SalaId, Fila, Numero),
 CONSTRAINT CK_Asiento_Numero CHECK (Numero > 0),
 CONSTRAINT FK_Asiento_Sala FOREIGN KEY (SalaId) REFERENCES Sala(Id)
);
GO

--TABLA FUNCION -------------------------------------
CREATE TABLE Funcion (
 Id         INT IDENTITY(1,1) NOT NULL,
 PeliculaId INT               NOT NULL,
 SalaId     INT               NOT NULL,
 FechaHora  DATETIME2         NOT NULL,
 CONSTRAINT PK_Funcion PRIMARY KEY (Id),
 CONSTRAINT FK_Funcion_Pelicula FOREIGN KEY (PeliculaId) REFERENCES Pelicula(Id),
 CONSTRAINT FK_Funcion_Sala FOREIGN KEY (SalaId) REFERENCES Sala(Id)
);
GO

--TABLA BOLETO (TipoCliente: 1 Adulto, 2 Menores, 3 TerceraEdad)
CREATE TABLE Boleto (
 Id          INT IDENTITY(1,1) NOT NULL,
 FuncionId   INT               NOT NULL,
 AsientoId   INT               NOT NULL,
 TipoCliente INT               NOT NULL,
 Precio      DECIMAL(8,2)      NOT NULL,
 FechaVenta  DATETIME2         NOT NULL
 CONSTRAINT DF_Boleto_FechaVenta DEFAULT SYSDATETIME(),
 CONSTRAINT PK_Boleto PRIMARY KEY (Id),
 CONSTRAINT UQ_Boleto_Funcion_Asiento UNIQUE (FuncionId, AsientoId),
 CONSTRAINT CK_Boleto_TipoCliente CHECK (TipoCliente IN (1, 2, 3)),
 CONSTRAINT CK_Boleto_Precio CHECK (Precio >= 0),
 CONSTRAINT FK_Boleto_Funcion FOREIGN KEY (FuncionId) REFERENCES Funcion(Id),
 CONSTRAINT FK_Boleto_Asiento FOREIGN KEY (AsientoId) REFERENCES Asiento(Id)
);
GO
--TABLA EMPLEADO (Rol: 1 Cajero, 2 Administrador) ---
CREATE TABLE Empleado (
 Id      INT IDENTITY(1,1) NOT NULL,
 Nombre  NVARCHAR(100)     NOT NULL,
 Usuario NVARCHAR(30)      NOT NULL,
 Clave   NVARCHAR(50)      NOT NULL,
 Rol     INT               NOT NULL,
 CONSTRAINT PK_Empleado PRIMARY KEY (Id),
 CONSTRAINT UQ_Empleado_Usuario UNIQUE (Usuario),
 CONSTRAINT CK_Empleado_Rol CHECK (Rol IN (1, 2))
);
GO

--Primer administrador, para poder entrar al sistema la primera vez
INSERT INTO Empleado (Nombre, Usuario, Clave, Rol)
VALUES (N'Administrador', N'admin', N'admin123', 2);
GO
SELECT * FROM Empleado;