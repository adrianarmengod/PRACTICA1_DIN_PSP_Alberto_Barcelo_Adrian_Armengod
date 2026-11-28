using ServicioProcesamiento.ViewModels;
using System.Windows;

namespace ServicioProcesamiento
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            // La ventana se enlaza con su ViewModel
            this.DataContext = new MainViewModel();
        }
    }
}
