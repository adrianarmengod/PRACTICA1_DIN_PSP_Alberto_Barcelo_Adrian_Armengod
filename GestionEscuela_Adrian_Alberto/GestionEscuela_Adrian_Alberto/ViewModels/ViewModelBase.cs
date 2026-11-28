using System.ComponentModel;

namespace GestionEscuela_Adrian_Alberto.ViewModels
{
    // Clase base de los ViewModel: avisa a la vista cuando cambia una propiedad
    public class ViewModelBase : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler? PropertyChanged;

        // Notifica a la interfaz que una propiedad ha cambiado
        protected void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
