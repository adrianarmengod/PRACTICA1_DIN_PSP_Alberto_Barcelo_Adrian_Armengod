using System.Windows;

namespace GestionEscuela_Adrian_Alberto
{
    public partial class ProfesoresWindow : Window
    {
        public ProfesoresWindow()
        {
            InitializeComponent();
            this.DataContext = new ProfesoresViewModel();
        }
    }
}
