using System.Collections.ObjectModel;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace Practica1_JNM
{
    public partial class CarritoWindow : Window
    {
        private readonly ObservableCollection<Juego> _itemsCarrito;

        public CarritoWindow(ObservableCollection<Juego> itemsCarrito)
        {
            InitializeComponent();
            _itemsCarrito = itemsCarrito;
            lstCarrito.ItemsSource = _itemsCarrito;
            ActualizarTotal();
        }

        private void ActualizarTotal()
        {
            decimal total = _itemsCarrito.Sum(j => j.Precio);
            lblTotalCarrito.Text = $"{total:0.00} €";
        }

        private void BtnQuitarJuego_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button btn && btn.Tag is Juego juegoSeleccionado)
            {
                _itemsCarrito.Remove(juegoSeleccionado);
                ActualizarTotal();
            }
        }

        private void BtnVaciar_Click(object sender, RoutedEventArgs e)
        {
            _itemsCarrito.Clear();
            ActualizarTotal();
        }

        private void BtnCerrar_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }
    }
}