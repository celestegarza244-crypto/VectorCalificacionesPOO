using System;
using System.Windows.Forms;

namespace VectorCalificaciones
{
    public partial class Form1 : Form
    {
        // ---------------------------------------------------------
        // Vector (arreglo unidimensional) de tamaño fijo definido
        // por el usuario en tiempo de ejecución.
        // ---------------------------------------------------------
        private double[]? calificaciones;
        private int contador = 0; // cuántos elementos se han llenado realmente

        public Form1()
        {
            InitializeComponent();
        }

        // -----------------------------------------------------------------
        // Crea el vector con el tamaño indicado por el usuario (tamaño fijo)
        // -----------------------------------------------------------------
        private void btnCrearVector_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(txtTamano.Text, out int tamano) || tamano <= 0)
            {
                MessageBox.Show("Ingresa un tamaño válido (entero mayor a 0).",
                    "Dato inválido", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            calificaciones = new double[tamano]; // arreglo de tamaño fijo
            contador = 0;
            lstCalificaciones.Items.Clear();
            LimpiarEstadisticas();

            lblEstado.Text = $"Vector creado con tamaño {tamano}. Ahora agrega calificaciones.";
            txtCalificacion.Focus();
        }

        // -----------------------------------------------------------------
        // Captura de datos: agrega una calificación respetando el tamaño fijo
        // -----------------------------------------------------------------
        private void btnAgregar_Click(object sender, EventArgs e)
        {
            if (calificaciones == null)
            {
                MessageBox.Show("Primero crea el vector indicando su tamaño.",
                    "Vector no creado", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (contador >= calificaciones.Length)
            {
                MessageBox.Show("El vector ya está lleno. No se pueden agregar más elementos.",
                    "Vector lleno", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (!double.TryParse(txtCalificacion.Text, out double valor))
            {
                MessageBox.Show("Ingresa una calificación numérica válida.",
                    "Dato inválido", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            calificaciones[contador] = valor; // se guarda en la posición actual
            contador++;

            ActualizarListBox();
            txtCalificacion.Clear();
            txtCalificacion.Focus();

            lblEstado.Text = $"Elementos capturados: {contador} de {calificaciones.Length}";
        }

        // Refleja el contenido actual del vector en el ListBox
        private void ActualizarListBox()
        {
            lstCalificaciones.Items.Clear();
            for (int i = 0; i < contador; i++)
            {
                lstCalificaciones.Items.Add($"[{i}] = {calificaciones![i]}");
            }
        }

        // -----------------------------------------------------------------
        // Ordenamiento con el método de la BURBUJA (ascendente)
        // -----------------------------------------------------------------
        private void btnOrdenar_Click(object sender, EventArgs e)
        {
            if (!HayDatos()) return;

            for (int i = 0; i < contador - 1; i++)
            {
                for (int j = 0; j < contador - 1 - i; j++)
                {
                    if (calificaciones![j] > calificaciones[j + 1])
                    {
                        // Intercambio (swap) de posiciones
                        double temp = calificaciones[j];
                        calificaciones[j] = calificaciones[j + 1];
                        calificaciones[j + 1] = temp;
                    }
                }
            }

            ActualizarListBox();
            lblEstado.Text = "Vector ordenado de menor a mayor (método de la Burbuja).";
        }

        // -----------------------------------------------------------------
        // Calcula Promedio, Máximo y Mínimo recorriendo el vector
        // -----------------------------------------------------------------
        private void btnCalcular_Click(object sender, EventArgs e)
        {
            if (!HayDatos()) return;

            double suma = 0;
            double maximo = calificaciones![0];
            double minimo = calificaciones[0];

            for (int i = 0; i < contador; i++)
            {
                suma += calificaciones[i];

                if (calificaciones[i] > maximo)
                    maximo = calificaciones[i];

                if (calificaciones[i] < minimo)
                    minimo = calificaciones[i];
            }

            double promedio = suma / contador;

            lblPromedioValor.Text = promedio.ToString("F2");
            lblMaximoValor.Text = maximo.ToString("F2");
            lblMinimoValor.Text = minimo.ToString("F2");

            lblEstado.Text = "Estadísticas calculadas correctamente.";
        }

        // Valida que exista el vector y tenga al menos un dato capturado
        private bool HayDatos()
        {
            if (calificaciones == null || contador == 0)
            {
                MessageBox.Show("Primero crea el vector y agrega al menos una calificación.",
                    "Sin datos", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            return true;
        }

        private void LimpiarEstadisticas()
        {
            lblPromedioValor.Text = "-";
            lblMaximoValor.Text = "-";
            lblMinimoValor.Text = "-";
        }
    }
}
