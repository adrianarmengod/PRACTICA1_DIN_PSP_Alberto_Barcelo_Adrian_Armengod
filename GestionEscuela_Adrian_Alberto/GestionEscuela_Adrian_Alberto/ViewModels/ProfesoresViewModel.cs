using GestionEscuela_Adrian_Alberto.Models;
using System.Collections.ObjectModel;
using System.Windows.Input;

namespace GestionEscuela_Adrian_Alberto.ViewModels
{
    public class ProfesoresViewModel : ViewModelBase
    {
        public ObservableCollection<Profesor> Profesores { get; set; } = new ObservableCollection<Profesor>();


        private Profesor? profesorSeleccionado;
        public Profesor? ProfesorSeleccionado
        {
            get { return profesorSeleccionado; }
            set
            {
                profesorSeleccionado = value;
                OnPropertyChanged("ProfesorSeleccionado");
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

        private string especialidad = "";
        public string Especialidad
        {
            get { return especialidad; }
            set { especialidad = value; OnPropertyChanged("Especialidad"); }
        }

        private string mensaje = "";
        public string Mensaje
        {
            get { return mensaje; }
            set { mensaje = value; OnPropertyChanged("Mensaje"); }
        }


        public ICommand NuevoCommand { get; }
        public ICommand GuardarCommand { get; }
        public ICommand ModificarCommand { get; }
        public ICommand BorrarCommand { get; }

        public ProfesoresViewModel()
        {
            NuevoCommand = new RelayCommand(_ => Limpiar());
            GuardarCommand = new RelayCommand(_ => Guardar());
            ModificarCommand = new RelayCommand(_ => Modificar(), _ => ProfesorSeleccionado != null);
            BorrarCommand = new RelayCommand(_ => Borrar(), _ => ProfesorSeleccionado != null);

            Cargar();
        }


        private void Cargar()
        {
            try
            {
                using var db = new EscuelaContext();

                Profesores.Clear();
                foreach (Profesor p in db.Profesores.ToList())
                {
                    Profesores.Add(p);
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
            if (ProfesorSeleccionado == null)
            {
                return;
            }

            Dni = ProfesorSeleccionado.Dni;
            Nombre = ProfesorSeleccionado.Nombre;
            Apellidos = ProfesorSeleccionado.Apellidos;
            Email = ProfesorSeleccionado.Email ?? "";
            Especialidad = ProfesorSeleccionado.Especialidad ?? "";
        }

        private void Limpiar()
        {
            ProfesorSeleccionado = null;
            Dni = "";
            Nombre = "";
            Apellidos = "";
            Email = "";
            Especialidad = "";
        }


        private bool Validar(int idProfesor)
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
            if (Email != "" && !Email.Contains("@"))
            {
                Mensaje = "El email no es válido.";
                return false;
            }

            using var db = new EscuelaContext();
            if (db.Profesores.Any(p => p.Dni == Dni && p.Id != idProfesor))
            {
                Mensaje = "Ya existe un profesor con ese DNI.";
                return false;
            }

            return true;
        }

        private void PasarDatos(Profesor profesor)
        {
            profesor.Dni = Dni;
            profesor.Nombre = Nombre;
            profesor.Apellidos = Apellidos;
            profesor.Email = Email;
            profesor.Especialidad = Especialidad;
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
                Profesor profesor = new Profesor();
                PasarDatos(profesor);
                db.Profesores.Add(profesor);
                db.SaveChanges();

                Cargar();
                Mensaje = "Profesor guardado.";
            }
            catch (Exception ex)
            {
                Mensaje = "Error al guardar: " + ex.Message;
            }
        }


        private void Modificar()
        {
            if (ProfesorSeleccionado == null)
            {
                return;
            }
            if (!Validar(ProfesorSeleccionado.Id))
            {
                return;
            }

            try
            {
                using var db = new EscuelaContext();
                Profesor? profesor = db.Profesores.Find(ProfesorSeleccionado.Id);
                if (profesor != null)
                {
                    PasarDatos(profesor);
                    db.SaveChanges();
                }

                Cargar();
                Mensaje = "Profesor modificado.";
            }
            catch (Exception ex)
            {
                Mensaje = "Error al modificar: " + ex.Message;
            }
        }


        private void Borrar()
        {
            if (ProfesorSeleccionado == null)
            {
                return;
            }

            try
            {
                using var db = new EscuelaContext();
                Profesor? profesor = db.Profesores.Find(ProfesorSeleccionado.Id);
                if (profesor != null)
                {
                    db.Profesores.Remove(profesor);
                    db.SaveChanges();
                }

                Cargar();
                Mensaje = "Profesor borrado.";
            }
            catch (Exception ex)
            {
                Mensaje = "Error al borrar: " + ex.Message;
            }
        }
    }
}
