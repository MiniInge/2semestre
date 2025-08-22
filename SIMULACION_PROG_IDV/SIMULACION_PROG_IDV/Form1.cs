using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO;//agregado
using System.Security.Permissions;
using System.Diagnostics;

namespace SIMULACION_PROG_IDV
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            GenerarYGuardarNumerosAleatorios();
        }
        private void button2_Click(object sender, EventArgs e)
        {
            LeerNumerosAleatoriosDesdeArchivo();
        }

        int cantidadNum;

        public void GenerarYGuardarNumerosAleatorios()
        {
            try
            {
                int A = int.Parse(txtA.Text);
                int B = int.Parse(txtB.Text);
                double X0 = int.Parse(txtX0.Text);
                double MOD = int.Parse(txtMOD.Text);
                cantidadNum = int.Parse(cantidadN.Text);

                using (StreamWriter sw = new StreamWriter("numeros_aleatorios.txt"))
                {
                    //operacion aritmetica ciclica
                    double numAleatorio = ((A * X0) + B) / MOD;
                    double aux = 0;

                    for (int i = 0; i < cantidadNum; i++)
                    {
                        if (i == 0)
                        {
                            aux = ((A * X0) + B) % MOD;
                        }
                        if (i > 0)
                        {
                            X0 = aux;

                            aux = ((A * X0) + B) % MOD;

                            numAleatorio = aux / MOD;
                        }
                        sw.WriteLine(numAleatorio);
                    }
                }

                MessageBox.Show($"Se han generado y guardado {cantidadNum} números aleatorios en el archivo.");
            }
            catch
            {
                MessageBox.Show($"Llene los campos que esten vacíos o use un ejemplo en el apartado Pestaña de Informacion");
            }
        }

        // Crear una lista
        List<float> llenado = new List<float>();
        public void LeerNumerosAleatoriosDesdeArchivo()
        {
            llenado.Clear(); // Limpiar lista de números aleatorios

            // Leer el archivo y guardar los números en la lista
            try
            {
                using (StreamReader sr = new StreamReader("numeros_aleatorios.txt"))
                {
                    string linea;
                    while ((linea = sr.ReadLine()) != null)
                    {
                        // Convertir la línea a un número 
                        float numero = float.Parse(linea);
                        // Agregar el número a la lista
                        llenado.Add(numero);
                    }
                }
                // Agregar los números al DataGridView
                for (int i = 0; i < llenado.Count; i++)
                {
                    dataGridView1.Rows.Add(i + 1, llenado[i]);
                }
            }
            catch (FileNotFoundException)
            {
                MessageBox.Show("El archivo con los números aleatorios no existe.");
            }
        }

        private void Limpiar(object sender, EventArgs e)
        {
            foreach (var item in llenado)
            {
                dataGridView1.Rows.Clear();
            }
        }

        // Función para calcular la prueba de chi-cuadrado

        public double ChiCuadrado(int numIntervalos)
        {
            // Inicializar la matriz de frecuencias observadas
            int[] frecObs = new int[numIntervalos];

            // Calcular el ancho de cada intervalo
            float anchoIntervalo = 1.0f / numIntervalos;

            // Calcular las frecuencias observadas
            foreach (var dato in llenado)
            {
                int intervalo = (int)(dato / anchoIntervalo);
                frecObs[intervalo]++;
            }

            // Calcular las frecuencias esperadas (uniformemente distribuidas)
            double frecEsp = (double)llenado.Count / numIntervalos;

            // Calcular la prueba de chi-cuadrado
            double chiCuadrado = 0;
            for (int i = 0; i < numIntervalos; i++)
            {
                double diferencia = frecObs[i] - frecEsp;
                chiCuadrado += (diferencia * diferencia) / frecEsp;
            }

            return chiCuadrado;
        }

        // Método para verificar si los números son pseudoaleatorios
        public bool VerificarPseudoaleatorios(int numIntervalos, double umbral)
        {
            double resultadoChiCuadrado = ChiCuadrado(numIntervalos);

            // Comprobar si el valor de la prueba de chi-cuadrado es menor que el umbral
            return resultadoChiCuadrado < umbral;
        }

        private void MetodoCC(object sender, EventArgs e)
        {
            int numIntervalos = 10;
            double umbral = 16.919; // Umbral para un nivel de significancia del 0.05 y 9 grados de libertad
            // Verificar si los números en la lista son pseudoaleatorios
            bool sonPseudoaleatorios = VerificarPseudoaleatorios(numIntervalos, umbral);

            if (sonPseudoaleatorios == true)
            {
                MessageBox.Show("Ha pasado el metodo de Chi-Cuadrada");
            }
            else
            {
                MessageBox.Show("NO ha pasado el metodo de Chi-Cuadradas");
            }
        }


        Form2 PesNew;//llamamos al objeto de la siguiente pestaña
        private void CrearPestaña(object sender, EventArgs e)
        {
            //IsDisposed se utiliza para verificar si la instancia de Form2 ha sido eliminada.
            //devuelve true si el control ha sido eliminado, y false en caso contrario. 
            if (PesNew == null || PesNew.IsDisposed)
            {
                PesNew = new Form2();
            }
            if (!PesNew.Visible)
            {
                PesNew.Show();
            }
        }

        private void Cerrar(object sender, EventArgs e)
        {
            this.Close();
        }

        private void Minimizar(object sender, EventArgs e)
        {
            this.WindowState = FormWindowState.Minimized;
        }


        private void PruebaPromedio(object sender, EventArgs e)
        {
            double promedio = CalcularPromedio();
            if (Math.Abs(promedio - 0.5) < 0.05)
            {
                MessageBox.Show("Los números son consistentes con una distribución pseudoaleatoria.");
            }
            else
            {
                MessageBox.Show("Los números NO son consistentes con una distribución pseudoaleatoria.");
            }

        }
        private double CalcularPromedio()
        {
            // Inicializamos la suma en 0
            double suma = 0;

            // Sumamos todos los valores de la lista
            foreach (double valor in llenado)
            {
                suma += valor;
            }

            // Calculamos el promedio dividiendo la suma entre la cantidad de valores
            double promedio = suma / llenado.Count;

            // Devolvemos el promedio calculado
            return promedio;
        }

        INFORMACION Info;
        Form4 portada;
        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (comboBox1.Text == "Funcionalidad")
            {
                Info = new INFORMACION();
                Info.Show();
            }
            else if (comboBox1.Text == "Documentacion")
            {
                try
                {
                    // Obtener la ruta del directorio de ejecución del programa
                    string rutaDirectorio = Path.GetDirectoryName(Application.ExecutablePath);

                    // Nombre del archivo PDF que deseas abrir
                    string nombrePDF = "Proyecto Individual (TragaMonedasClasic).pdf";

                    // Combinar la ruta del directorio con el nombre del archivo PDF
                    string rutaPDF = Path.Combine(rutaDirectorio, nombrePDF);

                    // Verificar si el archivo PDF existe
                    if (File.Exists(rutaPDF))
                    {
                        // Abrir el archivo PDF con el visor predeterminado
                        Process.Start(rutaPDF);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Se produjo un error al abrir el archivo PDF: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            else if (comboBox1.Text == "Informacion del Autor")
            {
                portada = new Form4();
                portada.Show();
            }
            else if (comboBox1.Text == "Ejemplo 1")
            {
                txtA.Text = 101.ToString();
                txtB.Text = 221.ToString();
                txtX0.Text = 17.ToString();
                txtMOD.Text = 17001.ToString();
                cantidadN.Text = 50.ToString();
            }
            else if (comboBox1.Text == "Ejemplo 2")
            {
                txtA.Text = 150.ToString();
                txtB.Text = 300.ToString();
                txtX0.Text = 18.ToString();
                txtMOD.Text = 18008.ToString();
                cantidadN.Text = 50.ToString();
            }
        }
    }
}