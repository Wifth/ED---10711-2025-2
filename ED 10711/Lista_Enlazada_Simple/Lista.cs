using System;
using System.Collections.Generic;
using System.Text;
using System.Windows.Forms;

namespace Lista_Enlazada_Simple
{
    internal class Lista
    {
        private Nodo primero = null;
        public void insertar(int num)
        {
            Nodo nuevo = new Nodo();
            nuevo.Numero = num;

            if (primero == null)
            {
                primero = nuevo;
            }
            else
            {
                Nodo actual = primero;
                while (actual.Siguiente != null)
                {
                    actual = actual.Siguiente;
                }
                actual.Siguiente = nuevo;
                // nuevo.Siguiente = null;
            }
        }

        public void mostrar(ListBox List)
        {
            Nodo actual = primero;
            while (actual != null)
            {
                List.Items.Add(actual.Numero);
                actual = actual.Siguiente;
            }    
        }
    }
}
