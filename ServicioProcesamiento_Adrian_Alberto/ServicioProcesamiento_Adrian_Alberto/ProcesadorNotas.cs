namespace ServicioProcesamiento
{
    /// <summary>
    /// Valida la solicitud y calcula la nota media del alumno.
    /// </summary>
    public class ProcesadorNotas
    {
        public RespuestaProcesamiento Procesar(SolicitudProcesamiento solicitud)
        {
            RespuestaProcesamiento respuesta = new RespuestaProcesamiento
            {
                IdSolicitud = solicitud.IdSolicitud
            };

            // ----- Validación de los datos -----
            if (string.IsNullOrWhiteSpace(solicitud.IdSolicitud))
            {
                return ErrorValidacion(respuesta, "idSolicitud", "El id de la solicitud está vacío.");
            }
            if (solicitud.Operacion != "CalcularNotaMedia")
            {
                return ErrorValidacion(respuesta, "operacion", "Operación no soportada: " + solicitud.Operacion);
            }
            if (solicitud.Alumno == null || solicitud.Alumno.Id <= 0)
            {
                return ErrorValidacion(respuesta, "alumno", "Faltan los datos del alumno.");
            }
            if (solicitud.Notas == null || solicitud.Notas.Count == 0)
            {
                return ErrorValidacion(respuesta, "notas", "No hay notas para calcular la media.");
            }

            for (int i = 0; i < solicitud.Notas.Count; i++)
            {
                NotaSolicitud n = solicitud.Notas[i];
                if (string.IsNullOrWhiteSpace(n.Asignatura))
                {
                    return ErrorValidacion(respuesta, "notas[" + i + "].asignatura", "La asignatura está vacía.");
                }
                if (n.Nota < 0 || n.Nota > 10)
                {
                    return ErrorValidacion(respuesta, "notas[" + i + "].nota",
                        "La nota de " + n.Asignatura + " tiene que estar entre 0 y 10 (valor: " + n.Nota + ").");
                }
            }

            // ----- Cálculo -----
            decimal suma = 0;
            foreach (NotaSolicitud n in solicitud.Notas)
            {
                suma += n.Nota;
                respuesta.Resultados.Add(new ResultadoNota
                {
                    Asignatura = n.Asignatura,
                    Nota = n.Nota,
                    Clasificacion = Clasificar(n.Nota)
                });
            }

            respuesta.NotaMedia = Math.Round(suma / solicitud.Notas.Count, 2);
            respuesta.Clasificacion = Clasificar(respuesta.NotaMedia);
            respuesta.Estado = "Procesada correctamente";
            return respuesta;
        }

        private RespuestaProcesamiento ErrorValidacion(RespuestaProcesamiento respuesta, string campo, string mensaje)
        {
            respuesta.Estado = "Error de validación";
            respuesta.DetalleError = "Campo '" + campo + "': " + mensaje;
            return respuesta;
        }

        private string Clasificar(decimal nota)
        {
            if (nota < 5) return "Suspenso";
            if (nota < 7) return "Aprobado";
            if (nota < 9) return "Notable";
            return "Sobresaliente";
        }
    }
}
