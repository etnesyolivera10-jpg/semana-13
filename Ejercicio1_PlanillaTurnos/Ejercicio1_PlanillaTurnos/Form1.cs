using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Ejercicio1_PlanillaTurnos
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private double[] LeerSueldos(TextBox[] cajas)
        {
            double[] sueldos = new double[cajas.Length];
            // Recorremos cada TextBox, intentamos convertir su texto a double y lo guardamos.
            for (int i = 0; i < cajas.Length; i++)
            {
                double valor;
                if (!double.TryParse(cajas[i].Text, out valor))
                {
                    valor = 0.0; // Si no se puede convertir, asumimos 0
                }
                sueldos[i] = valor;
            }
            // Devolvemos el arreglo lleno.
            return sueldos;
        }

        private double CalcularTotal(double[] datos)
        {
            // Acumulador para sumar los sueldos.
            double total = 0.0;
            // Recorremos el arreglo y sumamos cada sueldo.
            for (int i = 0; i < datos.Length; i++)
            {
                total = total + datos[i];
            }
            return total;
        }

        private void OrdenarBurbuja(double[] datos)
        {
            // Método burbuja ascendente: ordena de menor a mayor.
            for (int i = 0; i < datos.Length - 1; i++)
            {
                for (int j = 0; j < datos.Length - 1 - i; j++)
                {
                    if (datos[j] > datos[j + 1])
                    {
                        double auxiliar = datos[j];
                        datos[j] = datos[j + 1];
                        datos[j + 1] = auxiliar;
                    }
                }
            }
        }

        private void MostrarArreglo(string turno, double[] datos)
        {
            string linea = turno + ": ";
            for (int i = 0; i < datos.Length; i++)
            {
                linea += datos[i].ToString("F2");
                if (i < datos.Length - 1) linea += "  |  ";
            }
            lstResultados.Items.Add(linea);
        }

        private void btnCalcular_Click(object sender, EventArgs e)
        {
            lstResultados.Items.Clear();

            // Leemos sueldos por turno
            double[] mañana = LeerSueldos(new TextBox[] { txbM1, txbM2, txbM3 });
            double[] tarde = LeerSueldos(new TextBox[] { txbT1, txbT2 });
            double[] noche = LeerSueldos(new TextBox[] { txbN1, txbN2 });

            // Calculamos totales
            double totalM = CalcularTotal(mañana);
            double totalT = CalcularTotal(tarde);
            double totalN = CalcularTotal(noche);

            // Ordenamos arreglos
            OrdenarBurbuja(mañana);
            OrdenarBurbuja(tarde);
            OrdenarBurbuja(noche);

            // Mostramos arreglos ordenados
            MostrarArreglo("Turno mañana", mañana);
            MostrarArreglo("Turno tarde", tarde);
            MostrarArreglo("Turno noche", noche);

            // Mostramos totales
            lstResultados.Items.Add($"\nTotales: Mañana S/ {totalM:F2}  |  Tarde S/ {totalT:F2}  |  Noche S/ {totalN:F2}");

            // Determinamos turno con mayor gasto
            string turnoMayor = "-";
            if (totalM >= totalT && totalM >= totalN) turnoMayor = "mañana";
            else if (totalT >= totalM && totalT >= totalN) turnoMayor = "tarde";
            else turnoMayor = "noche";

            lblTurnoMayor.Text = $"Turno con mayor gasto: {turnoMayor}";
        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            // Limpiamos cajas de texto
            txbM1.Clear(); txbM2.Clear(); txbM3.Clear();
            txbT1.Clear(); txbT2.Clear();
            txbN1.Clear(); txbN2.Clear();

            // Limpiamos resultados
            lstResultados.Items.Clear();
            lblTurnoMayor.Text = "Turno con mayor gasto: -";
        }

        private void btnDatosPrueba_Click(object sender, EventArgs e)
        {
            // Datos de ejemplo
            txbM1.Text = "1200"; txbM2.Text = "1500"; txbM3.Text = "800";
            txbT1.Text = "900"; txbT2.Text = "1100";
            txbN1.Text = "1300"; txbN2.Text = "1000";
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void groupBox2_Enter(object sender, EventArgs e)
        {

        }

        private void label8_Click(object sender, EventArgs e)
        {

        }

        private void label10_Click(object sender, EventArgs e)
        {

        }

        private void txbM1_TextChanged(object sender, EventArgs e)
        {

        }

        private void label9_Click(object sender, EventArgs e)
        {

        }
    }
}