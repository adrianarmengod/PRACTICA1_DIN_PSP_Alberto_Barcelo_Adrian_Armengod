using System.Windows;

namespace GestionEscuela_Adrian_Alberto
{
    /// <summary>
    /// View: no tiene lógica, solo conecta la ventana con su ViewModel.
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            DataContext = new MainViewModel();
        }
    }
}
