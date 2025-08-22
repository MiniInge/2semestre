using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Practica3Menu
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void pestañaToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form2 forma = new Form2();//creamos un objeto de la clase formulario2
            forma.Show();//carga y muestra el formulario
        }

        private void button1_Click(object sender, EventArgs e)
        {
            int valor1 = int.Parse(textBox1.Text);//se captura datos
            int valor2 = int.Parse(textBox2.Text);

            int result = valor1 + valor2;

            label1.Text=result.ToString();//se imprime en un label
            textBox3.Text=result.ToString();//se imprime un valor numerico en una TBx
            MessageBox.Show("hola mundo");//se imprime en un mensaje

        }
    }
}
