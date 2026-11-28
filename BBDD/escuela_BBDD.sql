
CREATE DATABASE escuela;
USE escuela;

CREATE TABLE Profesores (
    Id INT PRIMARY KEY AUTO_INCREMENT,
    Dni VARCHAR(9) NOT NULL UNIQUE,
    Nombre VARCHAR(50) NOT NULL,
    Apellidos VARCHAR(100) NOT NULL,
    Email VARCHAR(100),
    Especialidad VARCHAR(50)
);

CREATE TABLE Cursos (
    Id INT PRIMARY KEY AUTO_INCREMENT,
    Nombre VARCHAR(50) NOT NULL,
    TutorId INT,
    FOREIGN KEY (TutorId) REFERENCES Profesores(Id)
        ON DELETE SET NULL
        ON UPDATE CASCADE
);

CREATE TABLE Alumnos (
    Id INT PRIMARY KEY AUTO_INCREMENT,
    Dni VARCHAR(9) NOT NULL UNIQUE,
    Nombre VARCHAR(50) NOT NULL,
    Apellidos VARCHAR(100) NOT NULL,
    FechaNacimiento DATE NOT NULL,
    Email VARCHAR(100),
    CursoId INT,
    FOREIGN KEY (CursoId) REFERENCES Cursos(Id)
        ON DELETE SET NULL
        ON UPDATE CASCADE
);

CREATE TABLE Asignaturas (
    Id INT PRIMARY KEY AUTO_INCREMENT,
    Codigo VARCHAR(10) NOT NULL UNIQUE,
    Nombre VARCHAR(50) NOT NULL,
    HorasSemanales INT NOT NULL CHECK (HorasSemanales > 0),
    ProfesorId INT,
    FOREIGN KEY (ProfesorId) REFERENCES Profesores(Id)
        ON DELETE SET NULL
        ON UPDATE CASCADE
);

CREATE TABLE Notas (
    AlumnoId INT NOT NULL,
    AsignaturaId INT NOT NULL,
    Evaluacion VARCHAR(20) NOT NULL,
    Nota DECIMAL(4,2) NOT NULL CHECK (Nota >= 0 AND Nota <= 10),
    PRIMARY KEY (AlumnoId, AsignaturaId, Evaluacion),
    FOREIGN KEY (AlumnoId) REFERENCES Alumnos(Id)
        ON DELETE CASCADE
        ON UPDATE CASCADE,
    FOREIGN KEY (AsignaturaId) REFERENCES Asignaturas(Id)
        ON DELETE CASCADE
        ON UPDATE CASCADE
);



-- Informes que devuelve la App 2 (se guardan desde la App 1)
-- Relación 1:N con Alumnos. Si se borra un alumno se borran sus informes.
CREATE TABLE Informes (
    Id INT PRIMARY KEY AUTO_INCREMENT,
    IdSolicitud VARCHAR(30) NOT NULL UNIQUE,
    AlumnoId INT NOT NULL,
    Evaluacion VARCHAR(20) NOT NULL,
    NotaMedia DECIMAL(4,2) NOT NULL CHECK (NotaMedia >= 0 AND NotaMedia <= 10),
    Clasificacion VARCHAR(30) NOT NULL,
    Estado VARCHAR(50) NOT NULL,
    Fecha DATETIME NOT NULL,
    FOREIGN KEY (AlumnoId) REFERENCES Alumnos(Id)
        ON DELETE CASCADE
        ON UPDATE CASCADE
);
