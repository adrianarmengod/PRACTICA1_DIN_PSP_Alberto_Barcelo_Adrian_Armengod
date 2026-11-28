using System.Windows;

namespace ServicioProcesamiento.Views
{
    public partial class AcercaDeWindow : Window
    {
        public AcercaDeWindow()
        {
            InitializeComponent();
        }

        private void Cerrar_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }
    }
}
