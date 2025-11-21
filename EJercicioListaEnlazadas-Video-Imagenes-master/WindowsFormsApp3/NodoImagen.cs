using System.Drawing;

namespace WindowsFormsApp3
{
    internal class NodoImagen
    {
        //Atributos de la clase
        public Image Imagen { get; set; }
        public NodoImagen Siguiente { get; set; }
        public NodoImagen Anterior { get; set; }

        public NodoImagen(string ruta)
        {
            // Carga la imagen desde la ruta del archivo
            Imagen = Image.FromFile(ruta);
            Siguiente = null;
            Anterior = null;
        }
    }
}
