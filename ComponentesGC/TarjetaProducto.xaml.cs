using System.ComponentModel;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace ComponentesGC
{
    // Tarjeta de un producto (contiene un SelectorCantidad)
    public partial class TarjetaProducto : UserControl
    {
        public TarjetaProducto()
        {
            InitializeComponent();
        }

        // Nombre 
        [Category("Producto"), Description("Nombre que se muestra en la tarjeta.")]
        public string Nombre
        {
            get { return (string)GetValue(NombreProperty); }
            set { SetValue(NombreProperty, value); }
        }

        public static readonly DependencyProperty NombreProperty =
            DependencyProperty.Register(nameof(Nombre), typeof(string), typeof(TarjetaProducto),
                new PropertyMetadata("Producto"));

        // Precio
        [Category("Producto"), Description("Precio por unidad en euros. Nunca es negativo.")]
        public decimal Precio
        {
            get { return (decimal)GetValue(PrecioProperty); }
            set { SetValue(PrecioProperty, value); }
        }

        // Si cambia el precio se recalcula el subtotal
        public static readonly DependencyProperty PrecioProperty =
            DependencyProperty.Register(nameof(Precio), typeof(decimal), typeof(TarjetaProducto),
                new PropertyMetadata(0m, RecalcularSubtotal, CorregirPrecio));

        // Si el precio es negativo, lo pone a 0
        private static object CorregirPrecio(DependencyObject d, object baseValue)
        {
            return (decimal)baseValue < 0 ? 0m : baseValue;
        }

        // ColorCategoria 
        [Category("Producto"), Description("Color de la categoría del producto.")]
        public Brush ColorCategoria
        {
            get { return (Brush)GetValue(ColorCategoriaProperty); }
            set { SetValue(ColorCategoriaProperty, value); }
        }

        public static readonly DependencyProperty ColorCategoriaProperty =
            DependencyProperty.Register(nameof(ColorCategoria), typeof(Brush), typeof(TarjetaProducto),
                new PropertyMetadata(Brushes.Gray));

        // Cantidad 
        [Category("Producto"), Description("Unidades pedidas. Es la cantidad del selector interno.")]
        public int Cantidad
        {
            get { return (int)GetValue(CantidadProperty); }
            set { SetValue(CantidadProperty, value); }
        }

        // TwoWay por defecto. Si cambia la cantidad se recalcula el subtotal
        public static readonly DependencyProperty CantidadProperty =
            DependencyProperty.Register(nameof(Cantidad), typeof(int), typeof(TarjetaProducto),
                new FrameworkPropertyMetadata(0,
                    FrameworkPropertyMetadataOptions.BindsTwoWayByDefault,
                    RecalcularSubtotal));

        // Subtotal (solo lectura) 
        [Category("Producto"), Description("Precio × Cantidad. Solo lectura."), ReadOnly(true)]
        public decimal Subtotal
        {
            get { return (decimal)GetValue(SubtotalProperty); }   // no tiene set
        }

        // La "llave" privada es lo que permite escribir el valor desde dentro
        private static readonly DependencyPropertyKey SubtotalKey =
            DependencyProperty.RegisterReadOnly(nameof(Subtotal), typeof(decimal), typeof(TarjetaProducto),
                new PropertyMetadata(0m));

        public static readonly DependencyProperty SubtotalProperty = SubtotalKey.DependencyProperty;

        // Calcula Precio × Cantidad (se llama al cambiar el precio o la cantidad)
        private static void RecalcularSubtotal(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            var t = (TarjetaProducto)d;
            t.SetValue(SubtotalKey, t.Precio * t.Cantidad);
        }
    }
}