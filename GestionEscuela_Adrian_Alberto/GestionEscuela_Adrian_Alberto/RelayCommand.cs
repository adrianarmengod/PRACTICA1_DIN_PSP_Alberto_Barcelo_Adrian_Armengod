using System.Windows.Input;

namespace GestionEscuela_Adrian_Alberto
{
    public class RelayCommand : ICommand
    {
        private readonly Action ejecutar;

        public RelayCommand(Action ejecutar)
        {
            this.ejecutar = ejecutar;
        }

        public event EventHandler? CanExecuteChanged;

        public bool CanExecute(object? parameter)
        {
            return true;
        }

        public void Execute(object? parameter)
        {
            ejecutar();
        }
    }
}
