using GestionEscuela_Adrian_Alberto.Models;
using GestionEscuela_Adrian_Alberto.Views;
using Microsoft.EntityFrameworkCore;
using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Input;

namespace GestionEscuela_Adrian_Alberto.ViewModels
{
    // ViewModel de la ventana principal: CRUD de alumnos y envío a la aplicación 2
    public class MainViewModel : ViewModelBase
    {
        // Listas que se muestran en el DataGrid, los ComboBox y los ListBox
        public ObservableCollection<Alumno> Alumnos { get; set; } = new ObservableCollection<Alumno>();
        public ObservableCollection<Curso> Cursos { get; set; } = new ObservableCollection<Curso>();
        public ObservableCollection<string> Notas { get; set; } = new ObservableCollection<string>();
        public ObservableCollection<string> Informes { get; set; } = new ObservableCollection<string>();
        public List<string> Evaluaciones { get; set; } = new List<string> { "1ª Evaluación", "2ª Evaluación", "3ª Evaluación" };


        // Alumno seleccionado en el DataGrid (SelectedItem)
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

        // Propiedades enlazadas al formulario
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

        // Evaluación elegida para calcular la media
        private string? evaluacionSeleccionada;
        public string? EvaluacionSeleccionada
        {
            get { return evaluacionSeleccionada; }
            set { evaluacionSeleccionada = value; OnPropertyChanged("EvaluacionSeleccionada"); }
        }

        // Texto de la barra de estado
        private string mensaje = "";
        public string Mensaje
        {
            get { return mensaje; }
            set { mensaje = value; OnPropertyChanged("Mensaje"); }
        }


        // Comandos de los botones y del menú
        public ICommand CargarCommand { get; }
        public ICommand NuevoCommand { get; }
        public ICommand GuardarCommand { get; }
        public ICommand ModificarCommand { get; }
        public ICommand BorrarCommand { get; }
        public ICommand CalcularMediaCommand { get; }
        public ICommand ProfesoresCommand { get; }
        public ICommand SalirCommand { get; }

        // Constructor: crea los comandos y carga los datos
        public MainViewModel()
        {
            CargarCommand = new RelayCommand(_ => Cargar());
            NuevoCommand = new RelayCommand(_ => Limpiar());
            GuardarCommand = new RelayCommand(_ => Guardar());
            ModificarCommand = new RelayCommand(_ => Modificar(), _ => AlumnoSeleccionado != null);
            BorrarCommand = new RelayCommand(_ => Borrar(), _ => AlumnoSeleccionado != null);
            CalcularMediaCommand = new RelayCommand(_ => CalcularMedia(), _ => AlumnoSeleccionado != null);
            ProfesoresCommand = new RelayCommand(_ => AbrirProfesores());
            SalirCommand = new RelayCommand(_ => Application.Current.Shutdown());

            EvaluacionSeleccionada = Evaluaciones[0];
            Cargar();
        }


        // Carga los cursos y los alumnos de la base de datos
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
                Mensaje = "Datos cargados.";
            }
            catch (Exception ex)
            {
                Mensaje = "Error al cargar los datos: " + ex.Message;
            }
        }

        // Pasa el alumno seleccionado al formulario y carga sus notas e informes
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
            FechaNacimiento = AlumnoSeleccionado.FechaNacimiento;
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
                Mensaje = "Error al cargar las notas: " + ex.Message;
            }
        }

        // Carga los informes guardados del alumno
        private void CargarInformes(EscuelaContext db, int idAlumno)
        {
            Informes.Clear();

            var informes = db.Informes.Where(i => i.AlumnoId == idAlumno).OrderByDescending(i => i.Fecha).ToList();
            foreach (Informe i in informes)
            {
                Informes.Add(i.Evaluacion + ": media " + i.NotaMedia + " (" + i.Clasificacion + ") - " + i.Fecha.ToString("dd/MM/yyyy HH:mm"));
            }
        }

        // Vacía el formulario para crear un alumno nuevo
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


        // Comprueba los datos antes de guardar o modificar (idAlumno es 0 al crear)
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

            using var db = new EscuelaContext();
            // El DNI no se puede repetir
            if (db.Alumnos.Any(a => a.Dni == Dni && a.Id != idAlumno))
            {
                Mensaje = "Ya existe un alumno con ese DNI.";
                return false;
            }

            return true;
        }

        // Copia los datos del formulario al alumno
        private void PasarDatos(Alumno alumno)
        {
            alumno.Dni = Dni;
            alumno.Nombre = Nombre;
            alumno.Apellidos = Apellidos;
            alumno.Email = Email;
            alumno.FechaNacimiento = FechaNacimiento!.Value;
            alumno.CursoId = CursoSeleccionado?.Id;
        }


        // Crea un alumno nuevo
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


        // Modifica el alumno seleccionado
        private void Modificar()
        {
            if (AlumnoSeleccionado == null)
            {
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


        // Borra el alumno (sus notas e informes se borran por el ON DELETE CASCADE)
        private void Borrar()
        {
            if (AlumnoSeleccionado == null)
            {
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


        // Envía las notas del alumno a la aplicación 2 y guarda el informe que devuelve
        private async void CalcularMedia()
        {
            if (AlumnoSeleccionado == null || EvaluacionSeleccionada == null)
            {
                return;
            }

            Alumno alumno = AlumnoSeleccionado;
            string evaluacion = EvaluacionSeleccionada;

            try
            {
                using var db = new EscuelaContext();
                var notas = db.Notas.Include(n => n.Asignatura)
                    .Where(n => n.AlumnoId == alumno.Id && n.Evaluacion == evaluacion).ToList();

                if (notas.Count == 0)
                {
                    Mensaje = "El alumno no tiene notas en la " + evaluacion + ".";
                    return;
                }

                // Creamos la solicitud con los datos del alumno y sus notas
                Solicitud solicitud = new Solicitud
                {
                    IdSolicitud = "SOL-" + DateTime.Now.ToString("yyyyMMddHHmmss"),
                    Operacion = "CalcularNotaMedia",
                    Alumno = new AlumnoSolicitud { Id = alumno.Id, Nombre = alumno.Nombre, Apellidos = alumno.Apellidos },
                    Evaluacion = evaluacion
                };
                foreach (Nota n in notas)
                {
                    solicitud.Notas.Add(new NotaSolicitud { Asignatura = n.Asignatura?.Nombre ?? "", Nota = n.Valor });
                }

                Mensaje = "Enviando la solicitud a la aplicación 2...";

                Emisor emisor = new Emisor("EscuelaTuberia");
                // Se envía en otro hilo con Task.Run y await para que no se congele la ventana
                Respuesta? respuesta = await Task.Run(() => emisor.EnviarYRecibir(solicitud));

                if (respuesta == null)
                {
                    Mensaje = emisor.Error;
                    return;
                }

                if (respuesta.Estado != "Procesada correctamente")
                {
                    Mensaje = respuesta.Estado + ": " + respuesta.DetalleError;
                    return;
                }

                // Si la respuesta es correcta se guarda en la tabla informes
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

                if (AlumnoSeleccionado != null && AlumnoSeleccionado.Id == alumno.Id)
                {
                    CargarInformes(db, alumno.Id);
                }

                Mensaje = "Nota media de " + alumno.Nombre + ": " + respuesta.NotaMedia + " (" + respuesta.Clasificacion + ")";
            }
            catch (Exception ex)
            {
                Mensaje = "Error al calcular la media: " + ex.Message;
            }
        }


        // Abre la ventana de profesores
        private void AbrirProfesores()
        {
            ProfesoresWindow ventana = new ProfesoresWindow();
            ventana.ShowDialog();
        }
    }
}
