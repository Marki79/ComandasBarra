using System.ComponentModel;
using System.Windows;
using System.Windows.Controls;

namespace ComponentesGC
{
    // Argumentos del evento: valor anterior y nuevo, y si lo cambió el usuario
    public class CantidadCambiadaEventArgs : RoutedPropertyChangedEventArgs<int>
    {
        public bool PorUsuario { get; }

        public CantidadCambiadaEventArgs(int anterior, int nuevo, bool porUsuario)
            : base(anterior, nuevo, SelectorCantidad.CantidadCambiadaEvent)
        {
            PorUsuario = porUsuario;
        }
    }

    // Control con botón -, número y botón +
    public partial class SelectorCantidad : UserControl
    {
        // Vale true solo cuando se pulsa un botón
        private bool _clicEnCurso;

        public SelectorCantidad()
        {
            InitializeComponent();
            ActualizarBotones();
        }

        // Valor
        [Category("Selector"), Description("Cantidad actual. Se corrige para que quede entre Minimo y Maximo.")]
        public int Valor
        {
            get { return (int)GetValue(ValorProperty); }
            set { SetValue(ValorProperty, value); }
        }

        // Valor por defecto 0, TwoWay por defecto, con callback de cambio y de corrección
        public static readonly DependencyProperty ValorProperty =
            DependencyProperty.Register(nameof(Valor), typeof(int), typeof(SelectorCantidad),
                new FrameworkPropertyMetadata(0,
                    FrameworkPropertyMetadataOptions.BindsTwoWayByDefault,
                    AlCambiarValor,
                    CorregirValor));

        // Si el valor se sale de los límites, lo deja dentro (sin error)
        private static object CorregirValor(DependencyObject d, object baseValue)
        {
            var s = (SelectorCantidad)d;
            int v = (int)baseValue;
            return Math.Min(Math.Max(v, s.Minimo), s.Maximo);
        }

        // Cuando Valor cambia: actualiza los botones y lanza el evento
        private static void AlCambiarValor(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            var s = (SelectorCantidad)d;
            s.ActualizarBotones();
            s.RaiseEvent(new CantidadCambiadaEventArgs((int)e.OldValue, (int)e.NewValue, s._clicEnCurso));
        }

        // Minimo 
        [Category("Selector"), Description("Valor mínimo. No puede ser negativo.")]
        public int Minimo
        {
            get { return (int)GetValue(MinimoProperty); }
            set { SetValue(MinimoProperty, value); }
        }

        public static readonly DependencyProperty MinimoProperty =
            DependencyProperty.Register(nameof(Minimo), typeof(int), typeof(SelectorCantidad),
                new PropertyMetadata(0, AlCambiarLimite),
                ValidarMinimo);

        // Si devuelve false, lanza excepción (el mínimo no puede ser negativo)
        private static bool ValidarMinimo(object value) => (int)value >= 0;

        // Maximo 
        [Category("Selector"), Description("Valor máximo. Debe ser mayor que 0.")]
        public int Maximo
        {
            get { return (int)GetValue(MaximoProperty); }
            set { SetValue(MaximoProperty, value); }
        }

        public static readonly DependencyProperty MaximoProperty =
            DependencyProperty.Register(nameof(Maximo), typeof(int), typeof(SelectorCantidad),
                new PropertyMetadata(10, AlCambiarLimite),
                ValidarMaximo);

        // El máximo tiene que ser mayor que 0
        private static bool ValidarMaximo(object value) => (int)value > 0;

        // Si cambia el mínimo o el máximo, se corrige Valor otra vez
        private static void AlCambiarLimite(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            var s = (SelectorCantidad)d;
            s.CoerceValue(ValorProperty);
            s.ActualizarBotones();
        }

        // Evento enrutado 
        public static readonly RoutedEvent CantidadCambiadaEvent = EventManager.RegisterRoutedEvent(
            name: "CantidadCambiada",
            routingStrategy: RoutingStrategy.Bubble,
            handlerType: typeof(RoutedPropertyChangedEventHandler<int>),
            ownerType: typeof(SelectorCantidad));

        public event RoutedPropertyChangedEventHandler<int> CantidadCambiada
        {
            add { AddHandler(CantidadCambiadaEvent, value); }
            remove { RemoveHandler(CantidadCambiadaEvent, value); }
        }

        // Método público 
        // Vuelve al valor mínimo
        public void Reiniciar()
        {
            Valor = Minimo;
        }

        // Parte interna 
        // Desactiva el - en el mínimo y el + en el máximo
        private void ActualizarBotones()
        {
            BotonMenos.IsEnabled = Valor > Minimo;
            BotonMas.IsEnabled = Valor < Maximo;
        }

        private void Click_Mas(object sender, RoutedEventArgs e)
        {
            CambiarPorUsuario(+1);
        }

        private void Click_Menos(object sender, RoutedEventArgs e)
        {
            CambiarPorUsuario(-1);
        }

        // Cambia Valor avisando de que lo ha hecho el usuario
        private void CambiarPorUsuario(int paso)
        {
            _clicEnCurso = true;
            try { Valor += paso; }
            finally { _clicEnCurso = false; }
        }
    }
}