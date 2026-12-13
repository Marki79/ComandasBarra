using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Windows.Data;
using System.Windows.Input;
using ComandasBarra.Servicios;

namespace ComandasBarra.ViewModels
{
    // Tiene los datos y la lógica de la ventana principal
    public class MainViewModel : ObservableObject
    {
        private const int MaxCantidad = 20;   // máximo de unidades por producto
        private string _filtro = "";          // texto que se está buscando

        public MainViewModel()
        {
            const string azul = "#2F6FED", naranja = "#F08A00", rosa = "#E0457B", verde = "#1F9D55";

            // La carta: 14 productos de 4 categorías
            Productos.Add(new ProductoViewModel("Café solo", "Bebidas", 1.10m, azul));
            Productos.Add(new ProductoViewModel("Café con leche", "Bebidas", 1.30m, azul));
            Productos.Add(new ProductoViewModel("Cola Cao", "Bebidas", 1.40m, azul));
            Productos.Add(new ProductoViewModel("Zumo de naranja", "Bebidas", 2.00m, azul));
            Productos.Add(new ProductoViewModel("Agua mineral", "Bebidas", 0.80m, azul));
            Productos.Add(new ProductoViewModel("Tostada con aceite", "Tostadas", 1.50m, naranja));
            Productos.Add(new ProductoViewModel("Tostada de tomate", "Tostadas", 1.80m, naranja));
            Productos.Add(new ProductoViewModel("Tostada de jamón", "Tostadas", 2.80m, naranja));
            Productos.Add(new ProductoViewModel("Mollete con manteca", "Tostadas", 2.20m, naranja));
            Productos.Add(new ProductoViewModel("Croissant", "Bollería", 1.50m, rosa));
            Productos.Add(new ProductoViewModel("Napolitana", "Bollería", 1.60m, rosa));
            Productos.Add(new ProductoViewModel("Bizcocho casero", "Bollería", 1.40m, rosa));
            Productos.Add(new ProductoViewModel("Salmorejo", "Platos", 3.50m, verde));
            Productos.Add(new ProductoViewModel("Flamenquín", "Platos", 4.50m, verde));

            // Cuando cambie la cantidad de un producto, hay que recalcular el total
            foreach (var p in Productos)
                p.PropertyChanged += Producto_PropertyChanged;

            // Vista de la lista para poder filtrar
            Carta = CollectionViewSource.GetDefaultView(Productos);
            Carta.Filter = Coincide;

            BuscarCommand = new RelayCommand(Buscar);
        }

        public ObservableCollection<ProductoViewModel> Productos { get; } = new();
        public ICollectionView Carta { get; }                              // lista filtrada
        public ObservableCollection<string> Registro { get; } = new();     // líneas del registro
        public ICommand BuscarCommand { get; }

        // ---------- Comanda ----------
        private int _comensales = 1;
        public int Comensales
        {
            get => _comensales;
            set => SetField(ref _comensales, value);
        }

        // Productos con cantidad mayor que 0
        public IEnumerable<ProductoViewModel> Lineas => Productos.Where(p => p.Cantidad > 0).ToList();
        // Suma de todos los subtotales
        public decimal Total => Productos.Sum(p => p.Subtotal);
        // Suma de todas las unidades
        public int TotalUnidades => Productos.Sum(p => p.Cantidad);

        // Cuando cambia la cantidad de un producto, avisa para actualizar líneas y totales
        private void Producto_PropertyChanged(object? sender, PropertyChangedEventArgs e)
        {
            if (e.PropertyName == nameof(ProductoViewModel.Cantidad))
            {
                OnPropertyChanged(nameof(Lineas));
                OnPropertyChanged(nameof(Total));
                OnPropertyChanged(nameof(TotalUnidades));
            }
        }

        // Pone todo a cero
        public void NuevaComanda()
        {
            foreach (var p in Productos)
                p.Cantidad = 0;
            Comensales = 1;
        }

        // Añade una línea arriba del registro: "19:22 · Croissant: 1 → 2"
        public void RegistrarCambio(string producto, int anterior, int nuevo)
        {
            Registro.Insert(0, $"{DateTime.Now:HH:mm} · {producto}: {anterior} → {nuevo}");
        }

        // ---------- Búsqueda ----------
        // Texto bajo la caja de búsqueda: «4 resultado(s) para «tostada»»
        public string ResumenBusqueda
        {
            get
            {
                // Si no hay nada buscado, no se muestra texto
                if (_filtro == "")
                {
                    return "";
                }

                // Cuenta los productos que cumplen el filtro
                int cantidad = 0;
                foreach (var producto in Productos)
                {
                    if (Coincide(producto))
                    {
                        cantidad++;
                    }
                }

                return $"{cantidad} resultado(s) para «{_filtro}»";
            }
        }

        // Lo ejecuta BuscarCommand. Recibe el texto de la caja
        private void Buscar(object? texto)
        {
            // 1) Guardamos el texto buscado
            string? textoBuscado = texto as string;

            if (textoBuscado == null)
            {
                _filtro = "";
            }
            else
            {
                _filtro = textoBuscado.Trim();   // quita los espacios de los extremos
            }

            // 2) Vuelve a pasar el filtro por todos los productos
            Carta.Refresh();

            // 3) Avisa para que se actualice el texto de resultados
            OnPropertyChanged(nameof(ResumenBusqueda));
        }

        // Filtro: el producto se ve si el texto está en su nombre o en su categoría
        private bool Coincide(object o)
        {
            var p = (ProductoViewModel)o;
            return _filtro.Length == 0
                || p.Nombre.Contains(_filtro, StringComparison.CurrentCultureIgnoreCase)
                || p.Categoria.Contains(_filtro, StringComparison.CurrentCultureIgnoreCase);
        }

        // Guardar y cargar
        // Prepara los datos para guardarlos en el JSON
        public EstadoComanda ObtenerEstado()
        {
            return new EstadoComanda(
                Comensales,
                Productos.Where(p => p.Cantidad > 0).ToDictionary(p => p.Nombre, p => p.Cantidad),
                Registro.ToList());
        }

        // Pone los datos leídos del JSON (comprobando que sean válidos)
        public void Cargar(EstadoComanda? estado)
        {
            // Si no hay datos, no hace nada
            if (estado is null) return;

            // Comensales entre 1 y 12
            Comensales = Math.Clamp(estado.Comensales, 1, 12);

            foreach (var p in Productos)
            {
                int cantidad = 0;
                estado.Cantidades?.TryGetValue(p.Nombre, out cantidad);
                p.Cantidad = Math.Clamp(cantidad, 0, MaxCantidad);   // cantidad entre 0 y 20
            }

            Registro.Clear();
            if (estado.Registro != null)
                foreach (var linea in estado.Registro.Where(l => !string.IsNullOrEmpty(l)))
                    Registro.Add(linea);
        }
    }
}