using System.IO;
using Microsoft.EntityFrameworkCore;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Windows;
using System.Windows.Input;

namespace GestionEscuela_Adrian_Alberto
{
    /// <summary>
    /// ViewModel: aquí está toda la lógica y los comandos. La ventana (View) solo se enlaza con Binding.
    /// El Model son las clases Alumno, Curso, Asignatura, Nota e Informe.
    /// </summary>
    public class MainViewModel : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler? PropertyChanged;

        private void OnPropertyChanged(string propiedad)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propiedad));
        }

        // Tubería hacia la App 2 (el nombre debe coincidir con el del servidor)
        private readonly ClienteTuberia cliente = new ClienteTuberia("EscuelaTuberia");

        // ---------- Colecciones ----------
        public ObservableCollection<Alumno> Alumnos { get; set; } = new ObservableCollection<Alumno>();
        public ObservableCollection<Curso> Cursos { get; set; } = new ObservableCollection<Curso>();
        public ObservableCollection<string> Notas { get; set; } = new ObservableCollection<string>();
        public ObservableCollection<string> Informes { get; set; } = new ObservableCollection<string>();
        public List<string> Evaluaciones { get; set; } = new List<string> { "1ª Evaluación", "2ª Evaluación", "3ª Evaluación" };

        // ---------- Propiedades enlazadas ----------
        private Alumno? alumnoSeleccionado;
        public Alumno? AlumnoSeleccionado
        {
            get { return alumnoSeleccionado; }
            set
            {
                alumnoSeleccionado = value;
                OnPropertyChanged("AlumnoSeleccionado");
                RellenarFormulario();
            }
        }

        private string dni = "";
        public string Dni
        {
            get { return dni; }
            set { dni = value; OnPropertyChanged("Dni"); }
        }

        private string nombre = "";
        public string Nombre
        {
            get { return nombre; }
            set { nombre = value; OnPropertyChanged("Nombre"); }
        }

        private string apellidos = "";
        public string Apellidos
        {
            get { return apellidos; }
            set { apellidos = value; OnPropertyChanged("Apellidos"); }
        }

        private string email = "";
        public string Email
        {
            get { return email; }
            set { email = value; OnPropertyChanged("Email"); }
        }

        private DateTime? fechaNacimiento;
        public DateTime? FechaNacimiento
        {
            get { return fechaNacimiento; }
            set { fechaNacimiento = value; OnPropertyChanged("FechaNacimiento"); }
        }

        private Curso? cursoSeleccionado;
        public Curso? CursoSeleccionado
        {
            get { return cursoSeleccionado; }
            set { cursoSeleccionado = value; OnPropertyChanged("CursoSeleccionado"); }
        }

        private string? evaluacionSeleccionada;
        public string? EvaluacionSeleccionada
        {
            get { return evaluacionSeleccionada; }
            set { evaluacionSeleccionada = value; OnPropertyChanged("EvaluacionSeleccionada"); }
        }

        private string mensaje = "";
        public string Mensaje
        {
            get { return mensaje; }
            set { mensaje = value; OnPropertyChanged("Mensaje"); }
        }

        // ---------- Comandos ----------
        public ICommand CargarCommand { get; set; }
        public ICommand NuevoCommand { get; set; }
        public ICommand GuardarCommand { get; set; }
        public ICommand ModificarCommand { get; set; }
        public ICommand BorrarCommand { get; set; }
        public ICommand SalirCommand { get; set; }
        public ICommand CalcularMediaCommand { get; set; }

        public MainViewModel()
        {
            CargarCommand = new RelayCommand(Cargar);
            NuevoCommand = new RelayCommand(Limpiar);
            GuardarCommand = new RelayCommand(Guardar);
            ModificarCommand = new RelayCommand(Modificar);
            BorrarCommand = new RelayCommand(Borrar);
            SalirCommand = new RelayCommand(Salir);
            CalcularMediaCommand = new RelayCommand(CalcularMedia);

            EvaluacionSeleccionada = Evaluaciones[0];

            Cargar();
        }

        // ---------- CARGAR ----------
        private void Cargar()
        {
            try
            {
                using var db = new EscuelaContext();

                Cursos.Clear();
                foreach (Curso c in db.Cursos.OrderBy(c => c.Id).ToList())
                {
                    Cursos.Add(c);
                }

                Alumnos.Clear();
                foreach (Alumno a in db.Alumnos.Include(a => a.Curso).ToList())
                {
                    Alumnos.Add(a);
                }

                Limpiar();
                if (Alumnos.Count == 0)
                {
                    Mensaje = "No hay alumnos en la base de datos. Ejecuta Insert_Escuela.sql.";
                }
                else
                {
                    Mensaje = "Datos cargados.";
                }
            }
            catch (Exception ex)
            {
                // El motivo real suele estar en la excepción interna
                string motivo = ex.InnerException != null ? ex.InnerException.Message : ex.Message;
                Mensaje = "Error al cargar los datos: " + motivo;
                MessageBox.Show("No se pudo conectar con la base de datos.\n\n" + motivo +
                    "\n\nComprueba que MySQL está arrancado, que existe la base de datos 'escuela' " +
                    "y que el usuario y la contraseña de EscuelaContext.cs son correctos.",
                    "Error de base de datos", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        /// <summary>
        /// Al seleccionar un alumno rellena el formulario, sus notas y sus informes.
        /// </summary>
        private void RellenarFormulario()
        {
            Notas.Clear();
            Informes.Clear();

            if (AlumnoSeleccionado == null)
            {
                return;
            }

            Dni = AlumnoSeleccionado.Dni;
            Nombre = AlumnoSeleccionado.Nombre;
            Apellidos = AlumnoSeleccionado.Apellidos;
            Email = AlumnoSeleccionado.Email ?? "";
            FechaNacimiento = AlumnoSeleccionado.FechaNacimiento.ToDateTime(TimeOnly.MinValue);
            CursoSeleccionado = Cursos.FirstOrDefault(c => c.Id == AlumnoSeleccionado.CursoId);

            try
            {
                using var db = new EscuelaContext();

                var notas = db.Notas.Include(n => n.Asignatura).Where(n => n.AlumnoId == AlumnoSeleccionado.Id).ToList();
                foreach (Nota n in notas)
                {
                    Notas.Add(n.Asignatura?.Nombre + " (" + n.Evaluacion + "): " + n.Valor);
                }

                CargarInformes(db, AlumnoSeleccionado.Id);
            }
            catch (Exception ex)
            {
                Mensaje = "Error al cargar las notas o los informes: " + ex.Message;
            }
        }

        private void CargarInformes(EscuelaContext db, int idAlumno)
        {
            Informes.Clear();
            var informes = db.Informes.Where(i => i.AlumnoId == idAlumno).OrderByDescending(i => i.Fecha).ToList();
            foreach (Informe i in informes)
            {
                Informes.Add(i.Fecha.ToString("dd/MM/yyyy HH:mm") + " - " + i.Evaluacion +
                             ": media " + i.NotaMedia + " (" + i.Clasificacion + ")");
            }
        }

        private void Limpiar()
        {
            AlumnoSeleccionado = null;
            Dni = "";
            Nombre = "";
            Apellidos = "";
            Email = "";
            FechaNacimiento = null;
            CursoSeleccionado = null;
        }

        // ---------- VALIDAR ----------
        private bool Validar(int idAlumno)
        {
            if (Dni.Length != 9)
            {
                Mensaje = "El DNI tiene que tener 9 caracteres.";
                return false;
            }
            if (Nombre == "" || Apellidos == "")
            {
                Mensaje = "El nombre y los apellidos son obligatorios.";
                return false;
            }
            if (FechaNacimiento == null || FechaNacimiento >= DateTime.Today)
            {
                Mensaje = "La fecha de nacimiento tiene que ser anterior a hoy.";
                return false;
            }
            if (Email != "" && !Email.Contains("@"))
            {
                Mensaje = "El email no es válido.";
                return false;
            }

            // El DNI no se puede repetir (si es una modificación se ignora el propio alumno)
            using var db = new EscuelaContext();
            if (db.Alumnos.Any(a => a.Dni == Dni && a.Id != idAlumno))
            {
                Mensaje = "Ya existe un alumno con ese DNI.";
                return false;
            }

            return true;
        }

        private void PasarDatos(Alumno alumno)
        {
            alumno.Dni = Dni;
            alumno.Nombre = Nombre;
            alumno.Apellidos = Apellidos;
            alumno.Email = Email;
            alumno.FechaNacimiento = DateOnly.FromDateTime(FechaNacimiento!.Value);
            alumno.CursoId = CursoSeleccionado?.Id;
        }

        // ---------- CREAR ----------
        private void Guardar()
        {
            if (!Validar(0))
            {
                return;
            }

            try
            {
                using var db = new EscuelaContext();
                Alumno alumno = new Alumno();
                PasarDatos(alumno);
                db.Alumnos.Add(alumno);
                db.SaveChanges();

                Cargar();
                Mensaje = "Alumno guardado.";
            }
            catch (Exception ex)
            {
                Mensaje = "Error al guardar: " + ex.Message;
            }
        }

        // ---------- MODIFICAR ----------
        private void Modificar()
        {
            if (AlumnoSeleccionado == null)
            {
                Mensaje = "Selecciona un alumno de la lista.";
                return;
            }
            if (!Validar(AlumnoSeleccionado.Id))
            {
                return;
            }

            try
            {
                using var db = new EscuelaContext();
                Alumno? alumno = db.Alumnos.Find(AlumnoSeleccionado.Id);
                if (alumno != null)
                {
                    PasarDatos(alumno);
                    db.SaveChanges();
                }

                Cargar();
                Mensaje = "Alumno modificado.";
            }
            catch (Exception ex)
            {
                Mensaje = "Error al modificar: " + ex.Message;
            }
        }

        // ---------- BORRAR ----------
        // La BD tiene ON DELETE CASCADE en notas e informes, así que se borran con el alumno
        private void Borrar()
        {
            if (AlumnoSeleccionado == null)
            {
                Mensaje = "Selecciona un alumno de la lista.";
                return;
            }

            try
            {
                using var db = new EscuelaContext();
                Alumno? alumno = db.Alumnos.Find(AlumnoSeleccionado.Id);
                if (alumno != null)
                {
                    db.Alumnos.Remove(alumno);
                    db.SaveChanges();
                }

                Cargar();
                Mensaje = "Alumno borrado.";
            }
            catch (Exception ex)
            {
                Mensaje = "Error al borrar: " + ex.Message;
            }
        }

        // ---------- ENVIAR A LA APP 2 ----------
        /// <summary>
        /// Prepara la solicitud con las notas del alumno, la envía por la tubería,
        /// y si la App 2 la procesa bien guarda el informe en la base de datos.
        /// </summary>
        private async void CalcularMedia()
        {
            if (AlumnoSeleccionado == null)
            {
                Mensaje = "Selecciona un alumno de la lista.";
                return;
            }
            if (EvaluacionSeleccionada == null)
            {
                Mensaje = "Selecciona una evaluación.";
                return;
            }

            // Guardamos los datos en variables porque la selección puede cambiar mientras esperamos
            Alumno alumno = AlumnoSeleccionado;
            string evaluacion = EvaluacionSeleccionada;

            try
            {
                // 1. Crear la solicitud con las notas de esa evaluación
                SolicitudProcesamiento solicitud = new SolicitudProcesamiento
                {
                    IdSolicitud = "SOL-" + DateTime.Now.ToString("yyyyMMdd-HHmmss"),
                    Operacion = "CalcularNotaMedia",
                    Alumno = new AlumnoSolicitud { Id = alumno.Id, Nombre = alumno.Nombre, Apellidos = alumno.Apellidos },
                    Evaluacion = evaluacion
                };

                using (var db = new EscuelaContext())
                {
                    var notas = db.Notas.Include(n => n.Asignatura)
                                        .Where(n => n.AlumnoId == alumno.Id && n.Evaluacion == evaluacion)
                                        .ToList();
                    foreach (Nota n in notas)
                    {
                        solicitud.Notas.Add(new NotaSolicitud { Asignatura = n.Asignatura?.Nombre ?? "", Nota = n.Valor });
                    }
                }

                // 2. Enviar y esperar la respuesta (sin bloquear la ventana)
                Mensaje = "Enviando solicitud a la App 2...";
                RespuestaProcesamiento respuesta = await cliente.EnviarYRecibirAsync(solicitud);

                // 3. Si ha ido bien, guardar el informe en la BD
                if (respuesta.Estado == "Procesada correctamente")
                {
                    using var db = new EscuelaContext();
                    Informe informe = new Informe
                    {
                        IdSolicitud = respuesta.IdSolicitud,
                        AlumnoId = alumno.Id,
                        Evaluacion = evaluacion,
                        NotaMedia = respuesta.NotaMedia,
                        Clasificacion = respuesta.Clasificacion,
                        Estado = respuesta.Estado,
                        Fecha = DateTime.Now
                    };
                    db.Informes.Add(informe);
                    db.SaveChanges();

                    if (AlumnoSeleccionado?.Id == alumno.Id)
                    {
                        CargarInformes(db, alumno.Id);
                    }
                    Mensaje = "Informe guardado. Media: " + respuesta.NotaMedia + " (" + respuesta.Clasificacion + ")";
                }
                else
                {
                    Mensaje = respuesta.Estado + ": " + respuesta.DetalleError;
                }
            }
            catch (TimeoutException)
            {
                Mensaje = "No se pudo conectar con la App 2. Comprueba que está abierta.";
            }
            catch (IOException ex)
            {
                Mensaje = "Se perdió la comunicación con la App 2: " + ex.Message;
            }
            catch (Exception ex)
            {
                Mensaje = "Error al calcular la media: " + ex.Message;
            }
        }

        private void Salir()
        {
            Application.Current.Shutdown();
        }
    }
}
