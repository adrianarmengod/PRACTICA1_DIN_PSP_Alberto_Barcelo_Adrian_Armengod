using ServicioProcesamiento.ViewModels;
using System.Windows;

namespace ServicioProcesamiento
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            this.DataContext = new MainViewModel();
        }
    }
}
