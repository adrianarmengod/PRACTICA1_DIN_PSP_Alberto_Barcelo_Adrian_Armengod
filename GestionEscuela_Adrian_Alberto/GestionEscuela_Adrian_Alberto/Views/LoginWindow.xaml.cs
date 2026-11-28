using System.IO;
using System.Windows;

namespace GestionEscuela_Adrian_Alberto.Views
{
    // Ventana de inicio de sesión (usuario admin y contraseña 1234)
    public partial class LoginWindow : Window
    {
        // Archivo del escritorio donde se guarda el usuario si se marca Recordar
        private string archivoUsuario = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.Desktop), "usuario_escuela.txt");

        public LoginWindow()
        {
            InitializeComponent();

            // Si hay un usuario guardado lo ponemos en el TextBox
            if (File.Exists(archivoUsuario))
            {
                txtUsuario.Text = File.ReadAllText(archivoUsuario);
                chkRecordar.IsChecked = true;
            }
        }

        // Comprueba el usuario y la contraseña
        // (la contraseña del PasswordBox se lee desde el código porque no admite Binding)
        private void Entrar_Click(object sender, RoutedEventArgs e)
        {
            string usuario = txtUsuario.Text;
            string password = pwdContrasena.Password;

            if (usuario == "admin" && password == "1234")
            {
                if (chkRecordar.IsChecked == true)
                {
                    File.WriteAllText(archivoUsuario, usuario);
                }
                else if (File.Exists(archivoUsuario))
                {
                    File.Delete(archivoUsuario);
                }

                // Abrimos la ventana principal y cerramos esta
                MainWindow ventana = new MainWindow();
                ventana.Show();
                Close();
            }
            else
            {
                txtError.Text = "Usuario o contraseña incorrectos.";
            }
        }

        // Cierra la aplicación
        private void Cancelar_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }
    }
}
