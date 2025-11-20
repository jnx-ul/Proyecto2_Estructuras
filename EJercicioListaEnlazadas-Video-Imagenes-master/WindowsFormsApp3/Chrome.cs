using ListaEnlazadaImagenes;
using System;
using System.Drawing;
using System.Windows.Forms;

namespace WindowsFormsApp3
{
    public partial class Chrome : Form
    {
        public Chrome()
        {
            InitializeComponent();
            configuracionBotones("", btnCerrar);
        }

        #region Métodos privados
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
        private void btnCerrar_Click(object sender, EventArgs e)
        {
            Inicio inicio = new Inicio();
            inicio.Show();
            this.Hide();
        }
        #endregion

    }
}
