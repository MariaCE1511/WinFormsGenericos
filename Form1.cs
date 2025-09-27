using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WinFormsGenericos
{
    public partial class Form1 : Form
    {
        private ListaGenerica<int> lista;
        public Form1()
        {
            InitializeComponent();
          lista = new ListaGenerica<int>();
        }
        public static int Buscar<T>(T[] arreglo, T valor)
        {
            for (int i = 0; i < arreglo.Length; i++)
            {
                if (EqualityComparer<T>.Default.Equals(arreglo[i], valor))
                {
                    return i;
                }
            }
            return -1;
        }

        private void btnAgregar_Click(object sender, EventArgs e)
        {
            if (int.TryParse(txtValor.Text, out int numero))
            {
                lista.Agregar(numero);
                ActualizarLista();
                txtValor.Clear();
                MessageBox.Show("Elemento agregado con exito.");
            }
            else
            {
                MessageBox.Show("Ingrese un número válido.");
            }

        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (lstElementos.SelectedIndex >= 0)
            {
                lista.Eliminar(lstElementos.SelectedIndex);
                ActualizarLista();
                txtValor.Clear();
                MessageBox.Show("Elemento eliminado con exito.");
            }
            else
            {
                MessageBox.Show("Seleccione un elemento para eliminar.");
            }

        }

        private void btnBuscar_Click(object sender, EventArgs e)
        {
            if (int.TryParse(txtValor.Text, out int numero))
            {
                int[] arreglo = lista.ObtenerElementos().ToArray();
                int indice = Buscar(arreglo, numero);

                if (indice != -1)
                {
                    lblResultado.Text = $"Encontrado en índice: {indice}";
                    lstElementos.SelectedIndex = indice;
                }
                else
                {
                    lblResultado.Text = "Elemento no encontrado";
                }
            }
            else
            {
                MessageBox.Show("Ingrese un número válido.");
            }
        }
            private void ActualizarLista()
        {
            lstElementos.Items.Clear();
            foreach (var elem in lista.ObtenerElementos())
            {
                lstElementos.Items.Add(elem);
            }
        }
    }
}

