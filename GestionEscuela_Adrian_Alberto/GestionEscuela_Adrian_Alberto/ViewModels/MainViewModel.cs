using GestionEscuela_Adrian_Alberto.Models;
using GestionEscuela_Adrian_Alberto.Views;
using Microsoft.EntityFrameworkCore;
using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Input;

namespace GestionEscuela_Adrian_Alberto.ViewModels
{
    public class MainViewModel : ViewModelBase
    {
        public ObservableCollection<Alumno> Alumnos { get; set; } = new ObservableCollection<Alumno>();
        public ObservableCollection<Curso> Cursos { get; set; } = new ObservableCollection<Curso>();
        public ObservableCollection<string> Notas { get; set; } = new ObservableCollection<string>();
        public ObservableCollection<string> Informes { get; set; } = new ObservableCollection<string>();
        public List<string> Evaluaciones { get; set; } = new List<string> { "1ª Evaluación", "2ª Evaluación", "3ª Evaluación" };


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


        public ICommand CargarCommand { get; }
        public ICommand NuevoCommand { get; }
        public ICommand GuardarCommand { get; }
        public ICommand ModificarCommand { get; }
        public ICommand BorrarCommand { get; }
        public ICommand CalcularMediaCommand { get; }
        public ICommand ProfesoresCommand { get; }
        public ICommand SalirCommand { get; }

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

        private void CargarInformes(EscuelaContext db, int idAlumno)
        {
            Informes.Clear();

            var informes = db.Informes.Where(i => i.AlumnoId == idAlumno).OrderByDescending(i => i.Fecha).ToList();
            foreach (Informe i in informes)
            {
                Informes.Add(i.Evaluacion + ": media " + i.NotaMedia + " (" + i.Clasificacion + ") - " + i.Fecha.ToString("dd/MM/yyyy HH:mm"));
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
            alumno.FechaNacimiento = FechaNacimiento!.Value;
            alumno.CursoId = CursoSeleccionado?.Id;
        }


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


        private void AbrirProfesores()
        {
            ProfesoresWindow ventana = new ProfesoresWindow();
            ventana.ShowDialog();
        }
    }
}
