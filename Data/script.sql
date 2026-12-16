SET AUTOCOMMIT=0;
START TRANSACTION;

DROP DATABASE IF EXISTS 5to_Cartelería;

CREATE DATABASE 5to_Cartelería;

USE 5to_Cartelería;

CREATE TABLE usuarios(
    id_usuario INT NOT NULL AUTO_INCREMENT,
    nombre VARCHAR(50) NOT NULL,
    correo VARCHAR(100) NOT NULL UNIQUE,
    contraseña VARCHAR(255) NOT NULL,
    PRIMARY KEY (id_usuario)
);

CREATE TABLE actividades(
    id_actividad INT NOT NULL AUTO_INCREMENT,
    nombre VARCHAR(100) NOT NULL,
    descripcion TEXT,
    PRIMARY KEY (id_actividad)
);

CREATE TABLE Totem(
    id_usuario INT NOT NULL,
    id_actividad INT NOT NULL,
    PRIMARY KEY (id_usuario, id_actividad),
    FOREIGN KEY (id_usuario) REFERENCES usuarios(id_usuario) ON DELETE CASCADE,
    FOREIGN KEY (id_actividad) REFERENCES actividades(id_actividad) ON DELETE CASCADE
);

INSERT INTO usuarios (nombre, correo, contraseña) VALUES
('Enzo Luna', 'enzoluna760@gmail.com','123123');

INSERT INTO actividades (nombre, descripcion) VALUES
('Actividad 1', 'El lunes 14 de diciembre sera la fecha del simulacro de las entregas de diplomas.'),
('Actividad 2', 'El martes 15 de diciembre sera la fecha de entrega de diplomas.'),
('Actividad 3', 'La escueal cierra el viernes 19 de diciembre y se reanudan clases el lunes 5 de febrero del 2024.');