using Microsoft.EntityFrameworkCore;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Windows;
using System.Windows.Input;

namespace GestionEscuela_Adrian_Alberto
{
    public partial class MainWindow : Window, INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler? PropertyChanged;

        private void OnPropertyChanged(string propiedad)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propiedad));
        }

        public ObservableCollection<Alumno> Alumnos { get; set; } = new ObservableCollection<Alumno>();
        public ObservableCollection<Curso> Cursos { get; set; } = new ObservableCollection<Curso>();
        public ObservableCollection<string> Notas { get; set; } = new ObservableCollection<string>();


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

        private string mensaje = "";
        public string Mensaje
        {
            get { return mensaje; }
            set { mensaje = value; OnPropertyChanged("Mensaje"); }
        }


        public ICommand CargarCommand { get; set; }
        public ICommand NuevoCommand { get; set; }
        public ICommand GuardarCommand { get; set; }
        public ICommand ModificarCommand { get; set; }
        public ICommand BorrarCommand { get; set; }
        public ICommand SalirCommand { get; set; }
        public ICommand ProfesoresCommand { get; set; }

        public MainWindow()
        {
            InitializeComponent();

            CargarCommand = new RelayCommand(Cargar);
            NuevoCommand = new RelayCommand(Limpiar);
            GuardarCommand = new RelayCommand(Guardar);
            ModificarCommand = new RelayCommand(Modificar);
            BorrarCommand = new RelayCommand(Borrar);
            SalirCommand = new RelayCommand(Salir);
            ProfesoresCommand = new RelayCommand(AbrirProfesores);

            DataContext = this;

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

            using var db = new EscuelaContext();
            var notas = db.Notas.Include(n => n.Asignatura).Where(n => n.AlumnoId == AlumnoSeleccionado.Id).ToList();
            foreach (Nota n in notas)
            {
                Notas.Add(n.Asignatura?.Nombre + " (" + n.Evaluacion + "): " + n.Valor);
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
            alumno.FechaNacimiento = DateOnly.FromDateTime(FechaNacimiento!.Value);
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


        private void Salir()
        {
            Application.Current.Shutdown();
        }

        private void AbrirProfesores()
        {
            ProfesoresWindow ventana = new ProfesoresWindow();
            ventana.ShowDialog();
        }
    }
}
