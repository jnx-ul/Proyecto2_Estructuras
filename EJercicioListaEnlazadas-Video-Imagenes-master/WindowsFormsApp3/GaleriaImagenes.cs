using System;
using System.Drawing;
using System.Windows.Forms;
using WindowsFormsApp3;

namespace ListaEnlazadaImagenes
{
    public partial class GaleriaImagenes : Form
    {
        private ListaSimpleEnlazada galeriaImagenes;
        public GaleriaImagenes()
        {
            InitializeComponent();
            // 1. Inicializar la lista enlazada y cargar imágenes al inicio.
            InicializarGaleria();

            configuracionBotones(@"Imagenes\btnAnterior.png", btnAnterior);
            configuracionBotones(@"Imagenes\btnSiguiente.png", btnSiguiente);
            configuracionBotones("", btnReiniciar);
            configuracionBotones("", btnSalir);
        }

        #region Métodos privados
        private void InicializarGaleria()
        {
            galeriaImagenes = new ListaSimpleEnlazada();

            galeriaImagenes.AgregarImagen(@"Imagenes\VolcanArenal.jpg");
            galeriaImagenes.AgregarImagen(@"Imagenes\MonteVerde.jpg");
            galeriaImagenes.AgregarImagen(@"Imagenes\OsoPerezoso.jpg");
            galeriaImagenes.AgregarImagen(@"Imagenes\Nauyaca.jpg");
            galeriaImagenes.AgregarImagen(@"Imagenes\PuertoViejo.jpg");
            galeriaImagenes.AgregarImagen(@"Imagenes\ManuelAntonio.jpg");
            galeriaImagenes.AgregarImagen(@"Imagenes\MarinoBallena.jpeg");
            galeriaImagenes.AgregarImagen(@"Imagenes\TeatroNacional.jpg");

            // Mostrar la primera imagen al cargar el formulario
            ActualizarPictureBox(galeriaImagenes.ObtenerImagenActual());
        }

        // Función de utilidad para actualizar el PictureBox
        private void ActualizarPictureBox(Image img)
        {
            if (img != null)
            {
                pictureBoxImagen.Image = img;
            }
        }

        /// <summary>
        /// Asigna a los botones transparencia e imagen
        /// </summary>
        /// <param name="ruta"></param>
        /// <param name="boton"></param>
        private void configuracionBotones(string ruta, Button boton)
        {
            boton.FlatStyle = FlatStyle.Flat;
            boton.FlatAppearance.BorderSize = 0;
            boton.BackColor = Color.Transparent;
            boton.ForeColor = Color.White;
            boton.BackgroundImageLayout = ImageLayout.Stretch;

            boton.FlatAppearance.MouseDownBackColor = Color.Transparent;
            boton.FlatAppearance.MouseOverBackColor = Color.Transparent;

            boton.TabStop = false;
            boton.Cursor = Cursors.Hand;

            if(ruta != "")
            {
                boton.Image = Image.FromFile(ruta);
                boton.ImageAlign = ContentAlignment.MiddleCenter;
            }
        }

        #region Botones

        private void btnAnterior_Click(object sender, EventArgs e)
        {
            Image anteriorImg = galeriaImagenes.ObtenerImagenAnterior();

            if (anteriorImg != null)
            {
                ActualizarPictureBox(anteriorImg);
            } 

        }

        private void btnSiguiente_Click(object sender, EventArgs e)
        {
            // Esto llama al método de la lista enlazada que avanza el puntero interno
            Image siguienteImg = galeriaImagenes.ObtenerSiguienteImagen();

            // Actualiza la UI
            ActualizarPictureBox(siguienteImg);
        }

        private void btnReiniciar_Click(object sender, EventArgs e)
        {
            // Esto llama al método de la lista enlazada que resetea el puntero 'actual' a 'Cabeza'
            galeriaImagenes.Reiniciar();

            // Actualiza la UI con la imagen de la Cabeza
            ActualizarPictureBox(galeriaImagenes.ObtenerImagenActual());
        }

        private void btnSalir_Click(object sender, EventArgs e)
        {
            Inicio inicio = new Inicio();
            inicio.Show();
            this.Hide();
        }

        #endregion

        #endregion

    }
}
