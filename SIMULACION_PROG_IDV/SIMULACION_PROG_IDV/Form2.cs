using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SIMULACION_PROG_IDV
{
    public partial class Form2 : Form
    {
        public Form2()
        {
            InitializeComponent();
        }

        public int aux = 0;
        public double auxnum = 0;
        int contador = 1;
        string colores = " ";
        double apuestaI = 0;
        double apuestaF = 0;
        double resultado = 0;
        double minimoP = 0;
        bool endgame;

        List<double> list = new List<double>();
        private void Ruleta_Click(object sender, EventArgs e)
        {
            try
            {
                if (aux < 1)
                {
                    apuestaI = float.Parse(txtapuesta.Text);
                    minimoP = apuestaI / 3;
                    resultado = apuestaI * 2;
                }
                bool decision = false;
                string result = " ";
                // Leer el archivo y guardar los números en la datos
                try
                {
                    using (StreamReader sr = new StreamReader("numeros_aleatorios.txt"))
                    {
                        string linea;
                        while ((linea = sr.ReadLine()) != null)
                        {
                            // Convertir la línea a un número 
                            float numero = float.Parse(linea);
                            // Agregar el número a la datos
                            list.Add(numero);
                        }
                    }
                    // Convertir la datos a una lista para usarla como fuente de datos del DataGridView
                    for (int i = aux; i < list.Count; i++)
                    {
                        if (list[i] < 0.25)
                        {
                            colores = "rojo";
                            auxnum = apuestaI * .40;
                            apuestaF = apuestaI - auxnum;
                            result = "perdio";
                        }
                        else if (list[i] < 0.50)
                        {
                            colores = "amarillo";
                            auxnum = apuestaI * .20;
                            apuestaF = apuestaI - auxnum;
                            result = "perdio";
                        }
                        else if (list[i] < 0.75)
                        {
                            colores = "verde";
                            auxnum = apuestaI * .20;
                            apuestaF = apuestaI + auxnum;
                            result = "gano";
                        }
                        else if (list[i] <= 1)
                        {
                            colores = "azul";
                            auxnum = apuestaI * .40;
                            apuestaF = apuestaI + auxnum;
                            result = "gano";
                        }
                        AColor();
                        aux++;
                        if (decision == false)
                        {
                            dataGridView1.Rows.Add(contador++, list[i].ToString("0.######"), colores, apuestaI.ToString("0.####"), result, apuestaF.ToString("0.####"));
                        }
                        apuestaI = apuestaF;

                        if (apuestaF > resultado)
                        {
                            MessageBox.Show("Ganó el dobre de la inversion");
                        }
                        else if (apuestaF <= minimoP)
                        {
                            MessageBox.Show("Ya no siga vas a perder todo el dinero");
                        }

                        decision = true;
                        if (decision == true)
                        {
                            break;
                        }
                        endgame = decision;
                    }
                }
                catch (FileNotFoundException)
                {
                    MessageBox.Show("El archivo con los números aleatorios no existe.");
                }
            }
            catch
            {
                MessageBox.Show($"Llene el campo Apuesta inicial");

            }
        }

        private void AColor()
        {
            for (int i = 0; i < 6; i++)
            {
                Color1.BackColor = Color.FromArgb(0, 255, 255);//Cambio de color
                Thread.Sleep(15); //Por tantos milisegundos
                this.Refresh(); // Actualiza el formulario para mostrar el nuevo color
                Color1.BackColor = Color.FromArgb(0, 0, 255);
                Thread.Sleep(15);
                this.Refresh(); //Sucede lo mismo

                Color2.BackColor = Color.FromArgb(127, 255, 0);
                Thread.Sleep(20);
                this.Refresh();
                Color2.BackColor = Color.FromArgb(0, 255, 0);
                Thread.Sleep(15);
                this.Refresh(); //Sucede lo mismo

                Color3.BackColor = Color.FromArgb(255, 255, 0);
                Thread.Sleep(20);
                this.Refresh();
                Color3.BackColor = Color.FromArgb(255, 215, 0);
                Thread.Sleep(15);
                this.Refresh(); //Sucede lo mismo

                Color4.BackColor = Color.FromArgb(255, 0, 0);
                Thread.Sleep(20);
                this.Refresh();
                Color4.BackColor = Color.FromArgb(165, 42, 42);
                Thread.Sleep(20);
                this.Refresh();

            }
            for (int j = 0; j < 6; j++)
            {
                if (colores == "azul" && j <= 5)
                {
                    Color1.BackColor = Color.FromArgb(0, 255, 255);//Cambio de color
                    Thread.Sleep(15); //Por tantos milisegundos
                    this.Refresh(); // Actualiza el formulario para mostrar el nuevo color
                    Color1.BackColor = Color.FromArgb(0, 0, 255);
                    Thread.Sleep(5);
                    this.Refresh(); //Sucede lo mismo
                }
                else if (colores == "verde" && j <= 5)
                {
                    Color2.BackColor = Color.FromArgb(127, 255, 0);
                    Thread.Sleep(20);
                    this.Refresh();
                    Color2.BackColor = Color.FromArgb(0, 255, 0);
                    Thread.Sleep(5);
                    this.Refresh(); 
                }
                else if (colores == "amarillo" && j <= 5)
                {
                    Color3.BackColor = Color.FromArgb(255, 255, 0);
                    Thread.Sleep(20);
                    this.Refresh();
                    Color3.BackColor = Color.FromArgb(255, 215, 0);
                    Thread.Sleep(5);
                    this.Refresh();
                }
                else if (colores == "rojo" && j <= 9)
                {
                    Color4.BackColor = Color.FromArgb(255, 0, 0);
                    Thread.Sleep(20);
                    this.Refresh();
                    Color4.BackColor = Color.FromArgb(165, 42, 42);
                    Thread.Sleep(5);
                    this.Refresh();
                }
            }
        }

        public void button2_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.WindowState = FormWindowState.Minimized;
        }

        private void button3_Click(object sender, EventArgs e)
        {
            aux = 0;
            foreach (var item in list)
            {
                dataGridView1.Rows.Clear();
            }
        }

        private void fin_Click(object sender, EventArgs e)
        {
            if (endgame == true)
            {
                MessageBox.Show("Ibas por un buen camino");
            }
            else
            {
                MessageBox.Show("Sabia decisión");
            }
        }
    }
}
