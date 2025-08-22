using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Aritmetica;

namespace Calculadora
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        #region Agrega el num 1
        private void button1_Click(object sender, EventArgs e)
        {
            textBox1.Text += "1";
        }
        #endregion

        #region Agrega el num 9
        private void button9_Click(object sender, EventArgs e)
        {
            textBox1.Text += "9";
        }
        #endregion
        private void button2_Click(object sender, EventArgs e)
        {
            textBox1.Text += "2";

        }
        private void button3_Click(object sender, EventArgs e)
        {
            textBox1.Text += "3";

        }
        private void button4_Click(object sender, EventArgs e)
        {
            textBox1.Text += "4";

        }
        private void button5_Click(object sender, EventArgs e)
        {
            textBox1.Text += "5";

        }
        private void button6_Click(object sender, EventArgs e)
        {
            textBox1.Text += "6";

        }
        private void button7_Click(object sender, EventArgs e)
        {
            textBox1.Text += "7";

        }
        private void button8_Click(object sender, EventArgs e)
        {
            textBox1.Text += "8";

        }
        private void button10_Click(object sender, EventArgs e)
        {
            int length = textBox1.Text.Length;

            if (length >= 2 || textBox1.Text != "")
            {
                textBox1.Text += "0";
            }
        }

        public string oper = " ";
        public double na = 0;
        public double nb = 0;

        private void button16_Click(object sender, EventArgs e)
        {
            if (textBox1.Text.Contains(".")) { }
            else { textBox1.Text += "."; }
        }

        private void button11_Click(object sender, EventArgs e)
        {
            if (oper == " ")
            {
                na = double.Parse(textBox1.Text);
            }

            oper = "suma";
            textBox1.Clear();
        }

        private void button12_Click(object sender, EventArgs e)
        {
            if (oper == " ")
            {
                na = double.Parse(textBox1.Text);
            }
            oper = "resta";
            textBox1.Clear();
        }

        private void button13_Click(object sender, EventArgs e)
        {
            if (oper == " ")
            {
                na = double.Parse(textBox1.Text);
            }
            oper = "multiplicacion";
            textBox1.Clear();
        }

        private void button14_Click(object sender, EventArgs e)
        {
            if (oper == " ")
            {
                na = double.Parse(textBox1.Text);
            }
            oper = "division";
            textBox1.Clear();
        }
        private void button17_Click(object sender, EventArgs e)
        {
            Mates op;
            double result;
            switch (oper)
            {
                case "suma":
                    if (oper == "suma")
                    {
                        nb = double.Parse(textBox1.Text);
                    }
                    op = new Mates(na, nb);
                    result = op.suma();
                    textBox2.Text = result.ToString();
                    break;
                case "resta":
                    if (oper == "resta")
                    {
                        nb = double.Parse(textBox1.Text);
                    }
                    op = new Mates(na, nb);
                    result = op.resta();
                    textBox2.Text = result.ToString();
                    break;
                case "multiplicacion":
                    if (oper == "multiplicacion")
                    {
                        nb = double.Parse(textBox1.Text);
                    }
                    op = new Mates(na, nb);
                    result = op.multiplicacion();
                    textBox2.Text = result.ToString();
                    break;
                case "division":
                    if (oper == "division")
                    {
                        nb = double.Parse(textBox1.Text);
                    }
                    op = new Mates(na, nb);
                    result = op.division();
                    textBox2.Text = result.ToString();
                    break;
            }
            na = 0;
            nb = 0;
            oper = " ";
        }

        private void button15_Click(object sender, EventArgs e)
        {
            textBox1.Clear();
            textBox2.Clear();
        }
    }
}