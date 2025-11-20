namespace ListaSimplementeEnlazadaVideo
{
    public class NodoDobleCanal
    {
        public string Nombre { get; set; }
        public string UrlStream { get; set; }
        public NodoDobleCanal Siguiente { get; set; }
        public NodoDobleCanal Anterior { get; set; }
        public NodoDobleCanal(string nombre, string url)
        {
            Nombre = nombre;
            UrlStream = url;
            Siguiente = null;
            Anterior = null;
        }
    }
}
