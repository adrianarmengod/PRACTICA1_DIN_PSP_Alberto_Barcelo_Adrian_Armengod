using System.IO;
using System.Windows;

namespace GestionEscuela_Adrian_Alberto.Views
{
    public partial class LoginWindow : Window
    {
        private string archivoUsuario = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.Desktop), "usuario_escuela.txt");

        public LoginWindow()
        {
            InitializeComponent();

            if (File.Exists(archivoUsuario))
            {
                txtUsuario.Text = File.ReadAllText(archivoUsuario);
                chkRecordar.IsChecked = true;
            }
        }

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
