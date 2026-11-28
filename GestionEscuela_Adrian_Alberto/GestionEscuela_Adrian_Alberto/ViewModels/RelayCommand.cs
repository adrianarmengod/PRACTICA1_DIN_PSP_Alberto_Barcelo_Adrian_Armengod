using System.Windows.Input;

namespace GestionEscuela_Adrian_Alberto.ViewModels
{
    // Comando para enlazar los botones con métodos del ViewModel
    public class RelayCommand : ICommand
    {
        // Acción que se ejecuta al pulsar el botón
        private readonly Action<object?> _execute;
        // Condición para que el botón esté activo
        private readonly Predicate<object?>? _canExecute;

        public RelayCommand(Action<object?> execute, Predicate<object?>? canExecute = null)
        {
            _execute = execute;
            _canExecute = canExecute;
        }

        public bool CanExecute(object? parameter)
        {
            return _canExecute == null || _canExecute(parameter);
        }

        public void Execute(object? parameter)
        {
            _execute(parameter);
        }

        // WPF vuelve a comprobar CanExecute cuando cambia algo en la interfaz
        public event EventHandler? CanExecuteChanged
        {
            add { CommandManager.RequerySuggested += value; }
            remove { CommandManager.RequerySuggested -= value; }
        }
    }
}
