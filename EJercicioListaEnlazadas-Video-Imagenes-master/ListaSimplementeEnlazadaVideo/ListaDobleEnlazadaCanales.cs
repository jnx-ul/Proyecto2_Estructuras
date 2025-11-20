namespace ListaSimplementeEnlazadaVideo
{
    public class ListaDobleEnlazadaCanales
    {
        private NodoDobleCanal cabeza;
        private NodoDobleCanal actual;
        public ListaDobleEnlazadaCanales()
        {
            cabeza = null;
            actual = null;
        }
        public void AgregarCanal(string nombre, string url)
        {
            NodoDobleCanal nuevo = new NodoDobleCanal(nombre, url);
            if (cabeza == null)
            {
                cabeza = nuevo;
                actual = nuevo;
                cabeza.Siguiente = cabeza;
                cabeza.Anterior = cabeza;
            }
            else
            {
                NodoDobleCanal ultimo = cabeza.Anterior;
                ultimo.Siguiente = nuevo;
                nuevo.Anterior = ultimo;
                nuevo.Siguiente = cabeza;
                cabeza.Anterior = nuevo;
            }
        }
        public NodoDobleCanal ObtenerCanalActual()
        {
            return actual;
        }
        public NodoDobleCanal ObtenerSiguienteCanal()
        {
            if (actual != null)
            {
                actual = actual.Siguiente;
            }
            return actual;
        }
        public NodoDobleCanal ObtenerAnteriorCanal()
        {
            if (actual != null)
            {
                actual = actual.Anterior;
            }
            return actual;
        }
        public void Reiniciar()
        {
            actual = cabeza;
        }
    }
}
