-- SQLite: recrea las tablas y datos de prueba de RestauranteApi.
-- Para usarlo: sqlite3 RestauranteDB.db < BaseDatos/script-bdrestaurante-sqlite.sql
-- Este script elimina las tablas existentes.

PRAGMA foreign_keys = OFF;

DROP TABLE IF EXISTS Reservas;
DROP TABLE IF EXISTS Usuarios;
DROP TABLE IF EXISTS Mesas;
DROP TABLE IF EXISTS Clientes;
DROP TABLE IF EXISTS Meseros;

PRAGMA foreign_keys = ON;

CREATE TABLE Meseros (
    Id INTEGER PRIMARY KEY AUTOINCREMENT,
    Dni TEXT NOT NULL UNIQUE CHECK(length(Dni) = 8),
    NombreCompleto TEXT NOT NULL CHECK(length(NombreCompleto) BETWEEN 3 AND 100),
    Telefono TEXT NOT NULL
);

CREATE TABLE Clientes (
    Id INTEGER PRIMARY KEY AUTOINCREMENT,
    Dni TEXT NOT NULL UNIQUE CHECK(length(Dni) = 8),
    NombreCompleto TEXT NOT NULL CHECK(length(NombreCompleto) BETWEEN 3 AND 100),
    Telefono TEXT NOT NULL,
    FechaRegistro TEXT NOT NULL
);

CREATE TABLE Mesas (
    Id INTEGER PRIMARY KEY AUTOINCREMENT,
    Numero INTEGER NOT NULL UNIQUE,
    Capacidad INTEGER NOT NULL CHECK(Capacidad BETWEEN 1 AND 12),
    MeseroId INTEGER NULL,
    FOREIGN KEY (MeseroId) REFERENCES Meseros (Id)
);

CREATE TABLE Reservas (
    Id INTEGER PRIMARY KEY AUTOINCREMENT,
    ClienteId INTEGER NOT NULL,
    MesaId INTEGER NOT NULL,
    FechaHora TEXT NOT NULL,
    CantidadPersonas INTEGER NOT NULL CHECK(CantidadPersonas BETWEEN 1 AND 12),
    Estado TEXT NOT NULL CHECK(Estado IN ('Confirmada', 'Cancelada', 'Finalizada')),
    FechaAtencion TEXT NULL,
    MeseroAtencionId INTEGER NULL,
    FOREIGN KEY (ClienteId) REFERENCES Clientes (Id),
    FOREIGN KEY (MesaId) REFERENCES Mesas (Id),
    FOREIGN KEY (MeseroAtencionId) REFERENCES Meseros (Id)
);

CREATE TABLE Usuarios (
    Id INTEGER PRIMARY KEY AUTOINCREMENT,
    Correo TEXT NOT NULL UNIQUE,
    ClaveHash TEXT NOT NULL,
    Rol TEXT NOT NULL CHECK(Rol IN ('ADMIN', 'MESERO', 'CLIENTE')),
    ClienteId INTEGER NULL,
    MeseroId INTEGER NULL,
    CHECK(
        (Rol = 'ADMIN' AND ClienteId IS NULL AND MeseroId IS NULL) OR
        (Rol = 'MESERO' AND ClienteId IS NULL AND MeseroId IS NOT NULL) OR
        (Rol = 'CLIENTE' AND ClienteId IS NOT NULL AND MeseroId IS NULL)
    ),
    FOREIGN KEY (ClienteId) REFERENCES Clientes (Id) ON DELETE CASCADE,
    FOREIGN KEY (MeseroId) REFERENCES Meseros (Id)
);

INSERT INTO Meseros (Id, Dni, NombreCompleto, Telefono) VALUES
    (1, '70000001', 'Carlos Ramírez', '911111111'),
    (2, '70000002', 'Lucía Torres', '922222222');

INSERT INTO Clientes (Id, Dni, NombreCompleto, Telefono, FechaRegistro) VALUES
    (1, '12345678', 'Juan Pérez', '987654321', datetime('now'));

INSERT INTO Mesas (Id, Numero, Capacidad, MeseroId) VALUES
    (1, 1, 2, 1),
    (2, 2, 4, 1),
    (3, 3, 4, 1),
    (4, 4, 6, 2),
    (5, 5, 8, 2);

INSERT INTO Usuarios (Id, Correo, ClaveHash, Rol, ClienteId, MeseroId) VALUES
    (1, 'admin@restaurante.com', '$2a$11$pEba0QoCuX5aDzAhZHz76uovj./YUsi7Lnb.0b7EPnnk5BFjBNRtm', 'ADMIN', NULL, NULL),
    (2, 'carlos@restaurante.com', '$2a$11$OCUcsYjSXD9h9RFhNlbrVewAqo2vj/Ema5y/q5BoG3NcS5P19D.8a', 'MESERO', NULL, 1),
    (3, 'lucia@restaurante.com', '$2a$11$OCUcsYjSXD9h9RFhNlbrVewAqo2vj/Ema5y/q5BoG3NcS5P19D.8a', 'MESERO', NULL, 2),
    (4, 'juan@correo.com', '$2a$11$OhceKZzxCKQ1//P5QwwxTuE.LlWcVLkVsPvi6z8tiUjsPLKJw8G.a', 'CLIENTE', 1, NULL);

INSERT INTO Reservas (Id, ClienteId, MesaId, FechaHora, CantidadPersonas, Estado, FechaAtencion, MeseroAtencionId) VALUES
    (1, 1, 2, datetime('now', 'start of day', '-7 days', '+20 hours'), 3, 'Finalizada',
        datetime('now', 'start of day', '-7 days', '+20 hours', '+5 minutes'), 1),
    (2, 1, 4, datetime('now', 'start of day', '+7 days', '+21 hours'), 5, 'Confirmada', NULL, NULL);
