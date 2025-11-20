using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ListaSimplementeEnlazadaVideo
{
    public partial class TVOnline : Form
    {
        private ListaDobleEnlazadaCanales galeriaCanales;
        public TVOnline()
        {
            InitializeComponent();
            InicializarCanales();
        }

        private void InicializarCanales()
        {
            galeriaCanales = new ListaDobleEnlazadaCanales();

            // Ruta absoluta al video en la carpeta Resources del proyecto
            string video1 = @"Resources\A.mp4";
            string video2 = @"Resources\B.mp4";
            string video3 = @"Resources\C.mp4";
            string video4 = @"Resources\D.mp4";
            string video5 = @"Resources\E.mp4";
            string video6 = @"Resources\F.mp4";
            string video8 = @"Resources\H.mp4";
            string video9 = @"Resources\I.mp4";
            string video10= @"Resources\J.mp4";
            string video11= @"Resources\K.mp4";

            galeriaCanales.AgregarCanal("Canal 1 (Soy la comadreja)", video1);
            galeriaCanales.AgregarCanal("Canal 2 (Las Chicas Superpoderosas)", video2);
            galeriaCanales.AgregarCanal("Canal 3 (Coraje, el perro cobarde)", video3);
            galeriaCanales.AgregarCanal("Canal 4 (Johnny Bravo)", video4);
            galeriaCanales.AgregarCanal("Canal 5 (Las sombrías aventuras de Billy y Mandy)", video5);
            galeriaCanales.AgregarCanal("Canal 6 (Vaca y pollo)", video6);
            galeriaCanales.AgregarCanal("Canal 7 (Los Looney Tunes)", video8);
            galeriaCanales.AgregarCanal("Canal 8 (Escandalosos)", video9);
            galeriaCanales.AgregarCanal("Canal 9 (El Laboratorio de Dexter)", video10);
            galeriaCanales.AgregarCanal("Canal 10 (Scooby-Doo)", video11);

            // Iniciar con el primer canal
            ReproducirCanal(galeriaCanales.ObtenerCanalActual());
        }

        private void ReproducirCanal(NodoDobleCanal canal)
        {
            if (canal != null)
            {
                lblNombreCanal.Text = $"� En Vivo: {canal.Nombre}";
                axWindowsMediaPlayer1.URL = canal.UrlStream;
            }
            else
            {
                lblNombreCanal.Text = "FIN DE LA LISTA DE CANALES";
                axWindowsMediaPlayer1.URL = string.Empty;
            }
        }
        private void btnSiguiente_Click(object sender, EventArgs e)
        {
            NodoDobleCanal siguienteCanal = galeriaCanales.ObtenerSiguienteCanal();
            ReproducirCanal(siguienteCanal);
        }

        private void btnAnterior_Click(object sender, EventArgs e)
        {
            NodoDobleCanal anteriorCanal = galeriaCanales.ObtenerAnteriorCanal();
            ReproducirCanal(anteriorCanal);
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void btnReiniciar_Click(object sender, EventArgs e)
        {
            galeriaCanales.Reiniciar();
            ReproducirCanal(galeriaCanales.ObtenerCanalActual());
        }

        private void axWindowsMediaPlayer1_Enter(object sender, EventArgs e)
        {

        }
    }
}
