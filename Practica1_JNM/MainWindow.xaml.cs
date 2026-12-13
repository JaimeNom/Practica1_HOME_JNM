using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Globalization;
using System.Linq;
using System.Speech.Recognition;
using System.Speech.Synthesis;
using System.Windows;
using System.Windows.Media;
using Catalogo.Componentes;

namespace Practica1_JNM
{
    public partial class MainWindow : Window
    {
        private readonly ObservableCollection<Juego> _carrito = new ObservableCollection<Juego>();
        private List<Juego> _juegosCatalogo = new List<Juego>();

        private SpeechRecognitionEngine? _reconocedorVoz;
        private readonly SpeechSynthesizer _sintetizadorVoz = new SpeechSynthesizer();
        private bool _vozActiva = false;

        public MainWindow()
        {
            InitializeComponent();
            _carrito.CollectionChanged += (s, e) => ActualizarResumenCarrito();
            CargarCatalogoDesdeBD();
            InicializarMotorVoz();
        }

        public MainWindow(string usuario) : this()
        {
            lblUsuarioBienvenida.Text = $"Hola, {usuario}";
        }

        // 1. CARGA DEL CATÁLOGO DESDE MYSQL USANDO EL COMPONENTE TarjetaJuego
        private void CargarCatalogoDesdeBD()
        {
            try
            {
                panelJuegos.Children.Clear();
                _juegosCatalogo = DatabaseHelper.ObtenerJuegos();

                foreach (Juego juego in _juegosCatalogo)
                {
                    TarjetaJuego tarjeta = new TarjetaJuego
                    {
                        JuegoId = juego.Id,
                        Titulo = juego.Titulo,
                        Plataforma = juego.Plataforma,
                        Precio = juego.Precio,
                        CaratulaUrl = juego.CaratulaUrl
                    };

                    tarjeta.AgregadoAlCarrito += Tarjeta_AgregadoAlCarrito;
                    panelJuegos.Children.Add(tarjeta);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al cargar los juegos desde MySQL: {ex.Message}",
                    "Error de Base de Datos", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        // 2. SUSCRIPCIÓN AL EVENTO AgregadoAlCarrito DEL COMPONENTE
        private void Tarjeta_AgregadoAlCarrito(object? sender, CarritoEventArgs e)
        {
            _carrito.Add(new Juego
            {
                Id = e.JuegoId,
                Titulo = e.Titulo,
                Plataforma = e.Plataforma,
                Precio = e.Precio,
                CaratulaUrl = e.CaratulaUrl
            });
        }

        private void ActualizarResumenCarrito()
        {
            int cantidad = _carrito.Count;
            decimal total = _carrito.Sum(j => j.Precio);
            lblContadorCarrito.Text = cantidad.ToString();
            lblTotalHeader.Text = $"{total:0.00} €";
        }

        private void BtnVerCarrito_Click(object sender, RoutedEventArgs e)
        {
            AbrirVentanaCarrito();
        }

        private void AbrirVentanaCarrito()
        {
            CarritoWindow ventanaCarrito = new CarritoWindow(_carrito)
            {
                Owner = this
            };
            ventanaCarrito.ShowDialog();
        }

        private void BtnRecargarCatalogo_Click(object sender, RoutedEventArgs e)
        {
            CargarCatalogoDesdeBD();
        }

        // 3. INTERFAZ NATURAL POR VOZ (System.Speech)
        private void InicializarMotorVoz()
        {
            try
            {
                // Busca reconocedor en español o usa el predeterminado del sistema
                RecognizerInfo? info = SpeechRecognitionEngine.InstalledRecognizers()
                    .FirstOrDefault(r => r.Culture.TwoLetterISOLanguageName.Equals("es", StringComparison.OrdinalIgnoreCase))
                    ?? SpeechRecognitionEngine.InstalledRecognizers().FirstOrDefault();

                if (info == null)
                {
                    lblEstadoVoz.Text = "No hay motores de reconocimiento de voz instalados en Windows.";
                    return;
                }

                _reconocedorVoz = new SpeechRecognitionEngine(info);

                Choices comandos = new Choices(new[]
                {
                    "añadir cyberpunk",
                    "añadir elden ring",
                    "añadir forza",
                    "añadir god of war",
                    "añadir red dead",
                    "añadir hollow knight",
                    "añadir primero",
                    "ver carrito",
                    "abrir carrito",
                    "vaciar carrito",
                    "actualizar",
                    "recargar catálogo"
                });

                GrammarBuilder gb = new GrammarBuilder(comandos) { Culture = info.Culture };
                Grammar gramatica = new Grammar(gb);

                _reconocedorVoz.LoadGrammar(gramatica);
                _reconocedorVoz.SetInputToDefaultAudioDevice();
                _reconocedorVoz.SpeechRecognized += ReconocedorVoz_SpeechRecognized;
                _reconocedorVoz.SpeechRecognitionRejected += ReconocedorVoz_SpeechRecognitionRejected;

                _reconocedorVoz.RecognizeAsync(RecognizeMode.Multiple);
                _vozActiva = true;
                btnToggleVoz.Content = "🎙 Voz Activa";
                btnToggleVoz.Background = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#16A34A"));
            }
            catch (Exception ex)
            {
                lblEstadoVoz.Text = $"Micrófono no disponible ({ex.Message}). Puedes usar el cuadro de prueba de voz.";
            }
        }

        private void BtnToggleVoz_Click(object sender, RoutedEventArgs e)
        {
            if (_reconocedorVoz == null)
            {
                InicializarMotorVoz();
                return;
            }

            if (_vozActiva)
            {
                _reconocedorVoz.RecognizeAsyncStop();
                _vozActiva = false;
                btnToggleVoz.Content = "🎙 Activar Voz";
                btnToggleVoz.Background = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#0284C7"));
                lblEstadoVoz.Text = "Reconocimiento de voz en pausa.";
            }
            else
            {
                _reconocedorVoz.RecognizeAsync(RecognizeMode.Multiple);
                _vozActiva = true;
                btnToggleVoz.Content = "🎙 Voz Activa";
                btnToggleVoz.Background = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#16A34A"));
                lblEstadoVoz.Text = "Escuchando comandos de voz...";
            }
        }

        private void ReconocedorVoz_SpeechRecognized(object? sender, SpeechRecognizedEventArgs e)
        {
            if (e.Result.Confidence < 0.55f)
            {
                MostrarInteraccionNoReconocida();
                return;
            }

            ProcesarComandoVoz(e.Result.Text);
        }

        private void ReconocedorVoz_SpeechRecognitionRejected(object? sender, SpeechRecognitionRejectedEventArgs e)
        {
            MostrarInteraccionNoReconocida();
        }

        private void BtnSimularVoz_Click(object sender, RoutedEventArgs e)
        {
            string texto = txtComandoVoz.Text.Trim();
            if (!string.IsNullOrEmpty(texto))
            {
                ProcesarComandoVoz(texto);
            }
        }

        private void ProcesarComandoVoz(string comandoOriginal)
        {
            string cmd = comandoOriginal.Trim().ToLowerInvariant();

            // TC 01 & TC 02: Interacción válida + acción real en el catálogo
            if (cmd == "ver carrito" || cmd == "abrir carrito")
            {
                lblFeedbackVoz.Foreground = Brushes.LightGreen;
                lblFeedbackVoz.Text = $"✔ Interacción reconocida: «{comandoOriginal}» -> Abriendo carrito";
                Hablar("Abriendo el carrito de la compra");
                AbrirVentanaCarrito();
                return;
            }

            if (cmd == "vaciar carrito")
            {
                _carrito.Clear();
                lblFeedbackVoz.Foreground = Brushes.LightGreen;
                lblFeedbackVoz.Text = $"✔ Interacción reconocida: «{comandoOriginal}» -> Carrito vaciado";
                Hablar("El carrito ha sido vaciado");
                return;
            }

            if (cmd == "actualizar" || cmd == "recargar catálogo")
            {
                CargarCatalogoDesdeBD();
                lblFeedbackVoz.Foreground = Brushes.LightGreen;
                lblFeedbackVoz.Text = $"✔ Interacción reconocida: «{comandoOriginal}» -> Catálogo actualizado";
                Hablar("Catálogo actualizado desde la base de datos");
                return;
            }

            if (cmd.StartsWith("añadir "))
            {
                string termino = cmd.Replace("añadir ", "").Trim();
                Juego? encontrado = termino == "primero"
                    ? _juegosCatalogo.FirstOrDefault()
                    : _juegosCatalogo.FirstOrDefault(j => j.Titulo.ToLowerInvariant().Contains(termino));

                if (encontrado != null)
                {
                    _carrito.Add(encontrado);
                    lblFeedbackVoz.Foreground = Brushes.LightGreen;
                    lblFeedbackVoz.Text = $"✔ Interacción reconocida: «{comandoOriginal}» -> Añadido {encontrado.Titulo}";
                    Hablar($"Añadido {encontrado.Titulo} al carrito");
                    return;
                }
            }

            // TC 03: Interacción no reconocida
            MostrarInteraccionNoReconocida();
        }

        private void MostrarInteraccionNoReconocida()
        {
            lblFeedbackVoz.Foreground = Brushes.OrangeRed;
            lblFeedbackVoz.Text = "Interacción no reconocida";
            Hablar("Interacción no reconocida");
        }

        private void Hablar(string mensaje)
        {
            try
            {
                _sintetizadorVoz.SpeakAsyncCancelAll();
                _sintetizadorVoz.SpeakAsync(mensaje);
            }
            catch
            {
                // Ignorar si no hay dispositivo de salida de audio
            }
        }

        private void BtnCerrarSesion_Click(object sender, RoutedEventArgs e)
        {
            LoginWindow login = new LoginWindow();
            login.Show();
            this.Close();
        }

        private void Window_Closing(object? sender, System.ComponentModel.CancelEventArgs e)
        {
            try
            {
                _reconocedorVoz?.RecognizeAsyncStop();
                _reconocedorVoz?.Dispose();
                _sintetizadorVoz.Dispose();
            }
            catch { }
        }
    }
}