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
    public partial class Form2 : Form
    {
        public Form2()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            textBox1.Visible = false;//hacemos que la caja de texto no sea visible
        }
        private void button3_Click(object sender, EventArgs e)
        {
            textBox1.Visible = true;//hacemos visible la caja de texto
        }

        private void button2_Click(object sender, EventArgs e)
        {
            //bloqueamos todos los botones excepto el boton4
            textBox1.Enabled = false;
            textBox2.Enabled = false;
            button1.Enabled = false;
            button2.Enabled = false;
            button3.Enabled = false;
            button5.Enabled = false;
            button5.Enabled = false;
            button6.Enabled = false;
            button7.Enabled = false;
            button8.Enabled = false;
        }
        private void button4_Click(object sender, EventArgs e)
        {
            //habilitamos las cajas de texto y los botones
            textBox1.Enabled = true;
            textBox2.Enabled = true;
            button1.Enabled = true;
            button2.Enabled = true;
            button3.Enabled = true;
            button5.Enabled = true;
            button6.Enabled = true;
            button7.Enabled = true;
            button8.Enabled = true;
        }

        private void button5_Click(object sender, EventArgs e)
        {
            //pintamos todas las letras de la caja de texto y botones segun el deseado

            if (comboBox1.Text == "red")
            {
                textBox1.ForeColor = Color.Red;
                button1.ForeColor = System.Drawing.Color.Red;
                button2.ForeColor = System.Drawing.Color.Red;
                button3.ForeColor = System.Drawing.Color.Red;
                button4.ForeColor = System.Drawing.Color.Red;
                button5.ForeColor = System.Drawing.Color.Red;
                button5.ForeColor = System.Drawing.Color.Red;
                button6.ForeColor = System.Drawing.Color.Red;
                button7.ForeColor = System.Drawing.Color.Red;
                button8.ForeColor = System.Drawing.Color.Red;
            }
            else
            {
                if (comboBox1.Text == "blue")
                {
                    textBox1.ForeColor = Color.Blue;
                    button1.ForeColor = Color.Blue;
                    button2.ForeColor = Color.Blue;
                    button3.ForeColor = Color.Blue;
                    button4.ForeColor = Color.Blue;
                    button5.ForeColor = Color.Blue;
                    button5.ForeColor = Color.Blue;
                    button6.ForeColor = Color.Blue;
                    button7.ForeColor = Color.Blue;
                    button8.ForeColor = Color.Blue;
                }
                else
                {
                    if (comboBox1.Text == "green")
                    {
                        textBox1.ForeColor = System.Drawing.Color.Green;
                        button1.ForeColor = System.Drawing.Color.Green;
                        button2.ForeColor = System.Drawing.Color.Green;
                        button3.ForeColor = System.Drawing.Color.Green;
                        button4.ForeColor = System.Drawing.Color.Green;
                        button5.ForeColor = System.Drawing.Color.Green;
                        button5.ForeColor = System.Drawing.Color.Green;
                        button6.ForeColor = System.Drawing.Color.Green;
                        button7.ForeColor = System.Drawing.Color.Green;
                        button8.ForeColor = System.Drawing.Color.Green;
                    }
                    else
                    {
                        if (comboBox1.Text == "black")
                        {
                            textBox1.ForeColor = System.Drawing.Color.Black;
                            button1.ForeColor = System.Drawing.Color.Black;
                            button2.ForeColor = System.Drawing.Color.Black;
                            button3.ForeColor = System.Drawing.Color.Black;
                            button4.ForeColor = System.Drawing.Color.Black;
                            button5.ForeColor = System.Drawing.Color.Black;
                            button5.ForeColor = System.Drawing.Color.Black;
                            button6.ForeColor = System.Drawing.Color.Black;
                            button7.ForeColor = System.Drawing.Color.Black;
                            button8.ForeColor = System.Drawing.Color.Black;
                        }
                        else
                        {
                            if (comboBox1.Text == "orange")
                            {
                                textBox1.ForeColor = System.Drawing.Color.Orange;
                                button1.ForeColor = System.Drawing.Color.Orange;
                                button2.ForeColor = System.Drawing.Color.Orange;
                                button3.ForeColor = System.Drawing.Color.Orange;
                                button4.ForeColor = System.Drawing.Color.Orange;
                                button5.ForeColor = System.Drawing.Color.Orange;
                                button5.ForeColor = System.Drawing.Color.Orange;
                                button6.ForeColor = System.Drawing.Color.Orange;
                                button7.ForeColor = System.Drawing.Color.Orange;
                                button8.ForeColor = System.Drawing.Color.Orange;
                            }
                        }
                    }
                }
            }
        }

        private void button7_Click(object sender, EventArgs e)
        {
            //cambiamos el fondo de la caja de texto
            if (comboBox1.Text == "red")
            {
                textBox1.BackColor = Color.Red;
            }
            else
            {
                if (comboBox1.Text == "blue")
                {
                    textBox1.BackColor = Color.Blue;
                }
                else
                {
                    if (comboBox1.Text == "green")
                    {
                        textBox1.BackColor = Color.Green;

                    }
                    else
                    {
                        if (comboBox1.Text == "black")
                        {
                            textBox1.BackColor = Color.Black;

                        }
                        else
                        {
                            if (comboBox1.Text == "orange")
                            {
                                textBox1.BackColor = Color.Orange;
                            }
                        }
                    }
                }
            }
        }

        private void button6_Click(object sender, EventArgs e)
        {
            //se guarda la informacion de la segunda caja de texto 
            string t = this.textBox2.Text;
            this.textBox1.Text = t;//se imprime en la primera caja de texto
        }

        private void button8_Click(object sender, EventArgs e)
        {
            //limpiamos las cajas de texto
            textBox1.Clear();
            textBox2.Clear();
        }
    }
}
