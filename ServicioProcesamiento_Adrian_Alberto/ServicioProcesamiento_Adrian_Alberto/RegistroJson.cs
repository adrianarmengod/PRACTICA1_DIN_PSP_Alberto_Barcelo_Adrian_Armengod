using System.IO;
using System.Text.Encodings.Web;
using System.Text.Json;

namespace ServicioProcesamiento
{
    /// <summary>
    /// Lee y escribe el registro de peticiones en un archivo JSON.
    /// </summary>
    public static class RegistroJson
    {
        private static readonly JsonSerializerOptions Opciones = new JsonSerializerOptions
        {
            WriteIndented = true,
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
            PropertyNameCaseInsensitive = true,
            Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping
        };

        /// <summary>
        /// Carga el registro al abrir la aplicación. Si no existe el archivo devuelve una lista vacía.
        /// </summary>
        public static List<PeticionRegistro> Cargar(string ruta)
        {
            try
            {
                if (!File.Exists(ruta))
                {
                    return new List<PeticionRegistro>();
                }

                string contenido = File.ReadAllText(ruta);
                List<PeticionRegistro>? lista = JsonSerializer.Deserialize<List<PeticionRegistro>>(contenido, Opciones);
                return lista ?? new List<PeticionRegistro>();
            }
            catch (Exception)
            {
                // Si el archivo está estropeado empezamos con el registro vacío
                return new List<PeticionRegistro>();
            }
        }

        public static async Task GuardarAsync(string ruta, List<PeticionRegistro> lista)
        {
            try
            {
                string contenido = JsonSerializer.Serialize(lista, Opciones);
                await File.WriteAllTextAsync(ruta, contenido);
            }
            catch (Exception)
            {
                // Si falla el guardado la aplicación sigue funcionando
            }
        }
    }
}
