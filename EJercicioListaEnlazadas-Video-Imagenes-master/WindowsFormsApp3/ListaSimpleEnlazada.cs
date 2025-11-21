using System;
using System.Drawing;

namespace WindowsFormsApp3
{
    //Guarda imagenes en nodos
    internal class ListaSimpleEnlazada
    {
        private NodoImagen Cabeza { get; set; } //primer nodo de la lista
        private NodoImagen actual; // Puntero de navegación, indica en que nodo está

        public ListaSimpleEnlazada() //constructor, inicializa nodo nulos
        {
            Cabeza = null;
            actual = null;
        }

        // 💡 Método para agregar una imagen a la lista
        public void AgregarImagen(string ruta)
        {
            NodoImagen nuevoNodo = new NodoImagen(ruta); //Crea un nuevo nodo y carga una imagen desde la ruta recibida
            if (Cabeza == null) //si la cabeza está vacía
            {
                Cabeza = nuevoNodo; //asigna el nodo creado a la cabeza
                actual = Cabeza; // El primer nodo es el actual
                return;
            }

            //Si ya existian nodos, recorre hasta el último nodo
            NodoImagen temp = Cabeza;
            while (temp.Siguiente != null)
            {
                temp = temp.Siguiente;
            }
            //el último nodo apunta al nuevo nodo y el nuevo nodo apunta hacia atrás creando un doble enlace
            temp.Siguiente = nuevoNodo;
            nuevoNodo.Anterior = temp;
        }

        public Image ObtenerImagenAnterior()
        {
            if (actual == null) //si no hay nodo, se retorna nulo porque la lista está vacía
                return null;

            if (actual.Anterior != null) //si el nodo anterior existe se mueve el puntero actual hacia atrás.
                actual = actual.Anterior;

            return actual.Imagen; //retorna la imagen del nodo actual
        }

        // 💡 Método clave: Avanza al siguiente nodo y devuelve su imagen
        public Image ObtenerSiguienteImagen()
        {
            if (actual == null)
                return null; // Lista vacía

            // Si hay un siguiente nodo, avanza el puntero 'actual'
            // Si no hay siguiente, se queda en el último nodo
            if (actual.Siguiente != null)
                actual = actual.Siguiente;
           
            return actual.Imagen;
        }

        // 💡 Método para obtener la imagen en la posición inicial
        public Image ObtenerImagenActual()
        {
            return actual?.Imagen;
        }

        // 💡 Método para resetear la posición 'actual', vuelve el puntero actual al primer nodo de la lista
        public void Reiniciar()
        {
            actual = Cabeza;
        }
    }
}