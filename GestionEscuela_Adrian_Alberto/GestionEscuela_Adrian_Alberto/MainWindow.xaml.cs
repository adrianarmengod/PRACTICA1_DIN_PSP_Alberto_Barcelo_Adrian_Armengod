using GestionEscuela_Adrian_Alberto.ViewModels;
using System.Windows;

namespace GestionEscuela_Adrian_Alberto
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
