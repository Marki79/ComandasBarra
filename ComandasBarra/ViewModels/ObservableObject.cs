using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace ComandasBarra.ViewModels
{
    // Clase base: avisa a la pantalla cuando una propiedad cambia
    public abstract class ObservableObject : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler? PropertyChanged;

        // Avisa de que la propiedad "nombre" ha cambiado
        protected void OnPropertyChanged([CallerMemberName] string? nombre = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nombre));
        }

        // Guarda el valor nuevo y avisa, pero solo si es distinto del anterior
        protected bool SetField<T>(ref T campo, T valor, [CallerMemberName] string? nombre = null)
        {
            if (EqualityComparer<T>.Default.Equals(campo, valor)) return false;
            campo = valor;
            OnPropertyChanged(nombre);
            return true;
        }
    }
}