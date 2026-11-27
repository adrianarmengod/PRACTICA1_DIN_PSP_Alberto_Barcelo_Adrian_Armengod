using System.IO;
using System.Windows;

namespace GestionEscuela_Adrian_Alberto
{
    /// <summary>
    /// Ventana de acceso. La contraseña de un PasswordBox no se puede enlazar con Binding
    /// (por seguridad), por eso en esta ventana se leen los controles desde el código.
    /// </summary>
    public partial class LoginWindow : Window
    {
        // Usuario y contraseña de la práctica (fijos, es solo un acceso de ejemplo)
        private const string UsuarioCorrecto = "admin";
        private const string ContrasenaCorrecta = "1234";

        // Archivo donde se guarda el usuario si está marcado "Recordar usuario"
        private readonly string archivoUsuario = Path.Combine(AppContext.BaseDirectory, "usuario.txt");

        public LoginWindow()
        {
            InitializeComponent();

            // Si había un usuario recordado lo ponemos y marcamos la casilla
            if (File.Exists(archivoUsuario))
            {
                txtUsuario.Text = File.ReadAllText(archivoUsuario);
                chkRecordar.IsChecked = true;
            }
        }

        private void Entrar_Click(object sender, RoutedEventArgs e)
        {
            if (txtUsuario.Text == UsuarioCorrecto && pwdContrasena.Password == ContrasenaCorrecta)
            {
                if (chkRecordar.IsChecked == true)
                {
                    File.WriteAllText(archivoUsuario, txtUsuario.Text);
                }
                else if (File.Exists(archivoUsuario))
                {
                    File.Delete(archivoUsuario);
                }

                MainWindow ventana = new MainWindow();
                ventana.Show();
                Close();
            }
            else
            {
                txtError.Text = "Usuario o contraseña incorrectos.";
            }
        }

        private void Cancelar_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }
    }
}
