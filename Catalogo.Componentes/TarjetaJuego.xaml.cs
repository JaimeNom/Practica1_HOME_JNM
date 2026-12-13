using System;
using System.ComponentModel;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media.Imaging;

namespace Catalogo.Componentes
{
    public partial class TarjetaJuego : UserControl
    {
        private int _juegoId = 0;
        private string _titulo = "Juego de Muestra";
        private string _plataforma = "PC / PS5";
        private decimal _precio = 59.99m;
        private string _caratulaUrl = "https://images.unsplash.com/photo-1542751371-adc38448a05e?w=400";

        [Category("Datos del Juego")]
        [Description("Identificador único del videojuego en la base de datos.")]
        public int JuegoId
        {
            get => _juegoId;
            set => _juegoId = value;
        }

        [Category("Datos del Juego")]
        [Description("Título del videojuego mostrado en la tarjeta.")]
        public string Titulo
        {
            get => _titulo;
            set
            {
                _titulo = value;
                if (lblTitulo != null) lblTitulo.Text = _titulo;
            }
        }

        [Category("Datos del Juego")]
        [Description("Plataforma o género del videojuego.")]
        public string Plataforma
        {
            get => _plataforma;
            set
            {
                _plataforma = value;
                if (lblPlataforma != null) lblPlataforma.Text = _plataforma;
            }
        }

        [Category("Datos del Juego")]
        [Description("Precio del videojuego en euros.")]
        public decimal Precio
        {
            get => _precio;
            set
            {
                _precio = value;
                if (lblPrecio != null) lblPrecio.Text = $"{_precio:0.00} €";
            }
        }

        [Category("Datos del Juego")]
        [Description("URL o ruta de la imagen de carátula del videojuego.")]
        public string CaratulaUrl
        {
            get => _caratulaUrl;
            set
            {
                _caratulaUrl = value;
                CargarImagen(_caratulaUrl);
            }
        }

        [Category("Eventos de Catálogo")]
        [Description("Se dispara cuando el usuario pulsa Añadir al carrito.")]
        public event EventHandler<CarritoEventArgs>? AgregadoAlCarrito;

        [Category("Eventos de Catálogo")]
        [Description("Se dispara al solicitar el detalle del juego.")]
        public event EventHandler<CarritoEventArgs>? VerDetalle;

        public TarjetaJuego()
        {
            InitializeComponent();
            ActualizarVista();
        }

        private void ActualizarVista()
        {
            lblTitulo.Text = _titulo;
            lblPlataforma.Text = _plataforma;
            lblPrecio.Text = $"{_precio:0.00} €";
            CargarImagen(_caratulaUrl);
        }

        private void CargarImagen(string url)
        {
            if (imgCaratula == null || string.IsNullOrWhiteSpace(url)) return;
            try
            {
                BitmapImage bitmap = new BitmapImage();
                bitmap.BeginInit();
                bitmap.UriSource = new Uri(url, UriKind.RelativeOrAbsolute);
                bitmap.CacheOption = BitmapCacheOption.OnLoad;
                bitmap.EndInit();
                imgCaratula.Source = bitmap;
            }
            catch
            {
                imgCaratula.Source = null;
            }
        }

        private void BtnAnadirCarrito_Click(object sender, RoutedEventArgs e)
        {
            LanzarAgregadoAlCarrito();
        }

        public void LanzarAgregadoAlCarrito()
        {
            AgregadoAlCarrito?.Invoke(this, new CarritoEventArgs(_juegoId, _titulo, _plataforma, _precio, _caratulaUrl));
        }
    }
}