using System.Drawing;
using System.Windows.Forms;
using ListaSimplementeEnlazadaVideo;
using WindowsFormsApp3;

namespace ListaEnlazadaImagenes
{
    public partial class Inicio : Form
    {
        public Inicio()
        {
            InitializeComponent();

            configuracionBotones(@"Imagenes\GoogleChrome.png", btnChrome);
            configuracionBotones(@"Imagenes\Fotos.png", btnFotos);
            configuracionBotones(@"Imagenes\TVOnline.png", btnTVOnline);

        }

        #region Métodos privados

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

            if (ruta != "")
            {
                boton.Image = Image.FromFile(ruta);
                boton.ImageAlign = ContentAlignment.MiddleCenter;
            }
        }

        #region Botones
        private void btnChrome_Click(object sender, System.EventArgs e)
        {
            Chrome chrome = new Chrome();
            chrome.Show();
            this.Hide();
        }

        private void btnFotos_Click(object sender, System.EventArgs e)
        {
            GaleriaImagenes galeria = new GaleriaImagenes();
            galeria.Show();
            this.Hide();
        }

        private void btnTVOnline_Click(object sender, System.EventArgs e)
        {
            TVOnline tvOnline = new TVOnline();
            tvOnline.Show();
            this.Hide();
        }
        #endregion

        #endregion
    }
}
