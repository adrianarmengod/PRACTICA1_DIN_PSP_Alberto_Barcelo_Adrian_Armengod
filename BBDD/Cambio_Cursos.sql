USE escuela;

UPDATE Cursos SET Nombre = 'Infantil' WHERE Id = 1;
UPDATE Cursos SET Nombre = 'Primaria' WHERE Id = 2;
UPDATE Cursos SET Nombre = 'Secundaria' WHERE Id = 3;
INSERT INTO Cursos (Nombre, TutorId) VALUES ('Bachiller', 4);

UPDATE Alumnos SET CursoId = 3 WHERE Id IN (1, 2, 3, 4);
UPDATE Alumnos SET CursoId = 4, FechaNacimiento = '2010-09-18' WHERE Id = 5;
UPDATE Alumnos SET CursoId = 4, FechaNacimiento = '2010-05-07' WHERE Id = 6;
