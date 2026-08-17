-- BASE DE DATOS
-- SISTEMA DE GESTION DE RECICLAJE

IF DB_ID('SistemaReciclaje') IS NULL
BEGIN
    CREATE DATABASE SistemaReciclaje;
END
GO

USE SistemaReciclaje;
GO


-- TABLA USUARIOS

CREATE TABLE Usuarios
(
    UsuarioID INT IDENTITY(1,1) PRIMARY KEY,
    Nombre VARCHAR(100) NOT NULL,
    Correo VARCHAR(100) NOT NULL,
    Clave VARCHAR(50) NOT NULL,
    Puntos INT NOT NULL DEFAULT 0
);
GO


-- TABLA MATERIALES

CREATE TABLE Materiales
(
    MaterialID INT IDENTITY(1,1) PRIMARY KEY,
    Nombre VARCHAR(50) NOT NULL,
    PuntosPorKg INT NOT NULL
);
GO


-- TABLA RECICLAJES

CREATE TABLE Reciclajes
(
    ReciclajeID INT IDENTITY(1,1) PRIMARY KEY,
    UsuarioID INT NOT NULL,
    MaterialID INT NOT NULL,
    CantidadKg FLOAT NOT NULL,
    Fecha DATE NOT NULL,

    CONSTRAINT FK_Reciclajes_Usuarios
        FOREIGN KEY (UsuarioID)
        REFERENCES Usuarios(UsuarioID),

    CONSTRAINT FK_Reciclajes_Materiales
        FOREIGN KEY (MaterialID)
        REFERENCES Materiales(MaterialID)
);
GO


-- TABLA RECOMPENSAS

CREATE TABLE Recompensas
(
    RecompensaID INT IDENTITY(1,1) PRIMARY KEY,
    Nombre VARCHAR(100) NOT NULL,
    PuntosNecesarios INT NOT NULL
);
GO


-- DATOS INICIALES

INSERT INTO Usuarios
(
    Nombre,
    Correo,
    Clave,
    Puntos
)
VALUES
(
    'Administrador',
    'admin@reciclaje.com',
    '1234',
    0
);
GO


INSERT INTO Materiales
(
    Nombre,
    PuntosPorKg
)
VALUES
('Plastico', 10),
('Vidrio', 8),
('Carton', 5);
GO


INSERT INTO Recompensas
(
    Nombre,
    PuntosNecesarios
)
VALUES
('Bolsa reutilizable', 50),
('Botella reutilizable', 100),
('Kit de reciclaje', 150);
GO


-- PROCEDIMIENTOS DE USUARIOS

CREATE PROCEDURE SP_ListarUsuarios
AS
BEGIN
    SELECT UsuarioID,
           Nombre,
           Correo,
           Puntos
    FROM Usuarios
    ORDER BY Nombre;
END
GO


CREATE PROCEDURE SP_AgregarUsuario
    @Nombre VARCHAR(100),
    @Correo VARCHAR(100),
    @Clave VARCHAR(50)
AS
BEGIN
    INSERT INTO Usuarios
    (
        Nombre,
        Correo,
        Clave
    )
    VALUES
    (
        @Nombre,
        @Correo,
        @Clave
    );
END
GO


CREATE PROCEDURE SP_ConsultarUsuario
    @UsuarioID INT
AS
BEGIN
    SELECT UsuarioID,
           Nombre,
           Correo,
           Puntos
    FROM Usuarios
    WHERE UsuarioID = @UsuarioID;
END
GO


CREATE PROCEDURE SP_ActualizarUsuario
    @UsuarioID INT,
    @Nombre VARCHAR(100),
    @Correo VARCHAR(100),
    @Clave VARCHAR(50)
AS
BEGIN
    UPDATE Usuarios
    SET Nombre = @Nombre,
        Correo = @Correo,
        Clave = @Clave
    WHERE UsuarioID = @UsuarioID;
END
GO


CREATE PROCEDURE SP_EliminarUsuario
    @UsuarioID INT
AS
BEGIN
    DELETE FROM Usuarios
    WHERE UsuarioID = @UsuarioID;
END
GO


CREATE PROCEDURE SP_ValidarLogin
    @Correo VARCHAR(100),
    @Clave VARCHAR(50)
AS
BEGIN
    SELECT UsuarioID,
           Nombre,
           Correo,
           Puntos
    FROM Usuarios
    WHERE Correo = @Correo
      AND Clave = @Clave;
END
GO


-- PROCEDIMIENTOS DE MATERIALES

CREATE PROCEDURE SP_ListarMateriales
AS
BEGIN
    SELECT MaterialID,
           Nombre,
           PuntosPorKg
    FROM Materiales
    ORDER BY Nombre;
END
GO


CREATE PROCEDURE SP_AgregarMaterial
    @Nombre VARCHAR(50),
    @PuntosPorKg INT
AS
BEGIN
    INSERT INTO Materiales
    (
        Nombre,
        PuntosPorKg
    )
    VALUES
    (
        @Nombre,
        @PuntosPorKg
    );
END
GO


CREATE PROCEDURE SP_ConsultarMaterial
    @MaterialID INT
AS
BEGIN
    SELECT MaterialID,
           Nombre,
           PuntosPorKg
    FROM Materiales
    WHERE MaterialID = @MaterialID;
END
GO


CREATE PROCEDURE SP_ActualizarMaterial
    @MaterialID INT,
    @Nombre VARCHAR(50),
    @PuntosPorKg INT
AS
BEGIN
    UPDATE Materiales
    SET Nombre = @Nombre,
        PuntosPorKg = @PuntosPorKg
    WHERE MaterialID = @MaterialID;
END
GO


CREATE PROCEDURE SP_EliminarMaterial
    @MaterialID INT
AS
BEGIN
    DELETE FROM Materiales
    WHERE MaterialID = @MaterialID;
END
GO


-- PROCEDIMIENTOS DE RECICLAJES

CREATE PROCEDURE SP_ListarReciclajes
AS
BEGIN
    SELECT R.ReciclajeID,
           U.Nombre AS Usuario,
           M.Nombre AS Material,
           R.CantidadKg,
           R.Fecha
    FROM Reciclajes R
    INNER JOIN Usuarios U
        ON R.UsuarioID = U.UsuarioID
    INNER JOIN Materiales M
        ON R.MaterialID = M.MaterialID
    ORDER BY R.Fecha DESC;
END
GO


CREATE PROCEDURE SP_AgregarReciclaje
    @UsuarioID INT,
    @MaterialID INT,
    @CantidadKg FLOAT,
    @Fecha DATE
AS
BEGIN
    DECLARE @PuntosPorKg INT;
    DECLARE @PuntosGanados INT;

    SELECT @PuntosPorKg = PuntosPorKg
    FROM Materiales
    WHERE MaterialID = @MaterialID;

    SET @PuntosGanados =
        CAST(@CantidadKg * @PuntosPorKg AS INT);

    INSERT INTO Reciclajes
    (
        UsuarioID,
        MaterialID,
        CantidadKg,
        Fecha
    )
    VALUES
    (
        @UsuarioID,
        @MaterialID,
        @CantidadKg,
        @Fecha
    );

    UPDATE Usuarios
    SET Puntos = Puntos + @PuntosGanados
    WHERE UsuarioID = @UsuarioID;
END
GO


CREATE PROCEDURE SP_ConsultarReciclaje
    @ReciclajeID INT
AS
BEGIN
    SELECT ReciclajeID,
           UsuarioID,
           MaterialID,
           CantidadKg,
           Fecha
    FROM Reciclajes
    WHERE ReciclajeID = @ReciclajeID;
END
GO


-- PROCEDIMIENTOS DE RECOMPENSAS

CREATE PROCEDURE SP_ListarRecompensas
AS
BEGIN
    SELECT RecompensaID,
           Nombre,
           PuntosNecesarios
    FROM Recompensas
    ORDER BY PuntosNecesarios;
END
GO


CREATE PROCEDURE SP_CanjearRecompensa
    @UsuarioID INT,
    @RecompensaID INT
AS
BEGIN
    DECLARE @PuntosUsuario INT;
    DECLARE @PuntosNecesarios INT;

    SELECT @PuntosUsuario = Puntos
    FROM Usuarios
    WHERE UsuarioID = @UsuarioID;

    SELECT @PuntosNecesarios = PuntosNecesarios
    FROM Recompensas
    WHERE RecompensaID = @RecompensaID;

    IF @PuntosUsuario >= @PuntosNecesarios
    BEGIN
        UPDATE Usuarios
        SET Puntos = Puntos - @PuntosNecesarios
        WHERE UsuarioID = @UsuarioID;

        SELECT 1 AS Resultado;
    END
    ELSE
    BEGIN
        SELECT 0 AS Resultado;
    END
END
GO


-- ESTADISTICAS

CREATE PROCEDURE SP_EstadisticasReciclaje
AS
BEGIN
    SELECT U.Nombre AS Usuario,
           SUM(R.CantidadKg) AS TotalKg
    FROM Reciclajes R
    INNER JOIN Usuarios U
        ON R.UsuarioID = U.UsuarioID
    GROUP BY U.Nombre
    ORDER BY TotalKg DESC;
END
GO