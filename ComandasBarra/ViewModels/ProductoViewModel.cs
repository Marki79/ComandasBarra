using System.Windows.Media;

namespace ComandasBarra.ViewModels
{
    // Un producto de la carta y las unidades que lleva la comanda
    public class ProductoViewModel : ObservableObject
    {
        public ProductoViewModel(string nombre, string categoria, decimal precio, string colorHex)
        {
            Nombre = nombre;
            Categoria = categoria;
            Precio = precio;

            // Convierte el texto del color (#2F6FED) en un pincel
            var pincel = (Brush)new BrushConverter().ConvertFromString(colorHex)!;
            pincel.Freeze();
            ColorCategoria = pincel;
        }

        // Estos datos no cambian
        public string Nombre { get; }
        public string Categoria { get; }
        public decimal Precio { get; }
        public Brush ColorCategoria { get; }

        // La cantidad sí cambia, así que avisa a la pantalla
        private int _cantidad;
        public int Cantidad
        {
            get => _cantidad;
            set
            {
                if (SetField(ref _cantidad, value))
                    OnPropertyChanged(nameof(Subtotal));   // el subtotal depende de la cantidad
            }
        }

        // Se calcula al leerlo
        public decimal Subtotal => Precio * Cantidad;
    }
}