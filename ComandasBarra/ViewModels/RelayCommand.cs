using System.Windows.Input;

namespace ComandasBarra.ViewModels
{
    // Comando sencillo: ejecuta el método que se le pasa
    public class RelayCommand : ICommand
    {
        private readonly Action<object?> _ejecutar;

        public RelayCommand(Action<object?> ejecutar)
        {
            _ejecutar = ejecutar;
        }

        // Obligatorio por la interfaz, pero no lo usamos
        public event EventHandler? CanExecuteChanged
        {
            add { }
            remove { }
        }

        // Siempre se puede ejecutar
        public bool CanExecute(object? parameter) => true;

        // Llama al método guardado
        public void Execute(object? parameter) => _ejecutar(parameter);
    }
}