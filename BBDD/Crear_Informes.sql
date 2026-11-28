-- Solo hace falta si ya teníais la base de datos creada antes de añadir la tabla Informes.
USE escuela;

CREATE TABLE IF NOT EXISTS Informes (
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
