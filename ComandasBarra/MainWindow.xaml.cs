using System.ComponentModel;
using System.Windows;
using ComandasBarra.Servicios;
using ComandasBarra.ViewModels;
using ComponentesGC;

namespace ComandasBarra
{
    public partial class MainWindow : Window
    {
        // El ViewModel de la ventana
        private readonly MainViewModel _vm = new();

        public MainWindow()
        {
            InitializeComponent();
            DataContext = _vm;   // los Binding del XAML buscan los datos aquí
        }

        // Al abrir: recupera la comanda guardada
        private void Ventana_Loaded(object sender, RoutedEventArgs e)
        {
            _vm.Cargar(AlmacenEstado.Cargar());
        }

        // Al cerrar: guarda la comanda
        private void Ventana_Closing(object? sender, CancelEventArgs e)
        {
            AlmacenEstado.Guardar(_vm.ObtenerEstado());
        }

        // Un solo manejador para todas las tarjetas (el evento sube hasta el ItemsControl)
        private void Carta_CantidadCambiada(object sender, RoutedPropertyChangedEventArgs<int> e)
        {
            // Solo se registran los cambios hechos con los botones
            if (e is not CantidadCambiadaEventArgs { PorUsuario: true }) return;

            // Saca el producto del selector que ha cambiado y lo apunta en el registro
            if (e.OriginalSource is FrameworkElement { DataContext: ProductoViewModel producto })
                _vm.RegistrarCambio(producto.Nombre, e.OldValue, e.NewValue);
        }

        // Botón «Nueva comanda»
        private void NuevaComanda_Click(object sender, RoutedEventArgs e)
        {
            SelectorComensales.Reiniciar();   // los comensales vuelven a 1
            _vm.NuevaComanda();               // cantidades a 0
        }
    }
}