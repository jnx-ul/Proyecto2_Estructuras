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
                pictureBoxImagen.Image = img;
        }

        /// <summary>
        /// Quita a los botones el estilo por default y los deja transparentes, también asigna una imagen (si la tuviera)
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

            if(ruta != "") //si no hay ruta no le coloca imagen y queda transparente
            {
                boton.Image = Image.FromFile(ruta);
                boton.ImageAlign = ContentAlignment.MiddleCenter;
            }
        }

        #region Botones

        /// <summary>
        /// Obtiene la imagen anterior (si la hubiera) y actualiza la imagen en pantalla.
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void btnAnterior_Click(object sender, EventArgs e)
        {
            Image anteriorImg = galeriaImagenes.ObtenerImagenAnterior();

            if (anteriorImg != null)
                ActualizarPictureBox(anteriorImg);
        }

        /// <summary>
        /// Obtiene la imagen siguiente (si la hubiera) y actualiza la imagen en pantalla.
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void btnSiguiente_Click(object sender, EventArgs e)
        {
            // Esto llama al método de la lista enlazada que avanza el puntero interno
            Image siguienteImg = galeriaImagenes.ObtenerSiguienteImagen();

            // Actualiza la UI
            if (siguienteImg != null)
                ActualizarPictureBox(siguienteImg);
        }

        /// <summary>
        /// Esto llama al método de la lista enlazada que resetea el puntero 'actual' a 'Cabeza'
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void btnReiniciar_Click(object sender, EventArgs e)
        {
            galeriaImagenes.Reiniciar();

            // Actualiza la UI con la imagen de la Cabeza
            ActualizarPictureBox(galeriaImagenes.ObtenerImagenActual());
        }

        /// <summary>
        /// Se devuelve al menú principal
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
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
