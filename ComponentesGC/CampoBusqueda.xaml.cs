using System.ComponentModel;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace ComponentesGC
{
    // Caja de búsqueda. No busca ella: ejecuta el comando que le pasen
    public partial class CampoBusqueda : UserControl
    {
        public CampoBusqueda()
        {
            InitializeComponent();
        }

        // Texto escrito en la caja
        [Category("Búsqueda"), Description("Texto escrito en la caja.")]
        public string Texto
        {
            get { return (string)GetValue(TextoProperty); }
            set { SetValue(TextoProperty, value); }
        }

        public static readonly DependencyProperty TextoProperty =
            DependencyProperty.Register(nameof(Texto), typeof(string), typeof(CampoBusqueda),
                new FrameworkPropertyMetadata("", FrameworkPropertyMetadataOptions.BindsTwoWayByDefault));

        // Texto gris de ayuda cuando la caja está vacía
        [Category("Búsqueda"), Description("Texto de ayuda cuando la caja está vacía.")]
        public string Marcador
        {
            get { return (string)GetValue(MarcadorProperty); }
            set { SetValue(MarcadorProperty, value); }
        }

        public static readonly DependencyProperty MarcadorProperty =
            DependencyProperty.Register(nameof(Marcador), typeof(string), typeof(CampoBusqueda),
                new PropertyMetadata("Buscar producto o categoría y pulsa Intro"));

        // Comando que se ejecuta al buscar (lo da el ViewModel)
        [Category("Búsqueda"), Description("Comando que se ejecuta al buscar. Recibe el texto como parámetro.")]
        public ICommand? BuscarCommand
        {
            get { return (ICommand?)GetValue(BuscarCommandProperty); }
            set { SetValue(BuscarCommandProperty, value); }
        }

        public static readonly DependencyProperty BuscarCommandProperty =
            DependencyProperty.Register(nameof(BuscarCommand), typeof(ICommand), typeof(CampoBusqueda),
                new PropertyMetadata(null));

        // Ejecuta el comando pasándole el texto
        private void Buscar()
        {
            if (BuscarCommand?.CanExecute(Texto) == true)
                BuscarCommand.Execute(Texto);
        }

        // Al pulsar Intro, busca
        private void Caja_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Enter)
            {
                Buscar();
                e.Handled = true;
            }
        }

        // Al pulsar la X, borra el texto y busca (así se ve toda la carta)
        private void Limpiar_Click(object sender, RoutedEventArgs e)
        {
            Texto = "";
            Buscar();
        }
    }
}