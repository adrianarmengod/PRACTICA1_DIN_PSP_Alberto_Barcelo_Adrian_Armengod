using GestionEscuela_Adrian_Alberto.ViewModels;
using System.Windows;

namespace GestionEscuela_Adrian_Alberto.Views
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
