using System;
using System.Collections.Generic;
using System.Text;

namespace Lista_Enlazada_Simple
{
    internal class Nodo
    {
        private int numero;
        private Nodo siguiente;

        public int Numero { get => numero; set => numero = value; }
        internal Nodo Siguiente { get => siguiente; set => siguiente = value; }
    }
}
