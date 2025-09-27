using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WinFormsGenericos
{
    public class ListaGenerica<T>
    {
        private List<T> elementos;

        public ListaGenerica()
        {
            elementos = new List<T>();
        }

        public void Agregar(T elemento)
        {
            elementos.Add(elemento);
        }

        public void Eliminar(int indice)
        {
            if (indice >= 0 && indice < elementos.Count)
            {
                elementos.RemoveAt(indice);
            }
        }

        public List<T> ObtenerElementos()
        {
            return elementos;
        }
    }
}
